using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using ChatApp.Common;

namespace ChatApp.Server;

/// <summary>
/// Arayüzden bağımsız TCP sohbet sunucusu. Birden fazla istemciyi aynı odada tutar.
/// </summary>
public sealed class ChatServer
{
    private readonly ConcurrentDictionary<string, ConnectedClient> _clients =
        new(StringComparer.OrdinalIgnoreCase);

    private TcpListener? _listener;
    private CancellationTokenSource? _acceptCts;
    private bool _stopping;

    public event EventHandler? ServerStarted;
    public event EventHandler? ServerStopped;
    public event EventHandler<ConnectedClient>? ClientConnected;
    public event EventHandler<ConnectedClient>? ClientDisconnected;
    public event EventHandler<ChatMessage>? MessageReceived;
    public event EventHandler<string>? LogWritten;

    public bool IsRunning { get; private set; }
    public int ConnectedCount => _clients.Count;

    public void Start(int port)
    {
        if (IsRunning)
        {
            throw new InvalidOperationException("Sunucu zaten çalışıyor.");
        }

        _stopping = false;
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        _acceptCts = new CancellationTokenSource();
        IsRunning = true;
        RaiseLog($"Sunucu {port} portunda dinlemeye başladı.");
        ServerStarted?.Invoke(this, EventArgs.Empty);
        _ = AcceptLoopAsync(_acceptCts.Token);
    }

    public async Task StopAsync()
    {
        if (!IsRunning)
        {
            return;
        }

        _stopping = true;
        try
        {
            await BroadcastAsync(new ChatMessage
            {
                Type = MessageType.System,
                Sender = ChatProtocol.ServerSender,
                Text = ChatProtocol.ServerClosedText
            }).ConfigureAwait(false);
        }
        catch
        {
            // Durdurma sırasında yayın başarısız olsa bile bağlantılar kapatılacak.
        }

        _acceptCts?.Cancel();

        foreach (ConnectedClient client in _clients.Values)
        {
            try
            {
                client.Close();
            }
            catch
            {
                // Tek istemci hatası sunucuyu durdurmayı engellemez.
            }
        }

        _clients.Clear();

        try
        {
            _listener?.Stop();
        }
        catch
        {
            // Listener zaten kapanmış olabilir.
        }

        _listener = null;
        _acceptCts?.Dispose();
        _acceptCts = null;
        IsRunning = false;
        RaiseLog("Sunucu durduruldu.");
        ServerStopped?.Invoke(this, EventArgs.Empty);
    }

