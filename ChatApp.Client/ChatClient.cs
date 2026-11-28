using System.Net.Sockets;
using System.Text;
using ChatApp.Common;

namespace ChatApp.Client;

public enum ConnectionState
{
    Disconnected,
    Connecting,
    Connected
}

/// <summary>
/// Arayüzden bağımsız TCP sohbet istemcisi.
/// </summary>
public sealed class ChatClient : IDisposable
{
    private TcpClient? _tcpClient;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private CancellationTokenSource? _readCts;
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private bool _disposed;

    public event EventHandler<ChatMessage>? MessageReceived;
    public event EventHandler<ConnectionState>? ConnectionStatusChanged;
    public event EventHandler<string>? ErrorOccurred;

    public bool IsConnected { get; private set; }
    public string Username { get; private set; } = string.Empty;

    public async Task ConnectAsync(string host, int port, string username)
    {
        if (IsConnected)
        {
            throw new InvalidOperationException("Zaten bağlı.");
        }

        string? usernameError = ChatProtocol.ValidateUsername(username);
        if (usernameError != null)
        {
            throw new ArgumentException(usernameError, nameof(username));
        }

        Username = username.Trim();
        SetState(ConnectionState.Connecting);

        using CancellationTokenSource timeoutCts =
            new(TimeSpan.FromSeconds(ChatProtocol.ConnectTimeoutSeconds));

        TcpClient tcpClient = new();
        try
        {
            await tcpClient.ConnectAsync(host, port, timeoutCts.Token).ConfigureAwait(false);

            NetworkStream stream = tcpClient.GetStream();
            Encoding utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
            StreamReader reader = new(stream, utf8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true);
            StreamWriter writer = new(stream, utf8, bufferSize: 1024, leaveOpen: true)
            {
                AutoFlush = true,
                NewLine = "\n"
            };

            ChatMessage join = new()
            {
                Type = MessageType.Join,
                Sender = Username,
                Text = string.Empty
            };
            await writer.WriteLineAsync(join.ToProtocolLine().AsMemory(), timeoutCts.Token).ConfigureAwait(false);

            string? responseLine = await reader.ReadLineAsync(timeoutCts.Token).ConfigureAwait(false);
            if (!ChatMessage.TryParse(responseLine, out ChatMessage? response) || response == null)
            {
                throw new IOException("Sunucudan geçersiz yanıt alındı.");
            }

            if (response.Type == MessageType.Error)
            {
                throw new InvalidOperationException(response.Text);
            }

            if (response.Type != MessageType.Ok)
            {
                throw new IOException("Sunucu bağlantıyı kabul etmedi.");
            }

            _tcpClient = tcpClient;
            _reader = reader;
            _writer = writer;
            _readCts = new CancellationTokenSource();
            IsConnected = true;
            SetState(ConnectionState.Connected);
            _ = ReadLoopAsync(_readCts.Token);
        }
        catch (OperationCanceledException)
        {
            tcpClient.Dispose();
            IsConnected = false;
            SetState(ConnectionState.Disconnected);
            throw new TimeoutException(
                $"{ChatProtocol.ConnectTimeoutSeconds} saniye içinde sunucuya bağlanılamadı.");
        }
        catch
        {
            tcpClient.Dispose();
            IsConnected = false;
            SetState(ConnectionState.Disconnected);
            throw;
        }
    }

    public async Task SendMessageAsync(string text)
    {
        if (!IsConnected || _writer == null)
        {
            throw new InvalidOperationException("Bağlı değilsiniz.");
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        string trimmed = text.Trim();
        if (trimmed.Length > ChatProtocol.MaxMessageLength)
        {
            trimmed = trimmed[..ChatProtocol.MaxMessageLength];
        }

        ChatMessage message = new()
        {
            Type = MessageType.Message,
            Sender = Username,
            Text = trimmed
        };

        await WriteLineAsync(message).ConfigureAwait(false);
    }

    public void Disconnect()
    {
        if (!IsConnected && _tcpClient == null)
        {
            SetState(ConnectionState.Disconnected);
            return;
        }

        try
        {
            if (_writer != null && IsConnected)
            {
                ChatMessage leave = new()
                {
                    Type = MessageType.Leave,
                    Sender = Username,
                    Text = string.Empty
                };
                if (_writeLock.Wait(TimeSpan.FromSeconds(1)))
                {
                    try
                    {
                        _writer.WriteLine(leave.ToProtocolLine());
                        _writer.Flush();
                    }
                    finally
                    {
                        _writeLock.Release();
                    }
                }
            }
        }
        catch
        {
            // Ayrılma mesajı gönderilemese de bağlantı kapatılır.
        }

        CloseResources();
        IsConnected = false;
        SetState(ConnectionState.Disconnected);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Disconnect();
        _writeLock.Dispose();
    }

    private async Task ReadLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && _reader != null)
            {
                string? line = await _reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
                if (line == null)
                {
                    throw new IOException("Sunucu bağlantısı kapandı.");
                }

                if (!ChatMessage.TryParse(line, out ChatMessage? message) || message == null)
                {
                    continue;
                }

                if (message.Type == MessageType.Error)
                {
                    ErrorOccurred?.Invoke(this, message.Text);
                    continue;
                }

                MessageReceived?.Invoke(this, message);
            }
        }
        catch (OperationCanceledException)
        {
            // Bilinçli kesme.
        }
        catch (IOException ex)
        {
            HandleRemoteDisconnect(ex.Message);
        }
        catch (ObjectDisposedException)
        {
            HandleRemoteDisconnect("Bağlantı kapatıldı.");
        }
        catch (Exception ex)
        {
            HandleRemoteDisconnect(ex.Message);
        }
    }

    private void HandleRemoteDisconnect(string reason)
    {
        if (!IsConnected)
        {
            return;
        }

        IsConnected = false;
        CloseResources();
        ErrorOccurred?.Invoke(this, reason);
        SetState(ConnectionState.Disconnected);
    }

    private async Task WriteLineAsync(ChatMessage message)
    {
        if (_writer == null)
        {
            return;
        }

        await _writeLock.WaitAsync().ConfigureAwait(false);
        try
        {
            await _writer.WriteLineAsync(message.ToProtocolLine()).ConfigureAwait(false);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    private void CloseResources()
    {
        try
        {
            _readCts?.Cancel();
        }
        catch
        {
            // Yok sayılır.
        }

        _readCts?.Dispose();
        _readCts = null;

        try
        {
            _writer?.Dispose();
        }
        catch
        {
            // Yok sayılır.
        }

        _writer = null;

        try
        {
            _reader?.Dispose();
        }
        catch
        {
            // Yok sayılır.
        }

        _reader = null;

        try
        {
            _tcpClient?.Close();
            _tcpClient?.Dispose();
        }
        catch
        {
            // Yok sayılır.
        }

        _tcpClient = null;
    }

    private void SetState(ConnectionState state)
    {
        ConnectionStatusChanged?.Invoke(this, state);
    }
}
