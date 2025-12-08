using System.IO.Ports;
using System.Management;

namespace SerialCommandTool {
	public partial class Form1 : Form {
		private string _filePath;
		private string _configDirectory = "ConfigFiles";
		private string _fileContents;
		string[] _patterns = { "*.txt", "*.config", "*.cnfg", "*.ini" };
		string[] _configExtensions = { ".txt", ".config", ".cnfg", ".ini" };
		string[] _ports;
		PortSettings _portSettings;

		private struct PortSettings {
			public int BaudRate { get; set; }
			public Parity Parity { get; set; }
			public int DataBits { get; set; }
			public StopBits StopBits { get; set; }

			public PortSettings(int baudRate, Parity parity, int dataBits, StopBits stopBits) {
				BaudRate = baudRate;
				Parity = parity;
				DataBits = dataBits;
				StopBits = stopBits;
			}
		}

		public Form1() {
			InitializeComponent();
			LoadConfigs();
			LoadPorts();
			_portSettings = new PortSettings(9600, Parity.None, 8, StopBits.One);
			comboBaud.SelectedIndex = 1;
			comboParity.SelectedIndex = 0;
			comboDataBits.SelectedIndex = 4;
			comboStopBits.SelectedIndex = 1;

		}

		private void LoadConfigs() {
			_filePath = AppDomain.CurrentDomain.BaseDirectory;
			_filePath = Path.Combine(_filePath, _configDirectory);


			comboConfigs.Items.Clear();
			if (!Directory.Exists(_filePath)) {
				Directory.CreateDirectory(_filePath);
			}

			foreach (string pattern in _patterns) {
				string[] files = Directory.GetFiles(_filePath, pattern);
				foreach (string file in files) {
					comboConfigs.Items.Add(Path.GetFileNameWithoutExtension(file));
				}
			}

			if (comboConfigs.Items.Count > 0) {
				comboConfigs.SelectedIndex = 0;
			}

		}

		private void LoadPorts() {
			comboPorts.Items.Clear();


			try {
				using (var searcher = new ManagementObjectSearcher(
						   "SELECT Name FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'")) {

					var items = new List<string>();

					foreach (var obj in searcher.Get()) {
						string? name = obj["Name"]?.ToString();
						if (!string.IsNullOrWhiteSpace(name)) {
							items.Add(name);
						}
					}

					items.Sort();
					comboPorts.Items.AddRange(items.ToArray());
					_ports = SerialPort.GetPortNames().ToArray();
				}
			}
			catch {
				_ports = SerialPort.GetPortNames().OrderBy(p => p).ToArray();
				comboPorts.Items.AddRange(_ports);
			}

			if (comboPorts.Items.Count > 0) {
				comboPorts.SelectedIndex = 0;
			}
		}


		private void btnRefreshPorts_Click(object sender, EventArgs e) {
			LoadPorts();
		}

		private void btnSend_Click(object sender, EventArgs e) {

			btnSend.Enabled = false;


			if (string.IsNullOrWhiteSpace(_fileContents)) {
				MessageBox.Show("Load a command file first.", "Missing File",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
					btnSend.Enabled = true;
				return;
			}

			var lines = _fileContents
				.Replace("\r\n", "\n")
				.Replace("\r", "\n")
				.Split(new[] { '\n' }, StringSplitOptions.None);

			string port = SendLines(lines);
			string configName = comboConfigs.SelectedItem?.ToString() ?? "Unknown";
			if (port == null) {
				lblStatus.Text = $"Bad port. Failed to send commands";
			}
			else {
				lblStatus.Text = $"Commands from '{configName}' sent on {port}.";
			}
			btnSend.Enabled = true;
		}

		private void comboPorts_SelectedIndexChanged(object sender, EventArgs e) {

		}

		private void btnRefreshConfigs_Click(object sender, EventArgs e) {
			LoadConfigs();
		}

		private void comboConfigs_SelectedIndexChanged(object sender, EventArgs e) {
			if (comboConfigs.SelectedItem == null)
				return;
			string selectedConfig = comboConfigs.SelectedItem.ToString();
			_filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _configDirectory);

			string filePath = Path.Combine(_filePath, selectedConfig);
			foreach (string pattern in _configExtensions) {
				string file = filePath + Path.GetExtension(pattern);
				if (File.Exists(file)) {
					_filePath = file;
					_fileContents = File.ReadAllText(file);
					txtFilePreview.Text = _fileContents;
					lblStatus.Text = $"Loaded {_filePath}";
					return;
				}
			}

			lblStatus.Text = "File not found.";
			_filePath = null;
			_fileContents = null;
			txtFilePreview.Clear();
		}

