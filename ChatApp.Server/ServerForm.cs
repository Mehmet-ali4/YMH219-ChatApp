using System.Net.Sockets;
using ChatApp.Common;

namespace ChatApp.Server;

public partial class ServerForm : Form
{
    private readonly ChatServer _server = new();
    private bool _forceClose;

    public ServerForm()
    {
        InitializeComponent();
        BindServerEvents();
        UpdateUiState(running: false);
    }

    private void BindServerEvents()
    {
        _server.ServerStarted += (_, _) => RunOnUiThread(() => UpdateUiState(true));
        _server.ServerStopped += (_, _) => RunOnUiThread(() =>
        {
            UpdateUiState(false);
            lvClients.Items.Clear();
        });
        _server.ClientConnected += (_, client) => RunOnUiThread(() => AddClientRow(client));
        _server.ClientDisconnected += (_, client) => RunOnUiThread(() => RemoveClientRow(client.Username));
        _server.MessageReceived += (_, message) => RunOnUiThread(() =>
            AppendLog($"[{message.Timestamp:HH:mm:ss}] {message.Sender}: {message.Text}"));
        _server.LogWritten += (_, text) => RunOnUiThread(() =>
            AppendLog($"[{DateTime.Now:HH:mm:ss}] {text}"));
    }

    private void BtnStart_Click(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show(
                    "Geçerli bir port numarası giriniz (1-65535).",
                    "Geçersiz port",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _server.Start(port);
        }
        catch (SocketException ex)
        {
            MessageBox.Show(
                $"Port kullanılamıyor veya meşgul: {ex.Message}",
                "Sunucu başlatılamadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            UpdateUiState(false);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Sunucu başlatılamadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            UpdateUiState(false);
        }
    }

    private async void BtnStop_Click(object sender, EventArgs e)
    {
        try
        {
            btnStop.Enabled = false;
            await _server.StopAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Sunucu durdurulamadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_forceClose)
        {
            return;
        }

        e.Cancel = true;
        _forceClose = true;
        try
        {
            await _server.StopAsync();
        }
        catch
        {
            // Kapanışta ek hata göstermeden devam et.
        }

        Close();
    }

    private void AddClientRow(ConnectedClient client)
    {
        ListViewItem item = new(client.Username)
        {
            Tag = client.Username
        };
        item.SubItems.Add(client.RemoteEndPoint);
        item.SubItems.Add(client.ConnectedAt.ToString("HH:mm:ss"));
        lvClients.Items.Add(item);
        lblClientCount.Text = $"Bağlı istemci: {_server.ConnectedCount}";
    }

    private void RemoveClientRow(string username)
    {
        foreach (ListViewItem item in lvClients.Items)
        {
            if (string.Equals(item.Tag as string, username, StringComparison.OrdinalIgnoreCase))
            {
                lvClients.Items.Remove(item);
                break;
            }
        }

        lblClientCount.Text = $"Bağlı istemci: {_server.ConnectedCount}";
    }

    private void UpdateUiState(bool running)
    {
        btnStart.Enabled = !running;
        btnStop.Enabled = running;
        txtPort.Enabled = !running;
        lblStatus.Text = running ? "● Çalışıyor" : "○ Durdu";
        lblStatus.ForeColor = running ? Color.ForestGreen : Color.Firebrick;
        lblClientCount.Text = $"Bağlı istemci: {_server.ConnectedCount}";
    }

    private void AppendLog(string line)
    {
        rtbLog.AppendText(line + Environment.NewLine);
        rtbLog.SelectionStart = rtbLog.TextLength;
        rtbLog.ScrollToCaret();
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
