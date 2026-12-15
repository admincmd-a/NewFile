using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Resources;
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
		private string BasePath = string.Empty;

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

			BasePath = basePath;
			ReadWindowConfig();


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


		#endregion

	}
}
