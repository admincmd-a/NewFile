using Microsoft.Win32;
using NewFile__.Infrastructure;
using NewFile__.Infrastructure.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NewFile__ {
	public partial class configWindow : Form {
		/// <summary>目录背景菜单在 HKEY_CLASSES_ROOT 下的位置。</summary>
		const string dirBackKeyPath = @"directory\background\shell\NewFile++";
		const string HideBasedOnVelocityId = "HideBasedOnVelocityId";
		const int HideBasedOvVelocityIdVar = 0x00639bc8;
		const string LegacyDisable = "LegacyDisable";
		const string ProgrammaticAccessOnly = "ProgrammaticAccessOnly";

		// 注册表项/值名称
		const string MuiVerb = "MUIVerb";
		const string IconValue = "Icon";
		const string HasLuaShield = "HasLUAShield";
		const string PositionValue = "Position";
		const string CommandSubKey = "command";
		const string ShellNewSubKey = "ShellNew";
		const string NullFile = "NullFile";
		const string CommandValue = "Command";
		const string IconPathValue = "IconPath";
		const string FriendlyTypeName = "FriendlyTypeName";


		// 界面上选择的图标位置，空字符串表示未选择（默认没有图标）
		string dirBackIconPath = string.Empty;
		string addIconPath = string.Empty;
		int dirBackIconIndex = 0;
		int addIconIndex = 0;

		internal enum IconEditEnum {
			DirBack,
			Add,
			Unknown,
		}

		IconEditEnum iconEditSelectIndex = IconEditEnum.Unknown;


		public configWindow() {
			InitializeComponent();
			readConfig();
		}

		/// <summary>
		/// 保存所有配置项到注册表。
		/// </summary>
		/// <returns>全部保存成功返回 true；出错时显示错误并返回 false。</returns>
		bool applyConfig() {
			try {
				saveMainWindowConfig();
				saveDirBackMenuConfig();
				saveAddMenuConfig();
				return true;
			} catch (Exception error) {
				_ = TaskDialog.ShowDialog(
					this,
					new TaskDialogPage() {
						Caption = "NewFile++",
						Heading = "Save Config Error",
						Text = error.Message,
						Icon = TaskDialogIcon.Error,
					}
				);
				return false;
			}

			/// <summary>
			/// MainWindowPage：三个 CheckBox 以控件名存入 PROGRAM_PATH，FALSE = 0，TRUE = 1。
			/// </summary>
			void saveMainWindowConfig() {
				using RegistryKey key = Registry.CurrentUser.CreateSubKey(newFile_.PROGRAM_PATH);
				setCheckBoxValue(key, main_useNoTextStyle);
				setCheckBoxValue(key, main_LoseClose);
				setCheckBoxValue(key, useNoButtonStyle);
				setCheckBoxValue(key, main_useNoneTitleBar);

			}

			/// <summary>
			/// MenuTabPage / Dir Background：目录背景菜单。
			/// </summary>
			void saveDirBackMenuConfig() {
				using RegistryKey key = Registry.ClassesRoot.CreateSubKey(dirBackKeyPath);

				// menu_dirBack_enable 未启用的时候隐藏
				if (!menu_dirBack_enable.Checked) {
					key.SetValue(HideBasedOnVelocityId, HideBasedOvVelocityIdVar, RegistryValueKind.DWord);
					key.SetValue(LegacyDisable, string.Empty, RegistryValueKind.String);
					key.SetValue(ProgrammaticAccessOnly, string.Empty, RegistryValueKind.String);
				} else {
					key.DeleteValue(HideBasedOnVelocityId, throwOnMissingValue: false);
					key.DeleteValue(LegacyDisable, throwOnMissingValue: false);
					key.DeleteValue(ProgrammaticAccessOnly, throwOnMissingValue: false);
				}

				// 菜单文本
				key.SetValue(MuiVerb, menu_dirBack_text.Text, RegistryValueKind.String);

				// 设置图标
				if (string.IsNullOrEmpty(dirBackIconPath)) {
					key.DeleteValue(IconValue, throwOnMissingValue: false);
				} else {
					key.SetValue(IconValue, dirBackIconPath + "," + dirBackIconIndex, RegistryValueKind.String);
				}

				// 设置 UAC 图标
				if (menu_dirBack_icon_useUAC.Checked) {
					key.SetValue(HasLuaShield, string.Empty, RegistryValueKind.String);
				} else {
					key.DeleteValue(HasLuaShield, throwOnMissingValue: false);
				}

				// 写位置参数
				string placeStr = string.Empty;
				switch (menu_dirBack_placeCombo.SelectedIndex) {
					case 2:
						placeStr = "bottom";
						break;
					case 1:
						placeStr = "top";
						break;
					case 0:
					default:
						placeStr = "";
						break;
				}
				;
				if (string.IsNullOrWhiteSpace(placeStr)) {
					key.DeleteValue(PositionValue, throwOnMissingValue: false);
				} else {
					key.SetValue(PositionValue, placeStr, RegistryValueKind.String);
				}

				// 设置到当前路径，%V = 资源管理器传入的目录
				using RegistryKey commandKey = key.CreateSubKey(CommandSubKey);
				commandKey.SetValue(string.Empty, $"\"{Application.ExecutablePath}\" \"%V\"", RegistryValueKind.String);
			}



			/// <summary>
			/// MenuTabPage / Add...：为扩展名创建 ShellNew 项和 FriendlyTypeName。
			/// </summary>
			void saveAddMenuConfig() {
				string extension = menu_add_extension.Text.Trim();
				string typeName = menu_add_typeName.Text.Trim();

				if (menu_add_enable.Checked) {
					using (RegistryKey shellNewKey = Registry.ClassesRoot.CreateSubKey(extension + @"\" + ShellNewSubKey)) {

						shellNewKey.SetValue(NullFile, string.Empty, RegistryValueKind.String);
						shellNewKey.SetValue(CommandValue, $"\"{Application.ExecutablePath}\" \"%1\"", RegistryValueKind.String);

						// 新建菜单的图标
						if (string.IsNullOrEmpty(addIconPath)) {
							shellNewKey.DeleteValue(IconPathValue, throwOnMissingValue: false);
						} else {
							shellNewKey.SetValue(IconPathValue, addIconPath + "," + addIconIndex, RegistryValueKind.String);
						}

						// 扩展名键，写文件类型关联
						using (RegistryKey shellKey = Registry.ClassesRoot.CreateSubKey(extension)) {
							shellKey.SetValue(string.Empty, typeName, RegistryValueKind.String);
						}

						// 菜单位置的位置注册表尚未找到
						// [...].SetValue("...", formatIconLocation(addIconLocation), RegistryValueKind.String);
					}

					// 设置类型名称的友好名称，它会显示在新建菜单里
					using RegistryKey typeNameKey = Registry.ClassesRoot.CreateSubKey(typeName);
					typeNameKey.SetValue(FriendlyTypeName, menu_add_friendlyTypeName.Text, RegistryValueKind.String);
				} else {
					// 未启用，删掉新建项目
					Registry.ClassesRoot.DeleteSubKeyTree(extension + @"\" + ShellNewSubKey, throwOnMissingSubKey: false);
				}
			}
		}


		/// <summary>
		/// 从注册表读取配置并写入界面。
		/// </summary>
		/// <returns>全部读取成功返回 true；出错时显示错误并返回 false。</returns>
		bool readConfig() {
			try {
				readMainWindowConfig();
				readDirBackMenuConfig();
				readAddMenuConfig();
				return true;
			} catch (Exception error) {
				_ = TaskDialog.ShowDialog(
					this,
					new TaskDialogPage() {
						Caption = "NewFile++",
						Heading = "Read Config Error",
						Text = error.Message,
						Icon = TaskDialogIcon.Error,
					}
				);
				return false;
			}

			// 三个 CheckBox
			void readMainWindowConfig() {
				using RegistryKey? key = Registry.CurrentUser.OpenSubKey(newFile_.PROGRAM_PATH);
				if (key == null) return;

				readCheckBoxValue(key, main_useNoTextStyle);
				readCheckBoxValue(key, main_LoseClose);
				readCheckBoxValue(key, useNoButtonStyle);
			}

			// 目录背景菜单
			void readDirBackMenuConfig() {
				using RegistryKey? key = Registry.ClassesRoot.OpenSubKey(dirBackKeyPath);
				if (key == null) {
					menu_dirBack_enable.Checked = false;
					return;
				}

				// 三个隐藏标记均不存在即启用
				menu_dirBack_enable.Checked =
					key.GetValue(HideBasedOnVelocityId) == null &&
					key.GetValue(LegacyDisable) == null &&
					key.GetValue(ProgrammaticAccessOnly) == null;

				menu_dirBack_text.Text = key.GetValue(MuiVerb) as string ?? string.Empty;

				parseIconLocation(key.GetValue(IconValue) as string, out dirBackIconPath, out dirBackIconIndex);
				showIcon(menu_dirBack_icon_iconBox, dirBackIconPath, dirBackIconIndex);

				menu_dirBack_icon_useUAC.Checked = key.GetValue(HasLuaShield) != null;

				string? position = key.GetValue(PositionValue) as string;
				menu_dirBack_placeCombo.SelectedIndex = position switch {
					"top" => 1,
					"bottom" => 2,
					_ => 0,
				};
			}

			// 新建菜单
			void readAddMenuConfig() {
				string extension = menu_add_extension.Text.Trim();
				string typeName = menu_add_typeName.Text.Trim();
				if (string.IsNullOrEmpty(extension)) return;

				using (RegistryKey? shellNewKey = Registry.ClassesRoot.OpenSubKey(extension + @"\" + ShellNewSubKey)) {
					menu_add_enable.Checked = shellNewKey != null;
					parseIconLocation(shellNewKey?.GetValue(IconPathValue) as string, out addIconPath, out addIconIndex);
					showIcon(menu_add_iconBox, addIconPath, addIconIndex);
				}

				menu_add_friendlyTypeName.Text = string.Empty;
				if (!string.IsNullOrEmpty(typeName)) {
					using RegistryKey? typeNameKey = Registry.ClassesRoot.OpenSubKey(typeName);
					menu_add_friendlyTypeName.Text = typeNameKey?.GetValue(FriendlyTypeName) as string ?? string.Empty;
				}
			}
		}



		/// <summary>
		/// 把 CheckBox 的状态以 DWORD 写入注册表：FALSE = 0，TRUE = 1。
		/// </summary>
		static void setCheckBoxValue(RegistryKey key, CheckBox checkBox) {
			key.SetValue(checkBox.Name, checkBox.Checked ? 1 : 0, RegistryValueKind.DWord);
		}

		/// <summary>读取 DWORD 值写回 CheckBox：0 = false，非 0 = true。</summary>
		static void readCheckBoxValue(RegistryKey key, CheckBox checkBox) {
			object? value = key.GetValue(checkBox.Name);
			checkBox.Checked = value is int intValue && intValue != 0;
		}

		/// <summary>拆分 "路径,索引" 形式的图标位置。</summary>
		static void parseIconLocation(string? location, out string path, out int index) {
			path = string.Empty;
			index = 0;
			if (string.IsNullOrWhiteSpace(location)) return;

			int comma = location.LastIndexOf(',');
			if (comma < 0) {
				path = location.Trim();
				return;
			}

			path = location.Substring(0, comma).Trim();
			_ = int.TryParse(location.Substring(comma + 1).Trim(), out index);
		}

		/// <summary>在 PictureBox 中显示图标，路径无效时清空。</summary>
		static void showIcon(PictureBox box, string path, int index) {
			box.Image?.Dispose();
			box.Image = null;
			if (string.IsNullOrEmpty(path)) return;

			try {
				using Icon? icon = Icon.ExtractIcon(path, index, 32);
				if (icon != null) box.Image = icon.ToBitmap();
			} catch {
				// 忽略无效图标
			}
		}



		private void UninstallCheckBox_CheckedChanged(object sender, EventArgs e) {
			uninstallButton.Enabled = UninstallCheckBox.Checked;
		}

		private void applyButton_Click(object sender, EventArgs e) {
			_ = applyConfig();
		}

		private void okButton_Click(object sender, EventArgs e) {
			if (applyConfig()) this.Close();
		}

		private void cancelButton_Click(object sender, EventArgs e) {
			this.Close();
		}

		private void menu_dirBack_icon_selectButton_Click(object sender, EventArgs e) {
			string IconPath = string.Empty;
			int IconIndex = 0;
			if (ShowPickIconDlg(this.Handle, ref IconPath, ref IconIndex)) { // 打开选择窗口
				Icon? icon = Icon.ExtractIcon(IconPath, IconIndex, 32);
				if (icon == null) {
					menu_dirBack_icon_iconBox.Image = null;
				} else {
					menu_dirBack_icon_iconBox.Image = icon.ToBitmap();
					dirBackIconIndex = IconIndex;
					dirBackIconPath = IconPath;
				}
			}
		}

		private void menu_dirBack_icon_removeButton_Click(object sender, EventArgs e) {
			menu_dirBack_icon_iconBox.Image = null;
			dirBackIconIndex = 0;
			dirBackIconPath = string.Empty;
		}

		private void menu_add_icon_select_Click(object sender, EventArgs e) {
			string IconPath = string.Empty;
			int IconIndex = 0;
			if (ShowPickIconDlg(this.Handle, ref IconPath, ref IconIndex)) {
				Icon? icon = Icon.ExtractIcon(IconPath, IconIndex, 32);
				if (icon == null) {
					menu_add_iconBox.Image = null;
				} else {
					menu_add_iconBox.Image = icon.ToBitmap();
					addIconPath = IconPath;
					addIconIndex = IconIndex;
				}
			}
		}

		private void menu_add_icon_remove_Click(object sender, EventArgs e) {
			addIconIndex = 0;
			addIconPath = "";
			menu_add_iconBox.Image = null;
		}

		private void pictureBox1_Click(object sender, EventArgs e) {
			//menu_add_icon_select_Click(sender, e);
		}

		[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "#62", SetLastError = true)]
		private static extern bool PickIconDlg(IntPtr hWnd, StringBuilder pszIconPath, uint cchIconPath, ref int piIconIndex);

		/// <summary>
		/// 显示选择图标对话框。
		/// </summary>
		/// <param name="ownerHandle">父窗口句柄，可为 IntPtr.Zero。</param>
		/// <param name="iconPath">输入默认图标路径，输出用户选择的图标路径。</param>
		/// <param name="iconIndex">输入默认索引，输出用户选择的图标索引。</param>
		/// <returns>用户点击“确定”返回 true，取消返回 false。</returns>
		public static bool ShowPickIconDlg(IntPtr ownerHandle, ref string iconPath, ref int iconIndex) {
			// 缓冲区至少需要 MAX_PATH (260) 个字符，否则返回路径可能被截断
			var sb = new StringBuilder(iconPath, 260);
			bool result = PickIconDlg(ownerHandle, sb, (uint)sb.Capacity, ref iconIndex);
			if (result) {
				iconPath = sb.ToString();
			}
			return result;
		}

		private void menu_dirBack_icon_iconBox_Click(object sender, EventArgs e) {
			//menu_dirBack_icon_selectButton_Click(sender, e);
		}

		private void menu_dirBack_regisrty_Click_1(object sender, EventArgs e) {
			startRegistryEditor(@"HKEY_CLASSES_ROOT\" + dirBackKeyPath);
		}

		private void menu_add_openRegTypeName_Click(object sender, EventArgs e) {
			startRegistryEditor(@"HKEY_CLASSES_ROOT\" + menu_add_typeName.Text.Trim());
		}

		private void startRegistryEditor(string path) {
			try {
				ProcessStartInfo startInfo = new ProcessStartInfo {
					FileName = @".\regjump\regjump.exe",
					Arguments = "\"" + path + "\"",
					UseShellExecute = true, // 必须为 true，才能使用 Shell 动词
					Verb = "runas"         // 指定 "runas" 动词以请求管理员权限
				};

				Process.Start(startInfo);
			} catch (Win32Exception ex) when (ex.NativeErrorCode == 1223) {
				// 错误代码 1223 表示用户取消了 UAC 授权提示
			} catch (Exception ex) {
				// 处理其他可能的错误
				Console.WriteLine($"启动 regedit 失败: {ex.Message}");
			}
		}

		private void menu_add_openRegExtension_Click_1(object sender, EventArgs e) {
			startRegistryEditor(@"HKEY_CLASSES_ROOT\" + menu_add_extension.Text.Trim());
		}

		private void button3_Click(object sender, EventArgs e) {
			startRegistryEditor(@"HKEY_CURRENT_USER\" + newFile_.PROGRAM_PATH);
		}

		private void main_LoseClose_Leave(object sender, EventArgs e) {

		}

		private void main_useNoTextStyle_CheckedChanged(object sender, EventArgs e) {

		}

		private void useNoButtonStyle_CheckedChanged(object sender, EventArgs e) {
			if (useNoButtonStyle.Checked == true) {
				main_useNoneTitleBar.Checked = true;
			}
		}

		private void button1_Click(object sender, EventArgs e) {
			using RegistryKey key = Registry.CurrentUser.CreateSubKey(newFile_.PROGRAM_PATH);
			if (key != null) {
				try {
					key.SetValue(newFile_.HISTORY_KEY, string.Join(newFile_.HISTORY_VALUE_SPLIT_CHAR.ToString(), ""));
				} catch (Exception error) {
					showError("Write Register Error", "Unknown" + error.ToString());
				}
			}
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

		private void aboutButton_Click(object sender, EventArgs e) {
			new AboutWindow().ShowDialog();
		}

		private void aboutButton_Click_1(object sender, EventArgs e) {
			aboutButton_Click(sender, e);
		}

		private void uninstallButton_Click(object sender, EventArgs e) {
			try {
				ProcessStartInfo startInfo = new ProcessStartInfo {
					FileName = @"cmd.exe",
					Arguments = "/c \".\\uninstall.bat\"",
					UseShellExecute = true, // 必须为 true，才能使用 Shell 动词
					Verb = "runas"         // 指定 "runas" 动词以请求管理员权限
				};

				Process.Start(startInfo);
				Close();
			} catch (Win32Exception ex) when (ex.NativeErrorCode == 1223) {
				// 错误代码 1223 表示用户取消了 UAC 授权提示
			} catch (Exception ex) {
				// 处理其他可能的错误
				showError("", ex.ToString());
			}
		}

		private void configWindow_Load(object sender, EventArgs e) {
			helpButton.Enabled = false;
		}

		private void main_useNoneTitleBar_CheckedChanged(object sender, EventArgs e) {

		}


		private void menu_dirBack_icon_iconBox_MouseUp(object sender, MouseEventArgs e) {
			if (e.Button == MouseButtons.Right) {
				iconEditSelectIndex = IconEditEnum.DirBack;
				EditStringMenuStrip.Show(menu_dirBack_icon_iconBox, new Point(0, 0));
			} else {
				menu_dirBack_icon_selectButton_Click(sender, e);
			}
		}

		private void menu_add_iconBox_MouseUp(object sender, MouseEventArgs e) {
			if (e.Button == MouseButtons.Left) {
				iconEditSelectIndex = IconEditEnum.Add;
				EditStringMenuStrip.Show(menu_add_iconBox, new Point(0, 0));
			} else {
				menu_add_icon_select_Click(sender, e);
			}
		}

		private void editStringToolStripMenuItem_Click(object sender, EventArgs e) {
			editStringMenuItemOpenWindow(iconEditSelectIndex);
		}

		private void editStringMenuItemOpenWindow(IconEditEnum cl) {
			var value = string.Empty;
			string[] valueArray;
			switch (cl) {
				case IconEditEnum.DirBack:
					value = dirBackIconPath + ", " + dirBackIconIndex;
					openWindow(out dirBackIconPath, out dirBackIconIndex);
					break;
				case IconEditEnum.Add:
					value = addIconPath + ", " + dirBackIconIndex;
					openWindow(out addIconPath, out addIconIndex);
					break;
				case IconEditEnum.Unknown:
				default:
					return;

			}

			void openWindow(out string path, out int index) {
				EditString.EditStringWindowDlg("IconPath (REG_SZ)", "编辑注册表原始字符串：", string.Empty, string.Empty, ref value, EditString.EditStringEnable.None);
				value = value.Trim();

				parseIconLocation(value, out path, out index);
				return;
			}
		}
	}
}
