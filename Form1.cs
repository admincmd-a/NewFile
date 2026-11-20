using Microsoft.Win32;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NewFile__ {

	internal enum newFileShellNew { 
		// 创建文件需要调用命令
		Command,
		// 创建空文件
		NullFile,
		// 从某个地方复制文件
		FileName,
		// 二进制数据
		Data,
		// 注册表未定义
		Null 
	}
	public partial class newFile : Form {

		/// <summary>
		/// 读取注册表中的历史记录
		/// </summary>

		const string programPath = @"Software\xyz.admincmd.newfile";
		const string historyKey = "NewFileHistory";
		const char historyValueSplitChar = '\u007C'; // U+007C 竖线 "|" ，选择为非法文件名字符防止用户命名受干扰

		string path = @"";
		char[] invalidChars = Path.GetInvalidFileNameChars(); // 取到非法字符

		void SetRegistryHistory(string[] history) {
			using RegistryKey key = Registry.CurrentUser.CreateSubKey(programPath);
			if (key != null) {
				try {
					key.SetValue(historyKey, string.Join(historyValueSplitChar.ToString(), history));
				} catch (Exception error) {
					showError("Write Register Error", "Unknown" + error.ToString());
				}
			}
		}

		string[] GetRegistryHistory() {
			using RegistryKey? key = Registry.CurrentUser.OpenSubKey(programPath);
			if (key != null) {
				try {
					string? value = key.GetValue(historyKey) as string;
					if (string.IsNullOrEmpty(value)) return [];
					string[] keyValue = (value).Split(historyValueSplitChar);

					return keyValue;
				} catch (Exception error) {
					showError("Read Register Error", "Unknown" + error.ToString());
					return [];
				}
			} else {
				return [];
			}
		}


		/// <summary>
		/// 窗口的方法
		/// </summary>

		public newFile() {
			InitializeComponent();
		}

		private void newFile_Load(object sender, EventArgs e) {
			string[] arguments = Environment.GetCommandLineArgs(); // 由于输入路径是有引号包裹的，此处默认第一个参数就是路径

			// 关于数组越界的问题，由于 Main(...) 创建这个窗口就一定会有一个以上的参数，所以 1 位置是一定有参数的
			string filePathInArg = arguments[1]; // Explorer.exe 传入的原始位置

			if (Directory.Exists(filePathInArg)) {
				// 符合目录路径，它是从目录背景菜单传入的
				path = filePathInArg;
			} else if (File.Exists(filePathInArg)) {
				// 符合文件路径，它是从新建菜单传入的

				// 删除最后一个斜杠后面的内容，即删除文件名 *\[...]
				path = Path.GetDirectoryName(filePathInArg) ?? string.Empty;
			} else {
				_ = TaskDialog.ShowDialog(
						this,
						new TaskDialogPage() {
							Caption = "NewFile++",
							Heading = "Path Error",
							Text = "Unkown Path: " + filePathInArg,
							Icon = TaskDialogIcon.Error,
						}
					);
				this.Close();
			}
		}

		private void okButton_Click(object sender, EventArgs e) {
			try {
				// 输入中的 \ 视为目录分隔符，统一改为 / 以便创建多级目录           删掉前导斜杠，防止奇葩行为
				string targetName = fileNameComboBox.Text.Replace('/', '\\').TrimStart('\\');
				string inputPath = Path.GetFullPath(Path.Combine(path, targetName));

				if (!checkInvalidChars(targetName)) {
					_ = TaskDialog.ShowDialog(
						this,
						new TaskDialogPage() {
							Caption = "NewFile++",
							Heading = "There are illegal characters in the file name or directory name.",
							Text = inputPath,
							Icon = TaskDialogIcon.Error,
						}
					);
					return;
				}

				string directoryPath = Path.GetDirectoryName(inputPath) ?? string.Empty; // 格式化
				string fileName = Path.GetFileName(inputPath);
				string extensionName = Path.GetExtension(inputPath);

				if (!string.IsNullOrWhiteSpace(directoryPath)) {
					// 保证传入的路径一定存在
					System.IO.Directory.CreateDirectory(directoryPath);
				} else {
					showError("Unknown Path", "Unknown Directory Path" + directoryPath);
					return;
				}

				// 如果找不到文件名，那么就只创建目录
				if (string.IsNullOrWhiteSpace(fileName)) {
					this.Close();
					return;
				}

				// 扩展名项不存在时视作 NullFile
				using RegistryKey? shellNewKey = string.IsNullOrWhiteSpace(extensionName)
					? null
					: Registry.ClassesRoot.OpenSubKey(extensionName + @"\ShellNew");

				// 按 NullFile -> Command -> FileName -> Data 的优先级确定创建方式
				newFileShellNew shellNew = GetShellNewKind(shellNewKey);
				switch (shellNew) {
					case newFileShellNew.NullFile:
					case newFileShellNew.Null:
						// 没有 ShellNew、没有匹配的键对或没有扩展名项，都创建空文件
						using (File.Create(inputPath)) { }
						break;
					case newFileShellNew.Command:
						RunShellNewCommand(shellNewKey!, inputPath);
						break;
					case newFileShellNew.FileName:
						CopyShellNewFile(shellNewKey!, inputPath);
						break;
					case newFileShellNew.Data:
						WriteShellNewData(shellNewKey!, inputPath);
						break;
				}

				this.Close();
			} catch (Exception error) {
				_ = TaskDialog.ShowDialog(
						new Form(),
						new TaskDialogPage() {
							Caption = "NewFile++",
							Heading = "Create File Error",
							Text = error.Message,
							Icon = TaskDialogIcon.Error,
						}
					);
			}
		}

		/// <summary>
		/// 检查路径是否合法
		/// </summary>
		/// <param name="str">要检查的文本</param>
		/// <returns>路径合法？</returns>
		private static bool checkInvalidChars(string str) {
			if (string.IsNullOrWhiteSpace(str)) return false;

			// 输入中的 \ 视为目录分隔符，统一改为 / 以便创建多级目录
			string targetName = str.Replace('/', '\\');

			// 按 / 拆分为各级目录名和文件名，分别检查非法字符
			string[] nameParts = targetName.Split('\\', StringSplitOptions.RemoveEmptyEntries);
			foreach (string namePart in nameParts) {
				foreach (char invalidChar in Path.GetInvalidFileNameChars()) { // 搜索文件名和目录名中的非法字符
					if (namePart.Contains(invalidChar)) {
						return false;
					}
				}
			}
			return true;
		}

		/// <summary>
		/// 在 ShellNew 项中按优先级查找创建文件的方式。
		/// 未找到（包括没有 ShellNew 项等各种稀奇古怪的问题）时返回 <see cref="newFileShellNew.Null"/>。
		/// AIGC
		/// </summary>
		private static newFileShellNew GetShellNewKind(RegistryKey? shellNewKey) {
			if (shellNewKey == null) return newFileShellNew.Null;

			string[] valueNames;
			try {
				valueNames = shellNewKey.GetValueNames();
			} catch (Exception) {
				return newFileShellNew.Null;
			}

			bool HasValue(string name) =>
				valueNames.Any(valueName => string.Equals(valueName, name, StringComparison.OrdinalIgnoreCase));

			if (HasValue("NullFile")) return newFileShellNew.NullFile;
			if (HasValue("Command")) return newFileShellNew.Command;
			if (HasValue("FileName")) return newFileShellNew.FileName;
			if (HasValue("Data")) return newFileShellNew.Data;

			return newFileShellNew.Null;
		}

		/// <summary>
		/// Command：执行注册表中的命令，并把 inputPath 作为 %1 传入。
		/// AIGC
		/// </summary>
		private static void RunShellNewCommand(RegistryKey shellNewKey, string inputPath) {
			string? command = shellNewKey.GetValue("Command") as string;
			if (string.IsNullOrWhiteSpace(command)) {
				throw new InvalidOperationException("The ShellNew Command value is empty.");
			}

			command = Environment.ExpandEnvironmentVariables(command);
			string quotedPath = "\"" + inputPath + "\"";

			// 兼容 "%1" 与 %1 两种写法，未包含占位符时把路径追加到末尾
			if (command.Contains("\"%1\"", StringComparison.OrdinalIgnoreCase)) {
				command = command.Replace("\"%1\"", quotedPath, StringComparison.OrdinalIgnoreCase);
			} else if (command.Contains("%1", StringComparison.OrdinalIgnoreCase)) {
				command = command.Replace("%1", quotedPath, StringComparison.OrdinalIgnoreCase);
			} else {
				command = command + " " + quotedPath;
			}

			SplitCommand(command, out string executable, out string arguments);
			if (string.IsNullOrWhiteSpace(executable)) {
				throw new InvalidOperationException("The ShellNew Command value is invalid.");
			}

			Process.Start(new ProcessStartInfo {
				FileName = executable,
				Arguments = arguments,
				UseShellExecute = true,
			});
		}

		/// <summary>
		/// 把命令行拆分为可执行文件与参数，支持带引号的路径。
		/// AIGC
		/// </summary>
		private static void SplitCommand(string command, out string executable, out string arguments) {
			command = command.Trim();
			if (command.StartsWith('"')) {
				int closingQuote = command.IndexOf('"', 1);
				if (closingQuote < 0) {
					executable = command.Trim('"');
					arguments = string.Empty;
				} else {
					executable = command[1..closingQuote];
					arguments = command[(closingQuote + 1)..].TrimStart();
				}
			} else {
				int firstSpace = command.IndexOf(' ');
				if (firstSpace < 0) {
					executable = command;
					arguments = string.Empty;
				} else {
					executable = command[..firstSpace];
					arguments = command[(firstSpace + 1)..].TrimStart();
				}
			}
		}

		/// <summary>
		/// FileName：从注册表指定的文件复制出目标文件。
		/// AIGC
		/// </summary>
		private static void CopyShellNewFile(RegistryKey shellNewKey, string inputPath) {
			string? sourcePath = shellNewKey.GetValue("FileName") as string;
			if (string.IsNullOrWhiteSpace(sourcePath)) {
				throw new InvalidOperationException("The ShellNew FileName value is empty.");
			}

			sourcePath = Environment.ExpandEnvironmentVariables(sourcePath);
			if (!File.Exists(sourcePath)) {
				throw new FileNotFoundException("The ShellNew source file does not exist.", sourcePath);
			}

			File.Copy(sourcePath, inputPath, overwrite: true);
		}

		/// <summary>
		/// Data：把注册表中的二进制数据写入目标文件。
		/// AIGC
		/// </summary>
		private static void WriteShellNewData(RegistryKey shellNewKey, string inputPath) {
			object? data = shellNewKey.GetValue("Data");
			if (data is byte[] bytes) {
				File.WriteAllBytes(inputPath, bytes);
			} else if (data is string text) {
				File.WriteAllText(inputPath, text);
			} else {
				throw new InvalidOperationException("The ShellNew Data value is invalid.");
			}
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) {

		}

		private void fileNameComboBox_TextChanged(object sender, EventArgs e) {
			string fileName = fileNameComboBox.Text;
			if (string.IsNullOrWhiteSpace(fileName)) {
				okButton.Enabled = false;
			} else {
				okButton.Enabled = true;
			}
		}

		private void cancelButton_Click(object sender, EventArgs e) {
			this.Close();
		}

		private void showError(string head, string text) {
			_ = TaskDialog.ShowDialog(
				  this,
				  new TaskDialogPage() {
					  Caption = "NewFile++",
					  Heading = head,
					  Text = text,
					  Icon = TaskDialogIcon.Error,
				  }
			);
			this.Close();
		}
	}
}
