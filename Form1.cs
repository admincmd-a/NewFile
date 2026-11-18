using Microsoft.Win32;

namespace NewFile__ {
	public partial class newFile : Form {

		/// <summary>
		/// 读取注册表中的历史记录
		/// </summary>

		const string historyPath = @"Software\xyz.admincmd.newfile";
		const string historyKey = @"NewFileHistory";
		const char historyValueSplitChar = '\u007C'; // U+007C 竖线 "|" ，选择为非法文件名字符防止用户命名受干扰

		void SetRegistryHistory(string[] history) {
			using (RegistryKey key = Registry.CurrentUser.CreateSubKey(historyKey)) {
				if (key != null) {
					try {
						string value = string.Join(historyValueSplitChar.ToString(), history); 
						key.SetValue(historyKey, "item1,item2,item3");
					} catch (Exception error) {
						_ = TaskDialog.ShowDialog(
							this,
							new TaskDialogPage() {
								Caption = "NewFile++",
								Heading = "Write Register Error",
								Text = "Unkown Error: " + error.ToString(),
								Icon = TaskDialogIcon.Error,
							}
						);

					}
				}

			}
		}

		string[] GetRegistryHistory() {
			using (RegistryKey key = Registry.CurrentUser.OpenSubKey(historyKey)) {
				if (key != null) {
					try {
						string? value = key.GetValue(historyKey) as string;
						if (string.IsNullOrEmpty(value)) return [];
						string[] keyValue = (value).Split(historyValueSplitChar);

						return keyValue;
					} catch (Exception error) {
						_ = TaskDialog.ShowDialog(
							this,
							new TaskDialogPage() {
								Caption = "NewFile++",
								Heading = "Read Register Error",
								Text = "Unkown Error: " + error.ToString(),
								Icon = TaskDialogIcon.Error,
							}
						);
						return [];
					}
				}
				return [];
			}
		}

		public newFile() {
			InitializeComponent();
		}

		private void newFile_Load(object sender, EventArgs e) {

		}
	}
}
