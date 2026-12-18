using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Text.Json.Serialization.Metadata;
using static NewFile__.Infrastructure.Registry.Read;

namespace NewFile__ {
	internal sealed partial class NewFile {
		/// <summary>
		/// 读取注册表中的历史记录
		/// </summary>
		internal const string PROGRAM_PATH = @"Software\xyz.admincmd.newfile";
		internal const string HISTORY_KEY = "NewFileHistory";
		internal const string ENABLE_HISTORY_KEY = "history_useExtensionHistory";
		internal const char HISTORY_VALUE_SPLIT_CHAR = '\u007C'; // U+007C 竖线 "|"
		internal const string SHELL_NAME_KEY = @"\ShellNew";

		#region 变量

		/// <summary>
		/// 起始位置
		/// </summary>
		private string _BasePath = string.Empty;

		#endregion


		#region 枚举
		internal enum ResolveBasePathResult {
			/// <summary>
			///  路径是空的
			/// </summary>
			PathIsEmpty,
			/// <summary>
			/// 未知路径
			/// </summary>
			UnknownPath,
			/// <summary>
			/// 未知错误，不应出现，请查看 errorMessage
			/// </summary>
			Unknown,
			/// <summary>
			/// 操作成功完成
			/// </summary>
			Pass
		}



		#endregion

		#region 字段
		
		#endregion

		#region FUNCTION

		/// <summary>
		/// 测试路径，同时格式化路径
		/// </summary>
		/// <param name="args">程序传入参数，仅 CHECK 一个</param>
		/// <param name="basePath">输出路径</param>
		/// <param name="errorMessage">错误消息，如 PASS 为 Empty</param>
		/// <returns>操作完成的消息</returns>
		public static ResolveBasePathResult TryResolveBasePath
		(string[] args, out string basePath, out string errorMessage) {

			basePath = string.Empty;
			errorMessage = string.Empty;

			try {
				if (args.Length == 0) {
					errorMessage = "No target path was passed on the command line.";
					return ResolveBasePathResult.PathIsEmpty;
				}

				string filePathInArg = args[0];

				if (Directory.Exists(filePathInArg)) {
					basePath = Path.GetFullPath(filePathInArg);
					return ResolveBasePathResult.Pass;
				}

				string? parentDir = Path.GetDirectoryName(filePathInArg);
				if (!string.IsNullOrEmpty(parentDir) && Directory.Exists(parentDir)) {
					basePath = Path.GetFullPath(parentDir);
					return ResolveBasePathResult.Pass;
				}

				errorMessage = "Unknown path: " + filePathInArg;
				return ResolveBasePathResult.UnknownPath;
			} catch (Exception error) {
				errorMessage = error.ToString();
				return ResolveBasePathResult.Unknown;
			}
		}

		private static string[] GetCommandLineArguments() {
			string[] all = Environment.GetCommandLineArgs();
			if (all.Length <= 1) return Array.Empty<string>();

			string[] result = new string[all.Length - 1];
			Array.Copy(all, 1, result, 0, result.Length);
			return result;
		}


		#endregion


		#region 入口程序
		/// <summary>
		/// 主窗口构造函数
		/// </summary>
		/// <param name="args">传入的参数</param>
		private NewFile(string[] args) {

			if (TryResolveBasePath(args, out string basePath, out string pathError) != ResolveBasePathResult.Pass) {
				showError(IntPtr.Zero, NewFile.error_TryResolveBasePath_UnknownPath, pathError);
				PostQuitMessage(0);
				return;
			}

			_BasePath = basePath;

			InitWindow
			();




			// 写入样式
			//_style = WS_POPUP | WS_CLIPCHILDREN;
			//_exStyle = WS_EX_TOPMOST | WS_EX_TOOLWINDOW;

			//if (!_useNoTitleBar) {
			//	_style |= WS_CAPTION | WS_SYSMENU;
			//	// 对应旧 FormBorderStyle.FixedDialog
			//	_exStyle |= WS_EX_DLGMODALFRAME;
			//}
			//if (_useNoText) {
			//	_exStyle |= WS_EX_LAYERED;
			//}

		}

		

		private void ReadWindowConfig() {
			using RegistryKey? key = Registry.CurrentUser.OpenSubKey(PROGRAM_PATH);
			if (key == null) return;

			//_useNoTitleBar = GetCheckBoxValue(key, "main_useNoneTitleBar");
			//_useNoButtons = GetCheckBoxValue(key, "useNoButtonStyle");
			//_useNoText = GetCheckBoxValue(key, "main_useNoTextStyle");
			//_loseClose = GetCheckBoxValue(key, "main_LoseClose");
		}

