using Microsoft.Win32;
using NewFile__.Infrastructure.Registry;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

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

	/// <summary>
	/// NewFile++ 主窗口，完全使用 Win32 API（CreateWindowExW）创建。
	///
	/// 与旧实现的区别：
	///   * 不再使用 Form / Designer / WinForms 控件；
	///   * label1 仍从资源文件读取，保留本地化能力；
	///   * 其余文字（标题、OK、Cancel、错误信息）全部硬编码，不做本地化；
	///   * 继承 ApplicationContext 只是为了兼容现有的 Application.Run(new newFile()) 调用，
	///     也可以改用 newFile.Run(args) 走纯 Win32 消息循环。
	///
	/// 使用时请删除 Form1.cs / Form1.Designer.cs（保留 Form1.resx 供 label1 使用）。
	/// </summary>
	internal sealed class newFile_ : ApplicationContext, IMessageFilter {

		/// <summary>
		/// 读取注册表中的历史记录
		/// </summary>
		internal const string PROGRAM_PATH = @"Software\xyz.admincmd.newfile";
		internal const string HISTORY_KEY = "NewFileHistory";
		internal const string ENABLE_HISTORY_KEY = "history_useExtensionHistory";
		internal const char HISTORY_VALUE_SPLIT_CHAR = '\u007C'; // U+007C 竖线 "|"
		internal const string SHELL_NAME_KEY = @"\ShellNew";

		#region 布局 / 控件常量

		// 类名 AND 标题
		private const string WindowClassName = "NewFile__.newFile.NativeWindow";
		private const string WindowTitle = "NewFile++";

		// 旧 Designer 中的 ClientSize = 412 x 106
		private const int BaseClientWidth = 412;
		private const int BaseClientHeight = 106;

		// 标签的几何属性
		private const int LabelX = 10;
		private const int LabelY = 8;
		private const int LabelWidth = 356;
		private const int LabelHeight = 34;

		// 输入框的几何属性
		private const int ComboX = 12;
		private const int ComboY = 45;
		private const int ComboWidth = 386;
		private const int ComboClosedHeight = 25;
		private const int ComboDropHeight = 200;

		// 按钮的几何属性逻辑，共享 Y 坐标
		private const int ButtonY = 76;
		private const int ButtonWidth = 73;
		private const int ButtonHeight = 23;
		private const int OkX = 244;
		private const int CancelX = 325;

		private const int IdLabel = 1000;
		private const int IdCombo = 1001;
		private const int IdOk = 1;
		private const int IdCancel = 2;

		#endregion

		#region Win32 常量

		private const uint WS_CHILD = 0x40000000;
		private const uint WS_VISIBLE = 0x10000000;
		private const uint WS_TABSTOP = 0x00010000;
		private const uint WS_VSCROLL = 0x00200000;
		private const uint WS_DISABLED = 0x08000000;
		private const uint WS_POPUP = 0x80000000;
		private const uint WS_CAPTION = 0x00C00000;
		private const uint WS_SYSMENU = 0x00080000;
		private const uint WS_CLIPCHILDREN = 0x02000000;

		private const uint WS_EX_TOPMOST = 0x00000008;
		private const uint WS_EX_TOOLWINDOW = 0x00000080;
		private const uint WS_EX_LAYERED = 0x00080000;
		private const uint WS_EX_DLGMODALFRAME = 0x00000001;

		private const uint CS_HREDRAW = 0x0002;
		private const uint CS_VREDRAW = 0x0001;

		private const uint SS_LEFT = 0x00000000;
		private const uint SS_NOPREFIX = 0x00000080;

		private const uint CBS_DROPDOWN = 0x0002;
		private const uint CBS_AUTOHSCROLL = 0x0040;

		private const uint BS_PUSHBUTTON = 0x00000000;
		private const uint BS_DEFPUSHBUTTON = 0x00000001;

		private const uint WM_SETFONT = 0x0030;
		private const uint WM_COMMAND = 0x0111;
		private const uint WM_CLOSE = 0x0010;
		private const uint WM_DESTROY = 0x0002;
		private const uint WM_ACTIVATE = 0x0006;
		private const uint WM_CTLCOLORSTATIC = 0x0138;

		private const uint WM_KEYFIRST = 0x0100;
		private const uint WM_KEYLAST = 0x0109;

		private const int BN_CLICKED = 0;
		private const int CBN_SELCHANGE = 1;
		private const int CBN_EDITCHANGE = 5;
		private const int CBN_EDITUPDATE = 6;
		private const int CBN_SELENDOK = 9;

		private const int WA_INACTIVE = 0;

		private const int SW_SHOWNORMAL = 1;
		private const int TRANSPARENT = 1;

		private const int COLOR_BTNFACE = 15;
		private const int DEFAULT_GUI_FONT = 17;
		private const int IDC_ARROW = 32512;

		private const uint LWA_COLORKEY = 0x00000001;
		private const uint SPI_GETWORKAREA = 0x0030;
		private const uint SPI_GETNONCLIENTMETRICS = 0x0029;
		private const uint MONITOR_DEFAULTTONEAREST = 0x00000002;

		private const uint MB_OK = 0x00000000;
		private const uint MB_ICONERROR = 0x00000010;

		private const int ERROR_CLASS_ALRegistryY_EXISTS = 1410;

		#endregion

		#region Win32 结构 / 委托 / 导入

		[StructLayout(LayoutKind.Sequential)]
		private struct POINT {
			public int x;
			public int y;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct RECT {
			public int left;
			public int top;
			public int right;
			public int bottom;

			public RECT(int left, int top, int right, int bottom) {
				this.left = left;
				this.top = top;
				this.right = right;
				this.bottom = bottom;
			}
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct MONITORINFO {
			public uint cbSize;
			public RECT rcMonitor;
			public RECT rcWork;
			public uint dwFlags;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct MSG {
			public IntPtr hwnd;
			public uint message;
			public IntPtr wParam;
			public IntPtr lParam;
			public uint time;
			public POINT pt;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct WNDCLASSEXW {
			public uint cbSize;
			public uint style;
			public IntPtr lpfnWndProc;
			public int cbClsExtra;
			public int cbWndExtra;
			public IntPtr hInstance;
			public IntPtr hIcon;
			public IntPtr hCursor;
			public IntPtr hbrBackground;
			[MarshalAs(UnmanagedType.LPWStr)]
			public string? lpszMenuName;
			[MarshalAs(UnmanagedType.LPWStr)]
			public string lpszClassName;
			public IntPtr hIconSm;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct LOGFONTW {
			public int lfHeight;
			public int lfWidth;
			public int lfEscapement;
			public int lfOrientation;
			public int lfWeight;
			public byte lfItalic;
			public byte lfUnderline;
			public byte lfStrikeOut;
			public byte lfCharSet;
			public byte lfOutPrecision;
			public byte lfClipPrecision;
			public byte lfQuality;
			public byte lfPitchAndFamily;
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string lfFaceName;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct NONCLIENTMETRICSW {
			public uint cbSize;
			public int iBorderWidth;
			public int iScrollWidth;
			public int iScrollHeight;
			public int iCaptionWidth;
			public int iCaptionHeight;
			public LOGFONTW lfCaptionFont;
			public int iSmCaptionWidth;
			public int iSmCaptionHeight;
			public LOGFONTW lfSmCaptionFont;
			public int iMenuWidth;
			public int iMenuHeight;
			public LOGFONTW lfMenuFont;
			public LOGFONTW lfStatusFont;
			public LOGFONTW lfMessageFont;
			public int iPaddedBorderWidth;
		}

		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, ExactSpelling = true)]
		private static extern ushort RegisterClassExW(ref WNDCLASSEXW lpwcx);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, ExactSpelling = true)]
		private static extern IntPtr CreateWindowExW(
			uint dwExStyle, string lpClassName, string? lpWindowName, uint dwStyle,
			int x, int y, int nWidth, int nHeight,
			IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr DefWindowProcW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

		[DllImport("user32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool DestroyWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool UpdateWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr SetFocus(IntPtr hWnd);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern int GetMessageW(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool TranslateMessage(ref MSG lpMsg);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr DispatchMessageW(ref MSG lpMsg);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool IsDialogMessageW(IntPtr hDlg, ref MSG lpMsg);

		[DllImport("user32.dll")]
		private static extern void PostQuitMessage(int nExitCode);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr SendMessageW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool EnableWindow(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool bEnable);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern int GetWindowTextLengthW(IntPtr hWnd);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern int GetWindowTextW(IntPtr hWnd, [Out] char[] lpString, int nMaxCount);

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool GetCursorPos(out POINT lpPoint);

		[DllImport("user32.dll")]
		private static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool GetMonitorInfoW(IntPtr hMonitor, ref MONITORINFO lpmi);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SystemParametersInfoW(uint uiAction, uint uiParam, ref RECT pvParam, uint fWinIni);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SystemParametersInfoW(uint uiAction, uint uiParam, ref NONCLIENTMETRICSW pvParam, uint fWinIni);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern int MessageBoxW(IntPtr hWnd, string lpText, string lpCaption, uint uType);

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);

		[DllImport("user32.dll")]
		private static extern uint GetSysColor(int nIndex);

		[DllImport("user32.dll")]
		private static extern IntPtr GetSysColorBrush(int nIndex);

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool AdjustWindowRectEx(ref RECT lpRect, uint dwStyle, [MarshalAs(UnmanagedType.Bool)] bool bMenu, uint dwExStyle);

		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr LoadCursorW(IntPtr hInstance, IntPtr lpCursorName);

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr GetModuleHandleW(string? lpModuleName);

		[DllImport("gdi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr CreateFontIndirectW(ref LOGFONTW lplf);

		[DllImport("gdi32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool DeleteObject(IntPtr hObject);

		[DllImport("gdi32.dll")]
		private static extern IntPtr GetStockObject(int i);

		[DllImport("gdi32.dll")]
		private static extern int SetBkMode(IntPtr hdc, int mode);

		#endregion

		#region 字段

		private static readonly WndProc s_wndProc = WindowProc;
		private static readonly char[] s_invalidFileNameChars = Path.GetInvalidFileNameChars();
		private static newFile_? s_instance;
		private static bool s_classRegistered;

		private const string DefaultLabelText =
			"NewFile++ will create the appropriate file or folder for you\r\n" +
			"based on the file name or relative path you entered.";

		private string _basePath = string.Empty;
		private bool _useNoTitleBar;
		private bool _useNoButtons;
		private bool _useNoText;
		private bool _loseClose;
		private bool _inModal;

		private uint _style;
		private uint _exStyle;

		private IntPtr _hwnd;
		private IntPtr _label;
		private IntPtr _combo;
		private IntPtr _okButton;
		private IntPtr _cancelButton;
		private IntPtr _font;
		private bool _fontOwned;
		private bool _destroyed;
		private bool _filterAdded;
		private bool _hasBeenActive;

		#endregion

		#region 构造 / 入口

		/// <summary>
		/// 兼容旧的 Application.Run(new newFile()) 调用。
		/// </summary>
		public newFile_() : this(GetCommandLineArguments(), true) {
		}

		/// <summary>
		/// 创建原生窗口。参数与 Explorer 传入的命令行一致（不含 exe 路径）。
		/// </summary>
		public newFile_(string[] args) : this(args, true) {
		}

		private newFile_(string[] args, bool addMessageFilter) {
			if (!TryResolveBasePath(args, out string basePath, out string pathError)) {
				MessageBoxW(IntPtr.Zero, "Path Error\r\n\r\n" + pathError, WindowTitle, MB_OK | MB_ICONERROR);
				PostQuitMessage(0);
				return;
			}

			_basePath = basePath;
			RegistryConfig();

			_style = WS_POPUP | WS_CLIPCHILDREN;
			_exStyle = WS_EX_TOPMOST | WS_EX_TOOLWINDOW;
			if (!_useNoTitleBar) {
				_style |= WS_CAPTION | WS_SYSMENU;
				// 对应旧 FormBorderStyle.FixedDialog
				_exStyle |= WS_EX_DLGMODALFRAME;
			}
			if (_useNoText) {
				_exStyle |= WS_EX_LAYERED;
			}

			if (!EnsureWindowClass()) {
				PostQuitMessage(0);
				return;
			}

			_font = CreateUiFont(out _fontOwned);

			GetCursorPos(out POINT cursor);
			GetWindowSize(out int windowWidth, out int windowHeight);

			int x = cursor.x - (windowWidth / 3);
			int y = cursor.y - (windowHeight / 3);
			ClampToWorkArea(ref x, ref y, windowWidth, windowHeight, cursor);

			s_instance = this;

			_hwnd = CreateWindowExW(
				_exStyle, WindowClassName, WindowTitle, _style,
				x, y, windowWidth, windowHeight,
				IntPtr.Zero, IntPtr.Zero, GetModuleHandleW(null), IntPtr.Zero);

			if (_hwnd == IntPtr.Zero) {
				int error = Marshal.GetLastWin32Error();
				s_instance = null;
				ReleaseFont();
				MessageBoxW(IntPtr.Zero,
					"Unable to create the window.\r\n\r\n" + new Win32Exception(error).Message,
					WindowTitle, MB_OK | MB_ICONERROR);
				PostQuitMessage(0);
				return;
			}

			CreateNativeChildren();

			if (_useNoText) {
				// 旧实现中的 TransparencyKey = BackColor
				SetLayeredWindowAttributes(_hwnd, GetSysColor(COLOR_BTNFACE), 0, LWA_COLORKEY);
			}

			// 让 Tab / Enter / Esc 在 Application.Run 下也按对话框行为工作。
			// 纯 Win32 的 Run() 已经在消息循环中调用 IsDialogMessage，无需再挂过滤器。
			//if (addMessageFilter) {
			//	Application.AddMessageFilter(this); // 由于不适用 Run ，故取消
			//	_filterAdded = true;
			//}

			ShowWindow(_hwnd, SW_SHOWNORMAL);
			UpdateWindow(_hwnd);
			SetForegroundWindow(_hwnd);
			SetFocus(_combo);
		}

		/// <summary>
		/// 纯 Win32 消息循环入口；不依赖 WinForms 的 Application.Run。
		/// 在 Program.cs 中可以写成：return newFile.Run(args);
		/// </summary>
		public static int Run(string[]? args = null) {
			string[] arguments = args ?? GetCommandLineArguments();
			newFile_ window = new newFile_(arguments, false);

			if (window._hwnd == IntPtr.Zero) {
				window.Dispose();
				return 1;
			}

			int getMessageResult;
			MSG msg;
			while ((getMessageResult = GetMessageW(out msg, IntPtr.Zero, 0, 0)) > 0) {
				if (!IsDialogMessageW(window._hwnd, ref msg)) {
					TranslateMessage(ref msg);
					DispatchMessageW(ref msg);
				}
			}

			window.Dispose();
			return getMessageResult == 0 ? (int)msg.wParam : 1;
		}

		private static string[] GetCommandLineArguments() {
			string[] all = Environment.GetCommandLineArgs();
			if (all.Length <= 1) return Array.Empty<string>();

			string[] result = new string[all.Length - 1];
			Array.Copy(all, 1, result, 0, result.Length);
			return result;
		}

		private static bool TryResolveBasePath(string[] args, out string basePath, out string error) {
			basePath = string.Empty;
			error = string.Empty;

			if (args.Length == 0) {
				error = "No target path was passed on the command line.";
				return false;
			}

			string filePathInArg = args[0];
			if (Directory.Exists(filePathInArg)) {
				// 从目录背景菜单传入
				basePath = filePathInArg;
				return true;
			}

			if (Path.Exists(Path.GetDirectoryName(filePathInArg))) { // CHECK 菜单执行位置是否存在
				// 从新建菜单传入，去掉文件名
				basePath = Path.GetDirectoryName(filePathInArg) ?? string.Empty;
				return true;
			}

			error = "Unkown Path: " + filePathInArg;
			return false;
		}

		#endregion

		#region 初始化

		private void RegistryConfig() {
			using RegistryKey? key = Registry.CurrentUser.OpenSubKey(PROGRAM_PATH);
			if (key == null) return;

			_useNoTitleBar = GetCheckBoxValue(key, "main_useNoneTitleBar");
			_useNoButtons = GetCheckBoxValue(key, "useNoButtonStyle");
			_useNoText = GetCheckBoxValue(key, "main_useNoTextStyle");
			_loseClose = GetCheckBoxValue(key, "main_LoseClose");
		}

		private static bool GetCheckBoxValue(RegistryKey key, string name) {
			object? value = key.GetValue(name);
			return value is int intValue && intValue != 0;
		}

		private void GetWindowSize(out int windowWidth, out int windowHeight) {
			int clientWidth = BaseClientWidth;
			int clientHeight = BaseClientHeight;

			if (_useNoText) {
				clientWidth = ComboWidth;
				clientHeight = ComboClosedHeight;
			} else if (_useNoButtons) {
				clientHeight = ButtonY;
			}

			RECT rect = new RECT(0, 0, clientWidth, clientHeight);
			AdjustWindowRectEx(ref rect, _style, false, _exStyle);
			windowWidth = rect.right - rect.left;
			windowHeight = rect.bottom - rect.top;
		}

		private static void ClampToWorkArea(ref int x, ref int y, int width, int height, POINT cursor) {
			// SPI_GETWORKAREA 只返回主显示器工作区；多显示器且坐标可能为负时，
			// 必须使用光标所在显示器的工作区，否则会被错误地夹回主屏 (0, 0)。
			MONITORINFO monitorInfo = new MONITORINFO {
				cbSize = (uint)Marshal.SizeOf(typeof(MONITORINFO))
			};
			IntPtr monitor = MonitorFromPoint(cursor, MONITOR_DEFAULTTONEAREST);
			if (monitor != IntPtr.Zero && GetMonitorInfoW(monitor, ref monitorInfo)) {
				ClampToRect(ref x, ref y, width, height, monitorInfo.rcWork);
				return;
			}

			// 极端情况下退回主显示器工作区。
			RECT workArea = default;
			if (SystemParametersInfoW(SPI_GETWORKAREA, 0, ref workArea, 0)) {
				ClampToRect(ref x, ref y, width, height, workArea);
			}
		}

		private static void ClampToRect(ref int x, ref int y, int width, int height, RECT workArea) {
			if (x + width > workArea.right) x = workArea.right - width;
			if (y + height > workArea.bottom) y = workArea.bottom - height;
			if (x < workArea.left) x = workArea.left;
			if (y < workArea.top) y = workArea.top;
		}

		private static bool EnsureWindowClass() {
			if (s_classRegistered) return true;

			WNDCLASSEXW windowClass = new WNDCLASSEXW {
				cbSize = (uint)Marshal.SizeOf(typeof(WNDCLASSEXW)),
				style = CS_HREDRAW | CS_VREDRAW,
				lpfnWndProc = Marshal.GetFunctionPointerForDelegate(s_wndProc),
				hInstance = GetModuleHandleW(null),
				hCursor = LoadCursorW(IntPtr.Zero, (IntPtr)IDC_ARROW),
				hbrBackground = (IntPtr)(COLOR_BTNFACE + 1),
				lpszClassName = WindowClassName,
			};

			ushort atom = RegisterClassExW(ref windowClass);
			if (atom == 0) {
				int error = Marshal.GetLastWin32Error();
				if (error != ERROR_CLASS_ALRegistryY_EXISTS) {
					MessageBoxW(IntPtr.Zero,
						"Unable to register the window class.\r\n\r\n" + new Win32Exception(error).Message,
						WindowTitle, MB_OK | MB_ICONERROR);
					return false;
				}
			}

			s_classRegistered = true;
			return true;
		}

		private static IntPtr CreateUiFont(out bool owned) {
			NONCLIENTMETRICSW metrics = new NONCLIENTMETRICSW {
				lfCaptionFont = NewLogFont(),
				lfSmCaptionFont = NewLogFont(),
				lfMenuFont = NewLogFont(),
				lfStatusFont = NewLogFont(),
				lfMessageFont = NewLogFont(),
			};
			metrics.cbSize = (uint)Marshal.SizeOf(typeof(NONCLIENTMETRICSW));

			if (SystemParametersInfoW(SPI_GETNONCLIENTMETRICS, metrics.cbSize, ref metrics, 0)) {
				IntPtr font = CreateFontIndirectW(ref metrics.lfMessageFont);
				if (font != IntPtr.Zero) {
					owned = true;
					return font;
				}
			}

			owned = false;
			return GetStockObject(DEFAULT_GUI_FONT);
		}

		private static LOGFONTW NewLogFont() {
			return new LOGFONTW { lfFaceName = string.Empty };
		}

		private void CreateNativeChildren() {
			IntPtr hInstance = GetModuleHandleW(null);

			if (!_useNoText) {
				_label = CreateWindowExW(
					0, "STATIC", LoadLabelText(),
					WS_CHILD | WS_VISIBLE | SS_LEFT | SS_NOPREFIX,
					LabelX, LabelY, LabelWidth, LabelHeight,
					_hwnd, (IntPtr)IdLabel, hInstance, IntPtr.Zero);
				SetControlFont(_label);
			}

			int comboX = _useNoText ? 0 : ComboX;
			int comboY = _useNoText ? 0 : ComboY;

			_combo = CreateWindowExW(
				0, "COMBOBOX", null,
				WS_CHILD | WS_VISIBLE | WS_TABSTOP | WS_VSCROLL | CBS_DROPDOWN | CBS_AUTOHSCROLL,
				comboX, comboY, ComboWidth, ComboDropHeight,
				_hwnd, (IntPtr)IdCombo, hInstance, IntPtr.Zero);
			SetControlFont(_combo);

			_okButton = CreateWindowExW(
				0, "BUTTON", "&OK",
				WS_CHILD | WS_VISIBLE | WS_TABSTOP | WS_DISABLED | BS_DEFPUSHBUTTON,
				OkX, ButtonY, ButtonWidth, ButtonHeight,
				_hwnd, (IntPtr)IdOk, hInstance, IntPtr.Zero);
			SetControlFont(_okButton);

			_cancelButton = CreateWindowExW(
				0, "BUTTON", "&Cancel",
				WS_CHILD | WS_VISIBLE | WS_TABSTOP | BS_PUSHBUTTON,
				CancelX, ButtonY, ButtonWidth, ButtonHeight,
				_hwnd, (IntPtr)IdCancel, hInstance, IntPtr.Zero);
			SetControlFont(_cancelButton);

			// 初始内容为空，OK 按钮应保持禁用。
			UpdateOkState();
		}

		private void SetControlFont(IntPtr control) {
			if (control != IntPtr.Zero && _font != IntPtr.Zero) {
				SendMessageW(control, WM_SETFONT, _font, (IntPtr)1);
			}
		}

		/// <summary>
		/// label1 保持本地化；找不到资源时使用英文默认值。
		/// </summary>
		private static string LoadLabelText() {
			// 中性资源 newFile.resx 里的 labelText 故意留空，此时退回英文默认值。
			string text = newFileStrings.labelText;
			return string.IsNullOrWhiteSpace(text) ? DefaultLabelText : NormalizeLineEndings(text);
		}

		/// <summary>
		/// 原生 STATIC 控件使用 CRLF 换行。
		/// </summary>
		private static string NormalizeLineEndings(string text) {
			return text.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
		}

		#endregion

		#region 窗口过程

		private static IntPtr WindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam) {
			newFile_? self = s_instance;
			if (self == null) {
				return DefWindowProcW(hWnd, msg, wParam, lParam);
			}

			// 接收窗口消息
			switch (msg) {
				case WM_COMMAND:
					return self.HandleCommand(wParam);

				case WM_ACTIVATE:
					if (LoWord(wParam) == WA_INACTIVE) {
						if (self._hasBeenActive && self._loseClose && !self._inModal) {
							self.Close();
						}
					} else {
						self._hasBeenActive = true;
					}
					return IntPtr.Zero;

				case WM_CLOSE:
					self.Close();
					return IntPtr.Zero;

				case WM_DESTROY:
					self.OnDestroyed();
					return IntPtr.Zero;

				case WM_CTLCOLORSTATIC:
					SetBkMode(wParam, TRANSPARENT);
					return GetSysColorBrush(COLOR_BTNFACE);
			}

			return DefWindowProcW(hWnd, msg, wParam, lParam);
		}

		/// <summary>
		/// 处理句柄
		/// </summary>
		/// <param name="wParam"></param>
		/// <returns></returns>
		private IntPtr HandleCommand(IntPtr wParam) {
			int id = LoWord(wParam);
			int notification = HiWord(wParam);

			switch (id) {
				case IdOk:
					if (notification == BN_CLICKED) OnOk();
					return IntPtr.Zero;

				case IdCancel:
					if (notification == BN_CLICKED) Close();
					return IntPtr.Zero;

				case IdCombo:
					switch (notification) {
						case CBN_EDITCHANGE:
						case CBN_EDITUPDATE:
						case CBN_SELCHANGE:
						case CBN_SELENDOK:
							UpdateOkState();
							break;
					}
					return IntPtr.Zero;
			}

			return IntPtr.Zero;
		}

		private static int LoWord(IntPtr value) {
			return (int)((long)value & 0xFFFF);
		}

		private static int HiWord(IntPtr value) {
			return (int)(((long)value >> 16) & 0xFFFF);
		}

		private void OnDestroyed() {
			_destroyed = true;
			_hwnd = IntPtr.Zero;
			_label = IntPtr.Zero;
			_combo = IntPtr.Zero;
			_okButton = IntPtr.Zero;
			_cancelButton = IntPtr.Zero;

			ReleaseFont();

			if (ReferenceEquals(s_instance, this)) {
				s_instance = null;
			}

			PostQuitMessage(0);
		}

		private void ReleaseFont() {
			if (_font != IntPtr.Zero && _fontOwned) {
				DeleteObject(_font);
			}
			_font = IntPtr.Zero;
			_fontOwned = false;
		}

		/// <summary>
		/// 关闭窗口
		/// </summary>
		private void Close() {
			if (_destroyed) return;
			IntPtr hwnd = _hwnd;
			if (hwnd != IntPtr.Zero) {
				DestroyWindow(hwnd);
			}
		}

		protected override void Dispose(bool disposing) {
			if (disposing) {
				if (_filterAdded) {
					try {
						System.Windows.Forms.Application.RemoveMessageFilter(this);
					} catch {
						// 消息循环已经结束时忽略
					}
					_filterAdded = false;
				}

				Close();
			}

			base.Dispose(disposing);
		}

		/// <summary>
		/// 在 Application.Run 下补充 IsDialogMessage 的对话框键盘行为。
		/// </summary>
		public bool PreFilterMessage(ref Message m) {
			if (_destroyed || _inModal || _hwnd == IntPtr.Zero) return false;

			uint message = (uint)m.Msg;
			if (message < WM_KEYFIRST || message > WM_KEYLAST) return false;
			if (m.HWnd != _hwnd && !IsChild(_hwnd, m.HWnd)) return false;

			MSG msg = default;
			msg.hwnd = m.HWnd;
			msg.message = message;
			msg.wParam = m.WParam;
			msg.lParam = m.LParam;

			return IsDialogMessageW(_hwnd, ref msg);
		}

		#endregion

		#region 窗口逻辑

		private string GetComboText() {
			if (_combo == IntPtr.Zero) return string.Empty;

			int length = GetWindowTextLengthW(_combo);
			if (length <= 0) return string.Empty;

			char[] buffer = new char[length + 1];
			int copied = GetWindowTextW(_combo, buffer, buffer.Length);
			return copied > 0 ? new string(buffer, 0, copied) : string.Empty;
		}

		private void UpdateOkState() {
			if (_okButton == IntPtr.Zero) return;
			EnableWindow(_okButton, !string.IsNullOrWhiteSpace(GetComboText()));
		}

		private void OnOk() {
			try {
				string targetName = GetComboText();
				if (string.IsNullOrWhiteSpace(targetName)) return;

				// 输入中的 / 视为目录分隔符，统一改为 \ 以便创建多级目录；删掉前导斜杠
				// 方便某些用户记不住斜杠方向，比如我这个傻子
				targetName = targetName.Replace('/', '\\');

				if (!CheckInvalidChars(targetName)) {
					ShowErrorDialog(
						newFileStrings.error_PathInvalidChars,
						(Path.Combine(_basePath, targetName)));
					return;
				}

				string inputPath = (Path.IsPathFullyQualified(targetName) || IsDevicePath(targetName)) ? targetName : (Path.GetFullPath(Path.Combine(_basePath, targetName)));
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
				string typeName = (extensionKey != null) ? (string) extensionKey.GetValue(string.Empty, string.Empty) : string.Empty;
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

		private void ShowErrorDialog(string heading, string text) {
			_inModal = true;
			try {
				showError(heading, text);
				//MessageBoxW(_hwnd, heading + "\r\n\r\n" + text, WindowTitle, MB_OK | MB_ICONERROR);
			} finally {
				_inModal = false;
			}
		}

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

		#region 显示错误
		private void showError(string head, string text) {
			_ = TaskDialog.ShowDialog(
				 IntPtr.Zero,
				  new TaskDialogPage() {
					  Caption = "NewFile++",
					  Heading = head,
					  Text = text,
					  Icon = TaskDialogIcon.Error,
				  }
			);
			this.Close();
		}
		#endregion
	}
}
