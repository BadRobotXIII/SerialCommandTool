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
			SuspendLayout();
			// 
			// comboPorts
			// 
			comboPorts.DropDownStyle = ComboBoxStyle.DropDownList;
			comboPorts.FormattingEnabled = true;
			comboPorts.Location = new Point(115, 13);
			comboPorts.Name = "comboPorts";
			comboPorts.Size = new Size(257, 23);
			comboPorts.TabIndex = 0;
			comboPorts.SelectedIndexChanged += comboPorts_SelectedIndexChanged;
			// 
			// btnRefreshPorts
			// 
			btnRefreshPorts.Location = new Point(378, 15);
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
			btnSend.Location = new Point(638, 15);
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
			txtFilePreview.Location = new Point(12, 108);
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
			lblPort.Location = new Point(44, 15);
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
			btnRefreshConfigs.Location = new Point(378, 50);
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
			comboConfigs.Location = new Point(115, 51);
			comboConfigs.Name = "comboConfigs";
			comboConfigs.Size = new Size(257, 23);
			comboConfigs.TabIndex = 8;
			comboConfigs.SelectedIndexChanged += comboConfigs_SelectedIndexChanged;
			// 
			// lblConfigs
			// 
			lblConfigs.AutoSize = true;
			lblConfigs.Location = new Point(12, 54);
			lblConfigs.Name = "lblConfigs";
			lblConfigs.Size = new Size(100, 15);
			lblConfigs.TabIndex = 10;
			lblConfigs.Text = "Machine Configs:";
			// 
			// lblCmdTx
			// 
			lblCmdTx.AutoSize = true;
			lblCmdTx.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
			lblCmdTx.Location = new Point(250, 88);
			lblCmdTx.Name = "lblCmdTx";
			lblCmdTx.Size = new Size(86, 15);
			lblCmdTx.TabIndex = 14;
			lblCmdTx.Text = "Commands TX";
			// 
			// lblRespRx
			// 
			lblRespRx.AutoSize = true;
			lblRespRx.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
			lblRespRx.Location = new Point(488, 88);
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
			txtCmdRx.Location = new Point(488, 108);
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
			lblFilePreview.Location = new Point(12, 88);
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
			txtCmdTx.Location = new Point(250, 108);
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
			btnCmdRxClear.Location = new Point(673, 84);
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
			btnCmdTxClear.Location = new Point(435, 84);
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
			lblWriteFile.Location = new Point(560, 19);
			lblWriteFile.Name = "lblWriteFile";
			lblWriteFile.Size = new Size(76, 15);
			lblWriteFile.TabIndex = 23;
			lblWriteFile.Text = "Write Device:";
			// 
			// txtCmdSingle
			// 
			txtCmdSingle.Location = new Point(532, 50);
			txtCmdSingle.Name = "txtCmdSingle";
			txtCmdSingle.Size = new Size(100, 23);
			txtCmdSingle.TabIndex = 24;
			// 
			// btnSingleCmdSend
			// 
			btnSingleCmdSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnSingleCmdSend.Location = new Point(638, 50);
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
			lblSingleCmd.Location = new Point(459, 54);
			lblSingleCmd.Name = "lblSingleCmd";
			lblSingleCmd.Size = new Size(67, 15);
			lblSingleCmd.TabIndex = 26;
			lblSingleCmd.Text = "Command:";
			// 
			// Form1
			// 
			AutoScaleMode = AutoScaleMode.None;
			ClientSize = new Size(725, 589);
			Controls.Add(lblSingleCmd);
			Controls.Add(btnSingleCmdSend);
			Controls.Add(txtCmdSingle);
			Controls.Add(lblWriteFile);
			Controls.Add(btnCmdTxClear);
			Controls.Add(btnCmdRxClear);
			Controls.Add(txtCmdTx);
			Controls.Add(lblFilePreview);
			Controls.Add(txtCmdRx);
			Controls.Add(lblRespRx);
			Controls.Add(lblCmdTx);
			Controls.Add(btnRefreshConfigs);
			Controls.Add(comboConfigs);
			Controls.Add(lblConfigs);
			Controls.Add(lblStatus);
			Controls.Add(txtFilePreview);
			Controls.Add(btnSend);
			Controls.Add(btnRefreshPorts);
			Controls.Add(comboPorts);
			Controls.Add(lblPort);
			MaximumSize = new Size(741, 628);
			MinimumSize = new Size(741, 628);
			Name = "Form1";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Serial Command Tool";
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
	}
}