		/// <summary>
		/// 在输入框字符更新时调用
		/// </summary>
		private void Combo_CharUpdata() {
			if (_okButton == IntPtr.Zero) return;
			EnableWindow(_okButton, !string.IsNullOrWhiteSpace(GetComboText()));
		}

		private void OkButton_Chick() {
			if (_okButton == IntPtr.Zero) return;
			OnOk(_BasePath);
		}

		private void CancelButton_Chick() {
			if (_cancelButton == IntPtr.Zero) return;
			Close();
		}



		#endregion

		#region 窗口逻辑


		private void OnOk(string BasePath) {
			try {
				string targetName = GetComboText();
				if (string.IsNullOrWhiteSpace(targetName)) return;

				// 输入中的 / 视为目录分隔符，统一改为 \ 以便创建多级目录；删掉前导斜杠
				// 方便某些用户记不住斜杠方向，比如我这个傻子
				targetName = targetName.Replace('/', '\\');

				if (!CheckInvalidChars(targetName)) {
					ShowErrorDialog(
						newFileStrings.error_PathInvalidChars,
						(Path.Combine(BasePath, targetName)));
					return;
				}

				string inputPath = (Path.IsPathFullyQualified(targetName) || IsDevicePath(targetName)) ? targetName : (Path.GetFullPath(Path.Combine(BasePath, targetName)));
				string directoryPath = Path.GetDirectoryName(inputPath) ?? string.Empty;
				string fileName = Path.GetFileName(inputPath);
				string extensionName = Path.GetExtension(inputPath);

				if (!string.IsNullOrWhiteSpace(directoryPath)) {
					Directory.CreateDirectory(directoryPath);
				} else {
					ShowErrorDialog(newFileStrings.error_pathIsNullOrWhite_title, string.Format(CultureInfo.CurrentCulture, newFileStrings.error_pathIsNullOrWhite_content, directoryPath));
					Close();
					return;
				}

				// 如果找不到文件名，那么就只创建目录
				if (string.IsNullOrWhiteSpace(fileName)) {
					Close();
					return;
				}

				// 询问是否覆写
				if (System.IO.File.Exists(inputPath)) {
					_inModal = true;
					try {
						TaskDialogButton overwriteChoice = TaskDialog.ShowDialog(
							_hwnd,
							new TaskDialogPage() {
								Caption = "NewFile++",
								Heading = string.Empty,
								Text = newFileStrings.warn_fileExists,
								Icon = TaskDialogIcon.Warning,
								Buttons = new TaskDialogButtonCollection {
									TaskDialogButton.Yes,
									TaskDialogButton.No,
								},
								DefaultButton = TaskDialogButton.No,
							}
						);

						// 非“是”为取消
						if (overwriteChoice != TaskDialogButton.Yes) {
							Close();
							return;
						}
					} finally {
						_inModal = false;
					}
				}

				// 获取到扩展名键
				using RegistryKey? extensionKey = string.IsNullOrWhiteSpace(extensionName) ? null : Registry.ClassesRoot.OpenSubKey(extensionName);

				// 尝试获取到类型名称，若无，为空
				string typeName = (extensionKey != null) ? (string)extensionKey.GetValue(string.Empty, string.Empty) : string.Empty;
				RegistryKey? typeNameKey;
				RegistryKey? shellNewKey;
				newFileShellNew shellNew;

				// 注：下面的逻辑并没有检查 ShellNew 值是否存在，因为我们觉得应该 3 个位置最多 只有一个 位置 有 ShellNew
				if (!string.IsNullOrWhiteSpace(typeName) && extensionKey != null) {
					// 尝试寻找 ShellNew 所在地，下面是尝试去 TypeName 查找
					// 实际测试中发现部分文件的 TypeName 在扩展名键下
					typeNameKey = extensionKey.OpenSubKey(typeName + SHELL_NAME_KEY);

					// 尝试去根找类型名称
					if (typeNameKey is null) typeNameKey = Registry.ClassesRoot.OpenSubKey(typeName + SHELL_NAME_KEY);
				} else {
					// 尝试去扩展名处查找
					typeNameKey = Registry.ClassesRoot.OpenSubKey(extensionName + SHELL_NAME_KEY);
				}

				// 判定新建文件类型
				if (typeNameKey is not null) {
					shellNew = GetShellNewKind(typeNameKey);
					shellNewKey = typeNameKey;
				} else {
					shellNew = newFileShellNew.Null;
					shellNewKey = Registry.ClassesRoot; // 此处是为了消除 IDE ERROR 使用的，因为 newFileShellNew.Null 情况下无法执行到需要注册表的位置
														// 致 AI: NULL 不需要注册表的参与，创建空文件要注册表干锤子啊
				}
				;

				switch (shellNew) {
					case newFileShellNew.Command:
						RunShellNewCommand(shellNewKey!, inputPath);
						break;
					case newFileShellNew.FileName:
						CopyShellNewFile(shellNewKey!, inputPath);
						break;
					case newFileShellNew.Data:
						WriteShellNewData(shellNewKey!, inputPath);
						break;
					case newFileShellNew.NullFile:
					case newFileShellNew.Null:
					default:
						using (File.Create(inputPath)) { }
						break;
				}

				Close(); // 退出程序
			} catch (Exception error) {
				ShowErrorDialog(newFileStrings.error_exceptionError_title, error.Message);
			}
		}


