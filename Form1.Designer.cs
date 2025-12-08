namespace SerialCommandTool {
	partial class Form1 {
		private System.ComponentModel.IContainer components = null;

		private System.Windows.Forms.ComboBox comboPorts;
		private System.Windows.Forms.Button btnRefreshPorts;
		private System.Windows.Forms.Button btnSend;
		private System.Windows.Forms.TextBox txtFilePreview;
		private System.Windows.Forms.Label lblStatus;
		private System.Windows.Forms.Label lblPort;
		private System.Windows.Forms.Label lblFile;

		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent() {
			comboPorts = new ComboBox();
			btnRefreshPorts = new Button();
			btnSend = new Button();
			txtFilePreview = new TextBox();
			lblStatus = new Label();
			lblPort = new Label();
			lblFile = new Label();
			btnRefreshConfigs = new Button();
			comboConfigs = new ComboBox();
			lblConfigs = new Label();
			lblCmdTx = new Label();
			lblRespRx = new Label();
			txtCmdRx = new TextBox();
			lblFilePreview = new Label();
			txtCmdTx = new TextBox();
			btnCmdRxClear = new Button();
			btnCmdTxClear = new Button();
			lblWriteFile = new Label();
			txtCmdSingle = new TextBox();
			btnSingleCmdSend = new Button();
			lblSingleCmd = new Label();
			tabPage1 = new TabPage();
			lblStopBits = new Label();
			comboStopBits = new ComboBox();
			comboParity = new ComboBox();
			comboDataBits = new ComboBox();
			comboBaud = new ComboBox();
			lblParity = new Label();
			lblBits = new Label();
			lblBaud = new Label();
			tabPage2 = new TabPage();
			tabCtrlMain = new TabControl();
			tabPage1.SuspendLayout();
			tabPage2.SuspendLayout();
			tabCtrlMain.SuspendLayout();
			SuspendLayout();
			// 
			// comboPorts
			// 
			comboPorts.DropDownStyle = ComboBoxStyle.DropDownList;
			comboPorts.FormattingEnabled = true;
			comboPorts.Location = new Point(111, 3);
			comboPorts.Name = "comboPorts";
			comboPorts.Size = new Size(257, 23);
			comboPorts.TabIndex = 0;
			comboPorts.SelectedIndexChanged += comboPorts_SelectedIndexChanged;
			// 
			// btnRefreshPorts
			// 
			btnRefreshPorts.Location = new Point(374, 2);
			btnRefreshPorts.Name = "btnRefreshPorts";
			btnRefreshPorts.Size = new Size(75, 23);
			btnRefreshPorts.TabIndex = 1;
			btnRefreshPorts.Text = "Refresh";
			btnRefreshPorts.UseVisualStyleBackColor = true;
			btnRefreshPorts.Click += btnRefreshPorts_Click;
			// 
			// btnSend
			// 
			btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnSend.Location = new Point(660, 3);
			btnSend.Name = "btnSend";
			btnSend.Size = new Size(75, 23);
			btnSend.TabIndex = 4;
			btnSend.Text = "Send";
			btnSend.UseVisualStyleBackColor = true;
			btnSend.Click += btnSend_Click;
			// 
			// txtFilePreview
			// 
			txtFilePreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			txtFilePreview.Location = new Point(8, 85);
			txtFilePreview.Multiline = true;
			txtFilePreview.Name = "txtFilePreview";
			txtFilePreview.ReadOnly = true;
			txtFilePreview.ScrollBars = ScrollBars.Vertical;
			txtFilePreview.Size = new Size(232, 450);
			txtFilePreview.TabIndex = 5;
			txtFilePreview.WordWrap = false;
			// 
			// lblStatus
			// 
			lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			lblStatus.AutoSize = true;
			lblStatus.Location = new Point(12, 567);
			lblStatus.Name = "lblStatus";
			lblStatus.Size = new Size(42, 15);
			lblStatus.TabIndex = 6;
			lblStatus.Text = "Ready.";
			// 
			// lblPort
			// 
			lblPort.AutoSize = true;
			lblPort.Location = new Point(9, 3);
			lblPort.Name = "lblPort";
			lblPort.Size = new Size(68, 15);
			lblPort.TabIndex = 7;
			lblPort.Text = "COM Ports:";
			// 
			// lblFile
			// 
			lblFile.AutoSize = true;
			lblFile.Location = new Point(12, 362);
			lblFile.Name = "lblFile";
			lblFile.Size = new Size(100, 23);
			lblFile.TabIndex = 0;
			lblFile.Visible = false;
			// 
			// btnRefreshConfigs
			// 
			btnRefreshConfigs.Location = new Point(374, 28);
			btnRefreshConfigs.Name = "btnRefreshConfigs";
			btnRefreshConfigs.Size = new Size(75, 23);
			btnRefreshConfigs.TabIndex = 9;
			btnRefreshConfigs.Text = "Refresh";
			btnRefreshConfigs.UseVisualStyleBackColor = true;
			btnRefreshConfigs.Click += btnRefreshConfigs_Click;
			// 
			// comboConfigs
			// 
			comboConfigs.DropDownStyle = ComboBoxStyle.DropDownList;
			comboConfigs.FormattingEnabled = true;
			comboConfigs.Location = new Point(111, 28);
			comboConfigs.Name = "comboConfigs";
			comboConfigs.Size = new Size(257, 23);
			comboConfigs.TabIndex = 8;
			comboConfigs.SelectedIndexChanged += comboConfigs_SelectedIndexChanged;
			// 
			// lblConfigs
			// 
			lblConfigs.AutoSize = true;
			lblConfigs.Location = new Point(8, 32);
			lblConfigs.Name = "lblConfigs";
			lblConfigs.Size = new Size(100, 15);
			lblConfigs.TabIndex = 10;
			lblConfigs.Text = "Machine Configs:";
			// 
			// lblCmdTx
			// 
			lblCmdTx.AutoSize = true;
			lblCmdTx.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
			lblCmdTx.Location = new Point(253, 65);
			lblCmdTx.Name = "lblCmdTx";
			lblCmdTx.Size = new Size(86, 15);
			lblCmdTx.TabIndex = 14;
			lblCmdTx.Text = "Commands TX";
			// 
			// lblRespRx
			// 
			lblRespRx.AutoSize = true;
			lblRespRx.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
			lblRespRx.Location = new Point(498, 65);
			lblRespRx.Name = "lblRespRx";
			lblRespRx.Size = new Size(74, 15);
			lblRespRx.TabIndex = 15;
			lblRespRx.Text = "Response RX";
			// 
			// txtCmdRx
			// 
			txtCmdRx.AcceptsReturn = true;
			txtCmdRx.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			txtCmdRx.BackColor = Color.Black;
			txtCmdRx.BorderStyle = BorderStyle.None;
			txtCmdRx.Font = new Font("Segoe UI", 11.25F);
			txtCmdRx.ForeColor = Color.Yellow;
			txtCmdRx.Location = new Point(498, 84);
			txtCmdRx.Multiline = true;
			txtCmdRx.Name = "txtCmdRx";
			txtCmdRx.ReadOnly = true;
			txtCmdRx.ScrollBars = ScrollBars.Vertical;
			txtCmdRx.Size = new Size(232, 450);
			txtCmdRx.TabIndex = 17;
			txtCmdRx.WordWrap = false;
			// 
			// lblFilePreview
			// 
			lblFilePreview.AutoSize = true;
			lblFilePreview.FlatStyle = FlatStyle.Flat;
			lblFilePreview.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
			lblFilePreview.Location = new Point(8, 65);
			lblFilePreview.Name = "lblFilePreview";
			lblFilePreview.Size = new Size(69, 15);
			lblFilePreview.TabIndex = 18;
			lblFilePreview.Text = "File Preview";
			// 
			// txtCmdTx
			// 
			txtCmdTx.AcceptsReturn = true;
			txtCmdTx.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			txtCmdTx.BackColor = Color.Black;
			txtCmdTx.BorderStyle = BorderStyle.None;
			txtCmdTx.Font = new Font("Segoe UI", 11.25F);
			txtCmdTx.ForeColor = Color.Yellow;
			txtCmdTx.Location = new Point(253, 85);
			txtCmdTx.Multiline = true;
			txtCmdTx.Name = "txtCmdTx";
			txtCmdTx.ReadOnly = true;
			txtCmdTx.ScrollBars = ScrollBars.Vertical;
			txtCmdTx.Size = new Size(232, 450);
			txtCmdTx.TabIndex = 19;
			txtCmdTx.WordWrap = false;
			// 
			// btnCmdRxClear
			// 
			btnCmdRxClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnCmdRxClear.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnCmdRxClear.Location = new Point(683, 61);
			btnCmdRxClear.Name = "btnCmdRxClear";
			btnCmdRxClear.Size = new Size(47, 23);
			btnCmdRxClear.TabIndex = 21;
			btnCmdRxClear.Text = " Clear";
			btnCmdRxClear.UseVisualStyleBackColor = true;
			btnCmdRxClear.Click += btnCmdRxClear_Click;
			// 
			// btnCmdTxClear
			// 
			btnCmdTxClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnCmdTxClear.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnCmdTxClear.Location = new Point(438, 61);
			btnCmdTxClear.Name = "btnCmdTxClear";
			btnCmdTxClear.Size = new Size(47, 23);
			btnCmdTxClear.TabIndex = 22;
			btnCmdTxClear.Text = " Clear";
			btnCmdTxClear.UseVisualStyleBackColor = true;
			btnCmdTxClear.Click += btnCmdTxClear_Click;
			// 
			// lblWriteFile
			// 
			lblWriteFile.AutoSize = true;
			lblWriteFile.Location = new Point(578, 7);
			lblWriteFile.Name = "lblWriteFile";
			lblWriteFile.Size = new Size(76, 15);
			lblWriteFile.TabIndex = 23;
			lblWriteFile.Text = "Write Device:";
			// 
			// txtCmdSingle
			// 
			txtCmdSingle.Location = new Point(554, 27);
			txtCmdSingle.Name = "txtCmdSingle";
			txtCmdSingle.Size = new Size(100, 23);
			txtCmdSingle.TabIndex = 24;
			// 
			// btnSingleCmdSend
			// 
			btnSingleCmdSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnSingleCmdSend.Location = new Point(660, 27);
			btnSingleCmdSend.Name = "btnSingleCmdSend";
			btnSingleCmdSend.Size = new Size(75, 23);
			btnSingleCmdSend.TabIndex = 25;
			btnSingleCmdSend.Text = "Send";
			btnSingleCmdSend.UseVisualStyleBackColor = true;
			btnSingleCmdSend.Click += btnSingleCmdSend_Click;
			// 
			// lblSingleCmd
			// 
			lblSingleCmd.AutoSize = true;
			lblSingleCmd.Location = new Point(481, 31);
			lblSingleCmd.Name = "lblSingleCmd";
			lblSingleCmd.Size = new Size(67, 15);
			lblSingleCmd.TabIndex = 26;
			lblSingleCmd.Text = "Command:";
			// 
			// tabPage1
			// 
			tabPage1.Controls.Add(lblStopBits);
			tabPage1.Controls.Add(comboStopBits);
			tabPage1.Controls.Add(comboParity);
			tabPage1.Controls.Add(comboDataBits);
			tabPage1.Controls.Add(comboBaud);
			tabPage1.Controls.Add(lblParity);
			tabPage1.Controls.Add(lblBits);
			tabPage1.Controls.Add(lblBaud);
			tabPage1.Location = new Point(4, 24);
			tabPage1.Name = "tabPage1";
			tabPage1.Padding = new Padding(3);
			tabPage1.Size = new Size(738, 563);
			tabPage1.TabIndex = 0;
			tabPage1.Text = "Settings";
			tabPage1.UseVisualStyleBackColor = true;
			// 
			// lblStopBits
			// 
			lblStopBits.AutoSize = true;
			lblStopBits.Location = new Point(23, 116);
			lblStopBits.Name = "lblStopBits";
			lblStopBits.Size = new Size(56, 15);
			lblStopBits.TabIndex = 8;
			lblStopBits.Text = "Stop Bits:";
			// 
			// comboStopBits
			// 
			comboStopBits.FormattingEnabled = true;
			comboStopBits.Items.AddRange(new object[] { "0", "1", "2", "1.5" });
			comboStopBits.Location = new Point(96, 113);
			comboStopBits.Name = "comboStopBits";
			comboStopBits.Size = new Size(121, 23);
			comboStopBits.TabIndex = 7;
			comboStopBits.SelectedIndexChanged += comboSettings_SelectedIndexChanged;
			// 
			// comboParity
			// 
			comboParity.FormattingEnabled = true;
			comboParity.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
			comboParity.Location = new Point(96, 84);
			comboParity.Name = "comboParity";
			comboParity.Size = new Size(121, 23);
			comboParity.TabIndex = 6;
			comboParity.SelectedIndexChanged += comboSettings_SelectedIndexChanged;
			// 
			// comboDataBits
			// 
			comboDataBits.FormattingEnabled = true;
			comboDataBits.Items.AddRange(new object[] { "4", "5", "6", "7", "8" });
			comboDataBits.Location = new Point(96, 55);
			comboDataBits.Name = "comboDataBits";
			comboDataBits.Size = new Size(121, 23);
			comboDataBits.TabIndex = 5;
			comboDataBits.SelectedIndexChanged += comboSettings_SelectedIndexChanged;
			// 
			// comboBaud
			// 
			comboBaud.FormattingEnabled = true;
			comboBaud.Items.AddRange(new object[] { "7200", "9600", "1440", "19200", "38400", "128000" });
			comboBaud.Location = new Point(96, 23);
			comboBaud.Name = "comboBaud";
			comboBaud.Size = new Size(121, 23);
			comboBaud.TabIndex = 4;
			comboBaud.Tag = "";
			comboBaud.SelectedIndexChanged += comboSettings_SelectedIndexChanged;
			// 
			// lblParity
			// 
			lblParity.AutoSize = true;
			lblParity.Location = new Point(39, 88);
			lblParity.Name = "lblParity";
			lblParity.Size = new Size(40, 15);
			lblParity.TabIndex = 2;
			lblParity.Text = "Parity:";
			// 
			// lblBits
			// 
			lblBits.AutoSize = true;
			lblBits.Location = new Point(23, 59);
			lblBits.Name = "lblBits";
			lblBits.Size = new Size(56, 15);
			lblBits.TabIndex = 1;
			lblBits.Text = "Data Bits:";
			// 
			// lblBaud
			// 
			lblBaud.AutoSize = true;
			lblBaud.Location = new Point(16, 27);
			lblBaud.Name = "lblBaud";
			lblBaud.Size = new Size(63, 15);
			lblBaud.TabIndex = 0;
			lblBaud.Text = "Baud Rate:";
			// 
			// tabPage2
			// 
			tabPage2.Controls.Add(lblCmdTx);
			tabPage2.Controls.Add(lblFilePreview);
			tabPage2.Controls.Add(btnSingleCmdSend);
			tabPage2.Controls.Add(lblSingleCmd);
			tabPage2.Controls.Add(lblPort);
			tabPage2.Controls.Add(comboPorts);
			tabPage2.Controls.Add(lblConfigs);
			tabPage2.Controls.Add(comboConfigs);
			tabPage2.Controls.Add(btnRefreshConfigs);
			tabPage2.Controls.Add(txtCmdSingle);
			tabPage2.Controls.Add(btnRefreshPorts);
			tabPage2.Controls.Add(btnCmdTxClear);
			tabPage2.Controls.Add(lblWriteFile);
			tabPage2.Controls.Add(btnCmdRxClear);
			tabPage2.Controls.Add(lblRespRx);
			tabPage2.Controls.Add(txtFilePreview);
			tabPage2.Controls.Add(txtCmdTx);
			tabPage2.Controls.Add(btnSend);
			tabPage2.Controls.Add(txtCmdRx);
			tabPage2.Location = new Point(4, 24);
			tabPage2.Name = "tabPage2";
			tabPage2.Padding = new Padding(3);
			tabPage2.Size = new Size(738, 563);
			tabPage2.TabIndex = 1;
			tabPage2.Text = "Main";
			tabPage2.UseVisualStyleBackColor = true;
			// 
			// tabCtrlMain
			// 
			tabCtrlMain.Controls.Add(tabPage2);
			tabCtrlMain.Controls.Add(tabPage1);
			tabCtrlMain.Location = new Point(0, -1);
			tabCtrlMain.Name = "tabCtrlMain";
			tabCtrlMain.SelectedIndex = 0;
			tabCtrlMain.Size = new Size(746, 591);
			tabCtrlMain.TabIndex = 27;
			// 
			// Form1
			// 
			AutoScaleMode = AutoScaleMode.None;
			ClientSize = new Size(751, 589);
			Controls.Add(lblStatus);
			Controls.Add(tabCtrlMain);
			MinimumSize = new Size(741, 628);
			Name = "Form1";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Serial Command Tool";
			tabPage1.ResumeLayout(false);
			tabPage1.PerformLayout();
			tabPage2.ResumeLayout(false);
			tabPage2.PerformLayout();
			tabCtrlMain.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();

		}

		private Button btnRefreshConfigs;
		private ComboBox comboConfigs;
		private Label lblConfigs;
		private TextBox txtCmdSingle;
		private TextBox textBox2;
		private Label label1;
		private Label lblCmdTx;
		private Label lblRespRx;
		private TextBox textBox3;
		private TextBox txtCmdRx;
		private Label lblFilePreview;
		private TextBox txtCmdTx;
		private Button btnCmdRxClear;
		private Button btnCmdTxClear;
		private Label lblWriteFile;
		private TextBox textBox4;
		private Button btnSingleCmdSend;
		private Label lblSingleCmd;
		private TabPage tabPage1;
		private TabPage tabPage2;
		private TabControl tabCtrlMain;
		private Label lblParity;
		private Label lblBits;
		private Label lblBaud;
		private ComboBox comboStopBits;
		private ComboBox comboParity;
		private ComboBox comboDataBits;
		private ComboBox comboBaud;
		private Label lblStopBits;
	}
}