    public async Task BroadcastAsync(ChatMessage message, string? exceptUsername = null)
    {
        ArgumentNullException.ThrowIfNull(message);

        foreach (ConnectedClient client in _clients.Values)
        {
            if (!string.IsNullOrEmpty(exceptUsername) &&
                string.Equals(client.Username, exceptUsername, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            try
            {
                await client.SendAsync(message).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                RaiseLog($"Yayın hatası ({client.Username}): {ex.Message}");
            }
        }
    }

    private async Task AcceptLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && _listener != null)
            {
                TcpClient tcpClient = await _listener.AcceptTcpClientAsync(cancellationToken).ConfigureAwait(false);
                _ = HandleClientAsync(tcpClient, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Normal durdurma.
        }
        catch (ObjectDisposedException)
        {
            // Listener kapatıldı.
        }
        catch (SocketException ex)
        {
            if (!_stopping)
            {
                RaiseLog($"Kabul döngüsü soket hatası: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            if (!_stopping)
            {
                RaiseLog($"Kabul döngüsü hatası: {ex.Message}");
            }
        }
    }

    private async Task HandleClientAsync(TcpClient tcpClient, CancellationToken cancellationToken)
    {
        ConnectedClient? connected = null;
        string? registeredName = null;

        try
        {
            connected = new ConnectedClient(tcpClient);
            string? firstLine = await connected.Reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            if (!ChatMessage.TryParse(firstLine, out ChatMessage? joinMessage) ||
                joinMessage == null ||
                joinMessage.Type != MessageType.Join)
            {
                await SendErrorAndCloseAsync(connected, ChatProtocol.JoinRequiredText).ConfigureAwait(false);
                return;
            }

            string username = joinMessage.Sender.Trim();
            string? validationError = ChatProtocol.ValidateUsername(username);
            if (validationError != null)
            {
                await SendErrorAndCloseAsync(connected, validationError).ConfigureAwait(false);
                return;
            }

            connected.Username = username;
            if (!_clients.TryAdd(username, connected))
            {
                await SendErrorAndCloseAsync(connected, ChatProtocol.UsernameInUseText).ConfigureAwait(false);
                return;
            }

            registeredName = username;
            await connected.SendAsync(new ChatMessage
            {
                Type = MessageType.Ok,
                Sender = ChatProtocol.ServerSender,
                Text = "Bağlantı kabul edildi"
            }, cancellationToken).ConfigureAwait(false);

            RaiseLog($"{username} bağlandı ({connected.RemoteEndPoint}).");
            ClientConnected?.Invoke(this, connected);

            await BroadcastAsync(new ChatMessage
            {
                Type = MessageType.System,
                Sender = ChatProtocol.ServerSender,
                Text = $"{username} sohbete katıldı."
            }).ConfigureAwait(false);

            await ReadLoopAsync(connected, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // Sunucu duruyor.
        }
        catch (IOException)
        {
            // İstemci bağlantıyı kesti.
        }
        catch (ObjectDisposedException)
        {
            // Kaynak kapatılmış.
        }
        catch (Exception ex)
        {
            RaiseLog($"İstemci işleme hatası: {ex.Message}");
        }
        finally
        {
            await RemoveClientAsync(registeredName, connected).ConfigureAwait(false);
        }
    }

    private async Task ReadLoopAsync(ConnectedClient connected, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            string? line;
            try
            {
                line = await connected.Reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (IOException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }

            if (line == null)
            {
                break;
            }

            if (!ChatMessage.TryParse(line, out ChatMessage? message) || message == null)
            {
                continue;
            }

            if (message.Type == MessageType.Leave)
            {
                break;
            }

            if (message.Type != MessageType.Message)
            {
                continue;
            }

            string text = message.Text ?? string.Empty;
            if (text.Length > ChatProtocol.MaxMessageLength)
            {
                text = text[..ChatProtocol.MaxMessageLength];
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                continue;
            }

            ChatMessage outgoing = new()
            {
                Type = MessageType.Message,
                Sender = connected.Username,
                Text = text,
                Timestamp = DateTime.Now
            };

            MessageReceived?.Invoke(this, outgoing);
            RaiseLog($"{connected.Username}: {text}");
            await BroadcastAsync(outgoing, exceptUsername: connected.Username).ConfigureAwait(false);
        }
    }

    private async Task RemoveClientAsync(string? registeredName, ConnectedClient? connected)
    {
        if (registeredName != null)
        {
            _clients.TryRemove(registeredName, out _);
        }

        if (connected != null)
        {
            try
            {
                connected.Close();
            }
            catch
            {
                // Temizlik hatası yok sayılır.
            }

            if (!string.IsNullOrEmpty(connected.Username) && registeredName != null)
            {
                ClientDisconnected?.Invoke(this, connected);
                RaiseLog($"{connected.Username} ayrıldı.");

                if (!_stopping)
                {
                    await BroadcastAsync(new ChatMessage
                    {
                        Type = MessageType.System,
                        Sender = ChatProtocol.ServerSender,
                        Text = $"{connected.Username} sohbetten ayrıldı."
                    }).ConfigureAwait(false);
                }
            }
        }
    }

    private static async Task SendErrorAndCloseAsync(ConnectedClient client, string reason)
    {
        try
        {
            await client.SendAsync(new ChatMessage
            {
                Type = MessageType.Error,
                Sender = ChatProtocol.ServerSender,
                Text = reason
            }).ConfigureAwait(false);
        }
        catch
        {
            // Hata gönderilemese de bağlantı kapatılacak.
        }

        client.Close();
    }

    private void RaiseLog(string text)
    {
        LogWritten?.Invoke(this, text);
    }
}