		private void btnCmdRxClear_Click(object sender, EventArgs e) {
			txtCmdRx.Clear();
		}

		private void btnCmdTxClear_Click(object sender, EventArgs e) {
			txtCmdTx.Clear();
		}

		private void btnSingleCmdSend_Click(object sender, EventArgs e) {
			btnSingleCmdSend.Enabled = false;


			if (string.IsNullOrWhiteSpace(txtCmdSingle.Text)) {
				MessageBox.Show("No command found.", "Empty command",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				btnSingleCmdSend.Enabled = true;
				return;
			}

			var lines = txtCmdSingle.Text
				.Replace("\r\n", "\n")
				.Replace("\r", "\n")
				.Split(new[] { '\n' }, StringSplitOptions.None);

			string port = SendLines(lines);
			if (port == null) {
				lblStatus.Text = $"Bad port. Failed to send commands";
			}
			else {
				lblStatus.Text = $"Commands from '{txtCmdSingle.Text}' sent on {port}.";
			}
			btnSingleCmdSend.Enabled = true;
		}

		private string SendLines(IEnumerable<string> lines) {

			if (comboPorts.SelectedItem == null) {
				MessageBox.Show("Select a COM port.", "Missing Port",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return null;
			}

			string portName = null;
			foreach (var p in _ports) {
				if (comboPorts.SelectedItem.ToString().Contains(p.ToString())) {
					portName = p;
					break;
				}
			}

			int baudRate = _portSettings.BaudRate;
			Parity parity = _portSettings.Parity;
			int dataBits = _portSettings.DataBits;
			StopBits stopBits = _portSettings.StopBits;

			try {
				using (var port = new SerialPort(portName, baudRate, parity, dataBits, stopBits)) {
					port.ReadTimeout = 500;
					port.WriteTimeout = 500;
					port.NewLine = "\r";
					port.Open();

					foreach (var line in lines) {
						if (string.IsNullOrWhiteSpace(line))
							continue;

						port.WriteLine(line);
						txtCmdTx.AppendText(line + "\r\n");
						try {
							string response = port.ReadLine();
							txtCmdRx.AppendText(response + "\r\n");
						}
						catch (TimeoutException) {

						}
						System.Threading.Thread.Sleep(50);
					}
				}

			}
			catch (Exception ex) {
				portName = null;
				lblStatus.Text = "Error.";
				MessageBox.Show($"Failed to send commands:\n{ex.Message}", "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			return portName;
		}

		private void comboSettings_SelectedIndexChanged(object sender, EventArgs e) {
			if (comboBaud.SelectedItem != null) {
				_portSettings.BaudRate = int.Parse(comboBaud.SelectedItem.ToString());
			}
			if (comboParity.SelectedItem != null) {
				_portSettings.Parity = (Parity)Enum.Parse(typeof(Parity), comboParity.SelectedItem.ToString());
			}
			if (comboDataBits.SelectedItem != null) {
				_portSettings.DataBits = int.Parse(comboDataBits.SelectedItem.ToString());
			}
			if (comboStopBits.SelectedItem != null) {
				_portSettings.StopBits = (StopBits)Enum.Parse(typeof(StopBits), comboStopBits.SelectedIndex.ToString());
			}
		}
	}
}
