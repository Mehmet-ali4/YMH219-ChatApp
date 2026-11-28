namespace ChatApp.Client;

partial class ClientForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblHost;
    private TextBox txtHost;
    private Label lblPort;
    private TextBox txtPort;
    private Label lblUsername;
    private TextBox txtUsername;
    private Button btnConnect;
    private Button btnDisconnect;
    private RichTextBox rtbMessages;
    private TextBox txtMessage;
    private Button btnSend;
    private Label lblStatus;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel tsslStatus;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblHost = new Label();
        txtHost = new TextBox();
        lblPort = new Label();
        txtPort = new TextBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        btnConnect = new Button();
        btnDisconnect = new Button();
        rtbMessages = new RichTextBox();
        txtMessage = new TextBox();
        btnSend = new Button();
        lblStatus = new Label();
        statusStrip = new StatusStrip();
        tsslStatus = new ToolStripStatusLabel();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // lblHost
        //
        lblHost.AutoSize = true;
        lblHost.Location = new Point(16, 18);
        lblHost.Name = "lblHost";
        lblHost.Size = new Size(62, 15);
        lblHost.Text = "Sunucu IP:";
        //
        // txtHost
        //
        txtHost.Location = new Point(84, 14);
        txtHost.Name = "txtHost";
        txtHost.Size = new Size(120, 23);
        txtHost.Text = "127.0.0.1";
        //
        // lblPort
        //
        lblPort.AutoSize = true;
        lblPort.Location = new Point(216, 18);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(32, 15);
        lblPort.Text = "Port:";
        //
        // txtPort
        //
        txtPort.Location = new Point(254, 14);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(70, 23);
        txtPort.Text = "5000";
        //
        // lblUsername
        //
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(336, 18);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(80, 15);
        lblUsername.Text = "Kullanıcı Adı:";
        //
        // txtUsername
        //
        txtUsername.Location = new Point(422, 14);
        txtUsername.MaxLength = 20;
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(120, 23);
        //
        // btnConnect
        //
        btnConnect.Location = new Point(16, 48);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(90, 27);
        btnConnect.Text = "Bağlan";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += BtnConnect_Click;
        //
        // btnDisconnect
        //
        btnDisconnect.Enabled = false;
        btnDisconnect.Location = new Point(112, 48);
        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Size = new Size(120, 27);
        btnDisconnect.Text = "Bağlantıyı Kes";
        btnDisconnect.UseVisualStyleBackColor = true;
        btnDisconnect.Click += BtnDisconnect_Click;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.Firebrick;
        lblStatus.Location = new Point(250, 52);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(90, 19);
        lblStatus.Text = "○ Bağlı değil";
        //
        // rtbMessages
        //
        rtbMessages.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbMessages.Location = new Point(16, 90);
        rtbMessages.Name = "rtbMessages";
        rtbMessages.ReadOnly = true;
        rtbMessages.Size = new Size(656, 310);
        rtbMessages.TabIndex = 8;
        rtbMessages.Text = "";
        //
        // txtMessage
        //
        txtMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtMessage.Enabled = false;
        txtMessage.Location = new Point(16, 412);
        txtMessage.MaxLength = 500;
        txtMessage.Name = "txtMessage";
        txtMessage.Size = new Size(556, 23);
        txtMessage.TabIndex = 9;
        txtMessage.KeyDown += TxtMessage_KeyDown;
        //
        // btnSend
        //
        btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSend.Enabled = false;
        btnSend.Location = new Point(582, 410);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(90, 27);
        btnSend.Text = "Gönder";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += BtnSend_Click;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus });
        statusStrip.Location = new Point(0, 448);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(688, 22);
        statusStrip.TabIndex = 11;
        statusStrip.Text = "statusStrip";
        //
        // tsslStatus
        //
        tsslStatus.Name = "tsslStatus";
        tsslStatus.Text = "Durum: Bağlı değil";
        //
        // ClientForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(688, 470);
        Controls.Add(statusStrip);
        Controls.Add(btnSend);
        Controls.Add(txtMessage);
        Controls.Add(rtbMessages);
        Controls.Add(lblStatus);
        Controls.Add(btnDisconnect);
        Controls.Add(btnConnect);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(txtPort);
        Controls.Add(lblPort);
        Controls.Add(txtHost);
        Controls.Add(lblHost);
        MinimumSize = new Size(560, 400);
        Name = "ClientForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sohbet İstemcisi";
        FormClosing += ClientForm_FormClosing;
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
