namespace ChatApp.Server;

partial class ServerForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblPort;
    private TextBox txtPort;
    private Button btnStart;
    private Button btnStop;
    private Label lblStatus;
    private Label lblClientCount;
    private ListView lvClients;
    private ColumnHeader colUsername;
    private ColumnHeader colEndPoint;
    private ColumnHeader colConnectedAt;
    private Label lblClients;
    private Label lblLog;
    private RichTextBox rtbLog;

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
        lblPort = new Label();
        txtPort = new TextBox();
        btnStart = new Button();
        btnStop = new Button();
        lblStatus = new Label();
        lblClientCount = new Label();
        lvClients = new ListView();
        colUsername = new ColumnHeader();
        colEndPoint = new ColumnHeader();
        colConnectedAt = new ColumnHeader();
        lblClients = new Label();
        lblLog = new Label();
        rtbLog = new RichTextBox();
        SuspendLayout();
        //
        // lblPort
        //
        lblPort.AutoSize = true;
        lblPort.Location = new Point(16, 20);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(32, 15);
        lblPort.Text = "Port:";
        //
        // txtPort
        //
        txtPort.Location = new Point(54, 16);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(80, 23);
        txtPort.Text = "5000";
        //
        // btnStart
        //
        btnStart.Location = new Point(150, 15);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(130, 27);
        btnStart.Text = "Sunucuyu Başlat";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += BtnStart_Click;
        //
        // btnStop
        //
        btnStop.Enabled = false;
        btnStop.Location = new Point(286, 15);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(130, 27);
        btnStop.Text = "Sunucuyu Durdur";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += BtnStop_Click;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.Firebrick;
        lblStatus.Location = new Point(430, 18);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(70, 19);
        lblStatus.Text = "○ Durdu";
        //
        // lblClientCount
        //
        lblClientCount.AutoSize = true;
        lblClientCount.Location = new Point(540, 20);
        lblClientCount.Name = "lblClientCount";
        lblClientCount.Size = new Size(100, 15);
        lblClientCount.Text = "Bağlı istemci: 0";
        //
        // lblClients
        //
        lblClients.AutoSize = true;
        lblClients.Location = new Point(16, 56);
        lblClients.Name = "lblClients";
        lblClients.Size = new Size(110, 15);
        lblClients.Text = "Bağlı istemciler";
        //
        // lvClients
        //
        lvClients.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lvClients.Columns.AddRange(new ColumnHeader[] { colUsername, colEndPoint, colConnectedAt });
        lvClients.FullRowSelect = true;
        lvClients.GridLines = true;
        lvClients.Location = new Point(16, 76);
        lvClients.Name = "lvClients";
        lvClients.Size = new Size(736, 160);
        lvClients.TabIndex = 6;
        lvClients.UseCompatibleStateImageBehavior = false;
        lvClients.View = View.Details;
        //
        // colUsername
        //
        colUsername.Text = "Kullanıcı Adı";
        colUsername.Width = 180;
        //
        // colEndPoint
        //
        colEndPoint.Text = "IP:Port";
        colEndPoint.Width = 280;
        //
        // colConnectedAt
        //
        colConnectedAt.Text = "Bağlanma Zamanı";
        colConnectedAt.Width = 160;
        //
        // lblLog
        //
        lblLog.AutoSize = true;
        lblLog.Location = new Point(16, 250);
        lblLog.Name = "lblLog";
        lblLog.Size = new Size(120, 15);
        lblLog.Text = "Olay / mesaj günlüğü";
        //
        // rtbLog
        //
        rtbLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbLog.Location = new Point(16, 270);
        rtbLog.Name = "rtbLog";
        rtbLog.ReadOnly = true;
        rtbLog.Size = new Size(736, 250);
        rtbLog.TabIndex = 8;
        rtbLog.Text = "";
        //
        // ServerForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(770, 542);
        Controls.Add(rtbLog);
        Controls.Add(lblLog);
        Controls.Add(lvClients);
        Controls.Add(lblClients);
        Controls.Add(lblClientCount);
        Controls.Add(lblStatus);
        Controls.Add(btnStop);
        Controls.Add(btnStart);
        Controls.Add(txtPort);
        Controls.Add(lblPort);
        MinimumSize = new Size(640, 420);
        Name = "ServerForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sohbet Sunucusu";
        FormClosing += ServerForm_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }
}
