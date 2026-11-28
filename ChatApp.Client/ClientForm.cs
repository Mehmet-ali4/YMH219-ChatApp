using System.Net.Sockets;
using ChatApp.Common;

namespace ChatApp.Client;

public partial class ClientForm : Form
{
    private readonly ChatClient _client = new();
    private bool _forceClose;

    public ClientForm()
    {
        InitializeComponent();
        BindClientEvents();
        ApplyConnectionState(ConnectionState.Disconnected);
    }

    private void BindClientEvents()
    {
        _client.MessageReceived += (_, message) => RunOnUiThread(() => AppendIncoming(message));
        _client.ConnectionStatusChanged += (_, state) => RunOnUiThread(() => ApplyConnectionState(state));
        _client.ErrorOccurred += (_, text) => RunOnUiThread(() =>
        {
            MessageBox.Show(text, "Bağlantı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ApplyConnectionState(ConnectionState.Disconnected);
        });
    }

    private async void BtnConnect_Click(object sender, EventArgs e)
    {
        try
        {
            string host = txtHost.Text.Trim();
            if (string.IsNullOrWhiteSpace(host))
            {
                MessageBox.Show(
                    "Sunucu IP veya adresi boş olamaz.",
                    "Geçersiz adres",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show(
                    "Geçerli bir port numarası giriniz (1-65535).",
                    "Geçersiz port",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string username = txtUsername.Text.Trim();
            string? usernameError = ChatProtocol.ValidateUsername(username);
            if (usernameError != null)
            {
                MessageBox.Show(usernameError, "Kullanıcı adı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ApplyConnectionState(ConnectionState.Connecting);
            await _client.ConnectAsync(host, port, username);
        }
        catch (TimeoutException ex)
        {
            ShowConnectError(ex.Message);
        }
        catch (SocketException)
        {
            ShowConnectError("Sunucu kapalı veya bağlantı reddedildi.");
        }
        catch (InvalidOperationException ex)
        {
            ShowConnectError(ex.Message);
        }
        catch (ArgumentException ex)
        {
            ShowConnectError(ex.Message);
        }
        catch (IOException)
        {
            ShowConnectError("Sunucu kapalı veya bağlantı reddedildi.");
        }
        catch (Exception ex)
        {
            ShowConnectError(ex.Message);
        }
    }

    private void BtnDisconnect_Click(object sender, EventArgs e)
    {
        try
        {
            _client.Disconnect();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Bağlantı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ApplyConnectionState(ConnectionState.Disconnected);
        }
    }

    private async void BtnSend_Click(object sender, EventArgs e)
    {
        await SendCurrentMessageAsync();
    }

    private async void TxtMessage_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await SendCurrentMessageAsync();
        }
    }

    private async Task SendCurrentMessageAsync()
    {
        try
        {
            string text = txtMessage.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            if (!_client.IsConnected)
            {
                return;
            }

            await _client.SendMessageAsync(text);
            AppendColored(
                $"[{DateTime.Now:HH:mm:ss}] Sen: {text.Trim()}",
                Color.RoyalBlue,
                italic: false);
            txtMessage.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Gönderilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void ClientForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_forceClose)
        {
            return;
        }

        e.Cancel = true;
        _forceClose = true;
        try
        {
            _client.Disconnect();
            _client.Dispose();
        }
        catch
        {
            // Kapanışta ek hata göstermeden devam et.
        }

        await Task.Yield();
        Close();
    }

    private void ShowConnectError(string message)
    {
        MessageBox.Show(message, "Bağlanılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        ApplyConnectionState(ConnectionState.Disconnected);
    }

    private void AppendIncoming(ChatMessage message)
    {
        string line = $"[{message.Timestamp:HH:mm:ss}] {message.Sender}: {message.Text}";
        if (message.Type == MessageType.System)
        {
            AppendColored($"[{message.Timestamp:HH:mm:ss}] {message.Text}", Color.Gray, italic: true);
            return;
        }

        if (message.Type == MessageType.Message)
        {
            AppendColored(line, Color.Black, italic: false);
        }
    }

    private void AppendColored(string text, Color color, bool italic)
    {
        rtbMessages.SelectionStart = rtbMessages.TextLength;
        rtbMessages.SelectionLength = 0;
        rtbMessages.SelectionColor = color;
        rtbMessages.SelectionFont = new Font(rtbMessages.Font, italic ? FontStyle.Italic : FontStyle.Regular);
        rtbMessages.AppendText(text + Environment.NewLine);
        rtbMessages.SelectionColor = rtbMessages.ForeColor;
        rtbMessages.SelectionFont = rtbMessages.Font;
        rtbMessages.ScrollToCaret();
    }

    private void ApplyConnectionState(ConnectionState state)
    {
        bool connected = state == ConnectionState.Connected;
        bool connecting = state == ConnectionState.Connecting;

        btnConnect.Enabled = !connected && !connecting;
        btnDisconnect.Enabled = connected;
        btnSend.Enabled = connected;
        txtMessage.Enabled = connected;
        txtHost.Enabled = !connected && !connecting;
        txtPort.Enabled = !connected && !connecting;
        txtUsername.Enabled = !connected && !connecting;

        switch (state)
        {
            case ConnectionState.Connected:
                lblStatus.Text = "● Bağlı";
                lblStatus.ForeColor = Color.ForestGreen;
                tsslStatus.Text = "Durum: Bağlı";
                break;
            case ConnectionState.Connecting:
                lblStatus.Text = "Bağlanıyor...";
                lblStatus.ForeColor = Color.DarkOrange;
                tsslStatus.Text = "Durum: Bağlanıyor...";
                break;
            default:
                lblStatus.Text = "○ Bağlı değil";
                lblStatus.ForeColor = Color.Firebrick;
                tsslStatus.Text = "Durum: Bağlı değil";
                break;
        }
    }

    private void RunOnUiThread(Action action)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        try
        {
            if (!IsHandleCreated)
            {
                return;
            }

            if (InvokeRequired)
            {
                BeginInvoke(action);
            }
            else
            {
                action();
            }
        }
        catch (ObjectDisposedException)
        {
            // Form kapanmışken ağ olayı gelebilir.
        }
        catch (InvalidOperationException)
        {
            // Tutamak yok edilmiş olabilir.
        }
    }
}
