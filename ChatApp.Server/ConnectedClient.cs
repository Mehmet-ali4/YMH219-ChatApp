using System.Net;
using System.Net.Sockets;
using System.Text;
using ChatApp.Common;

namespace ChatApp.Server;

/// <summary>
/// Tek bir TCP istemcisini temsil eder. Aynı anda birden fazla yazmayı kilitler.
/// </summary>
public sealed class ConnectedClient : IDisposable
{
    private readonly TcpClient _tcpClient;
    private readonly StreamWriter _writer;
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private bool _disposed;

    public StreamReader Reader { get; }
    public string Username { get; set; } = string.Empty;
    public string RemoteEndPoint { get; }
    public DateTime ConnectedAt { get; }

    public ConnectedClient(TcpClient tcpClient)
    {
        _tcpClient = tcpClient;
        NetworkStream stream = tcpClient.GetStream();
        Encoding utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        Reader = new StreamReader(stream, utf8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true);
        _writer = new StreamWriter(stream, utf8, bufferSize: 1024, leaveOpen: true)
        {
            AutoFlush = true,
            NewLine = "\n"
        };

        EndPoint? endPoint = tcpClient.Client.RemoteEndPoint;
        RemoteEndPoint = endPoint?.ToString() ?? "bilinmiyor";
        ConnectedAt = DateTime.Now;
    }

    public async Task SendAsync(ChatMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        await _writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await _writer.WriteLineAsync(message.ToProtocolLine().AsMemory(), cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public void Close()
    {
        Dispose();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        try
        {
            _writer.Dispose();
        }
        catch
        {
            // Kapatma sırasında akış zaten kopmuş olabilir.
        }

        try
        {
            Reader.Dispose();
        }
        catch
        {
            // Yok sayılır.
        }

        try
        {
            _tcpClient.Close();
            _tcpClient.Dispose();
        }
        catch
        {
            // Yok sayılır.
        }

        _writeLock.Dispose();
    }
}