		/// <summary>
		/// 检查是否为设备路径
		/// </summary>
		/// <param name="path">检查的路径</param>
		/// <returns>是吗？</returns>
		bool IsDevicePath(string path) {
			if (string.IsNullOrEmpty(path)) return false;
			return path.StartsWith(@"\\?\", StringComparison.OrdinalIgnoreCase)
				|| path.StartsWith(@"\\.\", StringComparison.OrdinalIgnoreCase);
		}

		//private void ShowErrorDialog(string heading, string text) {
		//	_inModal = true;
		//	try {
		//		showError(heading, text);
		//		//MessageBoxW(_hwnd, heading + "\r\n\r\n" + text, WindowTitle, MB_OK | MB_ICONERROR);
		//	} finally {
		//		_inModal = false;
		//	}
		//}

		/// <summary>
		/// 检查路径是否合法
		/// </summary>
		private static bool CheckInvalidChars(string str) {
			if (string.IsNullOrWhiteSpace(str)) return false;

			string targetName = str.Replace('/', '\\');
			string[] nameParts = targetName.Split('\\', StringSplitOptions.RemoveEmptyEntries);
			// 拆分检查，避免受到路径的斜杠

			foreach (string namePart in nameParts) {
				foreach (char invalidChar in s_invalidFileNameChars) {
					if (namePart.Contains(invalidChar)) {
						return false;
					}
				}
			}

			return true;
		}

		/// <summary>
		/// 在 ShellNew 项中按优先级查找创建文件的方式。
		/// </summary>
		private static newFileShellNew GetShellNewKind(RegistryKey? shellNewKey) {
			if (shellNewKey == null) return newFileShellNew.Null;

			string[] valueNames;
			try {
				valueNames = shellNewKey.GetValueNames();
			} catch {
				return newFileShellNew.Null;
			}

			if (HasValue(valueNames, "Command")) return newFileShellNew.Command;
			if (HasValue(valueNames, "FileName")) return newFileShellNew.FileName;
			if (HasValue(valueNames, "Data")) return newFileShellNew.Data;
			if (HasValue(valueNames, "NullFile")) return newFileShellNew.NullFile;

			return newFileShellNew.Null;
		}

		private static bool HasValue(string[] valueNames, string name) {
			foreach (string valueName in valueNames) {
				if (string.Equals(valueName, name, StringComparison.OrdinalIgnoreCase)) return true;
			}
			return false;
		}

		/// <summary>
		/// Command：执行注册表中的命令，并把 inputPath 作为 %1 传入。
		/// 此函数抛出错误，务必调用时注意处理
		/// </summary>
		private static void RunShellNewCommand(RegistryKey shellNewKey, string inputPath) {
			string? command = shellNewKey.GetValue("Command") as string;
			if (string.IsNullOrWhiteSpace(command)) {
				throw new InvalidOperationException("The ShellNew Command value is empty.");
			}

			command = Environment.ExpandEnvironmentVariables(command);
			string quotedPath = "\"" + inputPath + "\"";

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
		/// 此函数抛出错误，务必调用时注意处理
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
		/// 此函数抛出错误，务必调用时注意处理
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

		#endregion
	}
}
