using Microsoft.Win32;
using NewFile__.Infrastructure.Registry;
using System;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NewFile__ {
	internal sealed partial class NewFile {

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

		#region 错误枚举



		#endregion

		#region Win32 常量

		/// <summary>WS_CHILD：子窗口样式。</summary>
		private const uint WS_CHILD = 0x40000000;
		/// <summary>WS_VISIBLE：窗口可见。</summary>
		private const uint WS_VISIBLE = 0x10000000;
		/// <summary>WS_TABSTOP：控件可参与 Tab 焦点切换。</summary>
		private const uint WS_TABSTOP = 0x00010000;
		/// <summary>WS_VSCROLL：带垂直滚动条。</summary>
		private const uint WS_VSCROLL = 0x00200000;
		/// <summary>WS_DISABLED：窗口初始为禁用状态。</summary>
		private const uint WS_DISABLED = 0x08000000;
		/// <summary>WS_POPUP：弹出式窗口样式。</summary>
		private const uint WS_POPUP = 0x80000000;
		/// <summary>WS_CAPTION：带标题栏和边框。</summary>
		private const uint WS_CAPTION = 0x00C00000;
		/// <summary>WS_SYSMENU：带系统菜单。</summary>
		private const uint WS_SYSMENU = 0x00080000;
		/// <summary>WS_CLIPCHILDREN：绘制父窗口时裁剪子窗口区域。</summary>
		private const uint WS_CLIPCHILDREN = 0x02000000;

		/// <summary>WS_EX_TOPMOST：窗口置顶。</summary>
		private const uint WS_EX_TOPMOST = 0x00000008;
		/// <summary>WS_EX_TOOLWINDOW：工具窗口扩展样式。</summary>
		private const uint WS_EX_TOOLWINDOW = 0x00000080;
		/// <summary>WS_EX_LAYERED：分层窗口扩展样式。</summary>
		private const uint WS_EX_LAYERED = 0x00080000;
		/// <summary>WS_EX_DLGMODALFRAME：对话框模态边框样式。</summary>
		private const uint WS_EX_DLGMODALFRAME = 0x00000001;

		/// <summary>CS_HREDRAW：窗口宽度变化时重绘。</summary>
		private const uint CS_HREDRAW = 0x0002;
		/// <summary>CS_VREDRAW：窗口高度变化时重绘。</summary>
		private const uint CS_VREDRAW = 0x0001;

		/// <summary>SS_LEFT：静态文本左对齐。</summary>
		private const uint SS_LEFT = 0x00000000;
		/// <summary>SS_NOPREFIX：不解释文本中的前缀字符。</summary>
		private const uint SS_NOPREFIX = 0x00000080;

		/// <summary>CBS_DROPDOWN：下拉组合框样式。</summary>
		private const uint CBS_DROPDOWN = 0x0002;
		/// <summary>CBS_AUTOHSCROLL：编辑框文本过长时自动水平滚动。</summary>
		private const uint CBS_AUTOHSCROLL = 0x0040;

		/// <summary>BS_PUSHBUTTON：普通按钮。</summary>
		private const uint BS_PUSHBUTTON = 0x00000000;
		/// <summary>BS_DEFPUSHBUTTON：默认按钮。</summary>
		private const uint BS_DEFPUSHBUTTON = 0x00000001;

		/// <summary>WM_SETFONT：设置控件字体。</summary>
		private const uint WM_SETFONT = 0x0030;
		/// <summary>WM_COMMAND：命令消息。</summary>
		private const uint WM_COMMAND = 0x0111;
		/// <summary>WM_CLOSE：请求关闭窗口。</summary>
		private const uint WM_CLOSE = 0x0010;
		/// <summary>WM_DESTROY：窗口正在销毁。</summary>
		private const uint WM_DESTROY = 0x0002;
		/// <summary>WM_ACTIVATE：窗口激活状态变化。</summary>
		private const uint WM_ACTIVATE = 0x0006;
		/// <summary>WM_CTLCOLORSTATIC：请求静态控件绘制颜色。</summary>
		private const uint WM_CTLCOLORSTATIC = 0x0138;

		/// <summary>WM_KEYFIRST：键盘消息范围起始值。</summary>
		private const uint WM_KEYFIRST = 0x0100;
		/// <summary>WM_KEYLAST：键盘消息范围结束值。</summary>
		private const uint WM_KEYLAST = 0x0109;
		/// <summary>
		/// 按下非系统键时，使用键盘焦点发布到窗口。 非系统键是在未按下 Alt 键时按下的键。
		/// </summary>
		private const uint WM_KEYDOWN = 0x0100;

		/// <summary>BN_CLICKED：按钮被点击通知码。</summary>
		private const int BN_CLICKED = 0;
		/// <summary>CBN_SELCHANGE：组合框选择项变化通知码。</summary>
		private const int CBN_SELCHANGE = 1;
		/// <summary>CBN_EDITCHANGE：组合框编辑文本变化通知码。</summary>
		private const int CBN_EDITCHANGE = 5;
		/// <summary>CBN_EDITUPDATE：组合框编辑文本更新前通知码。</summary>
		private const int CBN_EDITUPDATE = 6;
		/// <summary>CBN_SELENDOK：组合框选择结束并确认通知码。</summary>
		private const int CBN_SELENDOK = 9;

		/// <summary>WA_INACTIVE：窗口处于非激活状态。</summary>
		private const int WA_INACTIVE = 0;

		/// <summary>SW_SHOWNORMAL：以正常状态显示窗口。</summary>
		private const int SW_SHOWNORMAL = 1;
		/// <summary>TRANSPARENT：透明背景绘制模式。</summary>
		private const int TRANSPARENT = 1;

		/// <summary>COLOR_BTNFACE：按钮表面系统颜色索引。</summary>
		private const int COLOR_BTNFACE = 15;
		/// <summary>DEFAULT_GUI_FONT：默认 GUI 字体库存对象索引。</summary>
		private const int DEFAULT_GUI_FONT = 17;
		/// <summary>IDC_ARROW：标准箭头光标资源 ID。</summary>
		private const int IDC_ARROW = 32512;

		/// <summary>LWA_COLORKEY：使用颜色键实现透明。</summary>
		private const uint LWA_COLORKEY = 0x00000001;
		/// <summary>SPI_GETWORKAREA：获取桌面工作区。</summary>
		private const uint SPI_GETWORKAREA = 0x0030;
		/// <summary>SPI_GETNONCLIENTMETRICS：获取非客户区度量信息。</summary>
		private const uint SPI_GETNONCLIENTMETRICS = 0x0029;
		/// <summary>MONITOR_DEFAULTTONEAREST：获取最近的监视器。</summary>
		private const uint MONITOR_DEFAULTTONEAREST = 0x00000002;

		/// <summary>MB_OK：消息框仅显示“确定”按钮。</summary>
		private const uint MB_OK = 0x00000000;
		/// <summary>MB_ICONERROR：消息框显示错误图标。</summary>
		private const uint MB_ICONERROR = 0x00000010;

		/// <summary>ERROR_CLASS_ALREADY_EXISTS：窗口类已存在错误码。</summary>
		private const int ERROR_CLASS_ALREADY_EXISTS = 1410;
		/// <summary>
		/// Ctrl 键
		/// </summary>
		private const int VK_CONTROL = 0x11;

		/// <summary>
		/// 设置组合框编辑控件的选择范围；低字为起点，高字为终点，-1 表示全选。
		/// </summary>
		private const int CB_SETEDITSEL = 0x0142;

		#endregion

		#region Win32 结构 / 委托 / 导入

		/// <summary>表示一个二维点坐标。</summary>
		[StructLayout(LayoutKind.Sequential)]
		private struct POINT {
			/// <summary>点的 x 坐标。</summary>
			public int x;
			/// <summary>点的 y 坐标。</summary>
			public int y;
		}

		/// <summary>表示一个矩形区域。</summary>
		[StructLayout(LayoutKind.Sequential)]
		private struct RECT {
			/// <summary>矩形左边界。</summary>
			public int left;
			/// <summary>矩形上边界。</summary>
			public int top;
			/// <summary>矩形右边界。</summary>
			public int right;
			/// <summary>矩形下边界。</summary>
			public int bottom;

			/// <summary>使用指定边界初始化矩形。</summary>
			public RECT(int left, int top, int right, int bottom) {
				this.left = left;
				this.top = top;
				this.right = right;
				this.bottom = bottom;
			}
		}

		/// <summary>表示监视器信息。</summary>
		[StructLayout(LayoutKind.Sequential)]
		private struct MONITORINFO {
			/// <summary>结构大小。</summary>
			public uint cbSize;
			/// <summary>监视器完整区域。</summary>
			public RECT rcMonitor;
			/// <summary>监视器工作区域。</summary>
			public RECT rcWork;
			/// <summary>监视器标志。</summary>
			public uint dwFlags;
		}

		/// <summary>表示窗口消息。</summary>
		[StructLayout(LayoutKind.Sequential)]
		private struct MSG {
			/// <summary>接收消息的窗口句柄。</summary>
			public IntPtr hwnd;
			/// <summary>消息标识。</summary>
			public uint message;
			/// <summary>消息附加参数。</summary>
			public IntPtr wParam;
			/// <summary>消息附加参数。</summary>
			public IntPtr lParam;
			/// <summary>消息时间。</summary>
			public uint time;
			/// <summary>消息发生时的光标位置。</summary>
			public POINT pt;
		}

		/// <summary>表示扩展窗口类信息。</summary>
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct WNDCLASSEXW {
			/// <summary>结构大小。</summary>
			public uint cbSize;
			/// <summary>窗口类样式。</summary>
			public uint style;
			/// <summary>窗口过程函数指针。</summary>
			public IntPtr lpfnWndProc;
			/// <summary>类额外内存大小。</summary>
			public int cbClsExtra;
			/// <summary>窗口额外内存大小。</summary>
			public int cbWndExtra;
			/// <summary>实例句柄。</summary>
			public IntPtr hInstance;
			/// <summary>窗口类图标句柄。</summary>
			public IntPtr hIcon;
			/// <summary>窗口类光标句柄。</summary>
			public IntPtr hCursor;
			/// <summary>窗口类背景画刷句柄。</summary>
			public IntPtr hbrBackground;
			/// <summary>菜单资源名称。</summary>
			[MarshalAs(UnmanagedType.LPWStr)]
			public string? lpszMenuName;
			/// <summary>窗口类名称。</summary>
			[MarshalAs(UnmanagedType.LPWStr)]
			public string lpszClassName;
			/// <summary>小图标句柄。</summary>
			public IntPtr hIconSm;
		}

		/// <summary>表示逻辑字体信息。</summary>
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct LOGFONTW {
			/// <summary>字体高度。</summary>
			public int lfHeight;
			/// <summary>字体平均宽度。</summary>
			public int lfWidth;
			/// <summary>文本倾斜角度。</summary>
			public int lfEscapement;
			/// <summary>字符方向角度。</summary>
			public int lfOrientation;
			/// <summary>字体粗细。</summary>
			public int lfWeight;
			/// <summary>是否斜体。</summary>
			public byte lfItalic;
			/// <summary>是否下划线。</summary>
			public byte lfUnderline;
			/// <summary>是否删除线。</summary>
			public byte lfStrikeOut;
			/// <summary>字符集。</summary>
			public byte lfCharSet;
			/// <summary>输出精度。</summary>
			public byte lfOutPrecision;
			/// <summary>裁剪精度。</summary>
			public byte lfClipPrecision;
			/// <summary>输出质量。</summary>
			public byte lfQuality;
			/// <summary>字体间距和族信息。</summary>
			public byte lfPitchAndFamily;
			/// <summary>字体名称。</summary>
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string lfFaceName;
		}

		/// <summary>表示非客户区度量信息。</summary>
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct NONCLIENTMETRICSW {
			/// <summary>结构大小。</summary>
			public uint cbSize;
			/// <summary>边框宽度。</summary>
			public int iBorderWidth;
			/// <summary>滚动条宽度。</summary>
			public int iScrollWidth;
			/// <summary>滚动条高度。</summary>
			public int iScrollHeight;
			/// <summary>标题栏宽度。</summary>
			public int iCaptionWidth;
			/// <summary>标题栏高度。</summary>
			public int iCaptionHeight;
			/// <summary>标题栏字体。</summary>
			public LOGFONTW lfCaptionFont;
			/// <summary>小标题栏宽度。</summary>
			public int iSmCaptionWidth;
			/// <summary>小标题栏高度。</summary>
			public int iSmCaptionHeight;
			/// <summary>小标题栏字体。</summary>
			public LOGFONTW lfSmCaptionFont;
			/// <summary>菜单宽度。</summary>
			public int iMenuWidth;
			/// <summary>菜单高度。</summary>
			public int iMenuHeight;
			/// <summary>菜单字体。</summary>
			public LOGFONTW lfMenuFont;
			/// <summary>状态栏字体。</summary>
			public LOGFONTW lfStatusFont;
			/// <summary>消息框字体。</summary>
			public LOGFONTW lfMessageFont;
			/// <summary>填充边框宽度。</summary>
			public int iPaddedBorderWidth;
		}

		/// <summary>窗口过程委托。</summary>
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

		/// <summary>注册窗口类。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, ExactSpelling = true)]
		private static extern ushort RegisterClassExW(ref WNDCLASSEXW lpwcx);

		/// <summary>创建扩展样式窗口。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, ExactSpelling = true)]
		private static extern IntPtr CreateWindowExW(
			uint dwExStyle, string lpClassName, string? lpWindowName, uint dwStyle,
			int x, int y, int nWidth, int nHeight,
			IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

		/// <summary>调用默认窗口过程。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr DefWindowProcW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

		/// <summary>销毁指定窗口。</summary>
		[DllImport("user32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool DestroyWindow(IntPtr hWnd);

		/// <summary>设置窗口显示状态。</summary>
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		/// <summary>更新窗口客户区。</summary>
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool UpdateWindow(IntPtr hWnd);

		/// <summary>将窗口设为前台窗口。</summary>
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		/// <summary>设置键盘焦点到指定窗口。</summary>
		[DllImport("user32.dll")]
		private static extern IntPtr SetFocus(IntPtr hWnd);

		/// <summary>从消息队列获取消息。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern int GetMessageW(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

		/// <summary>翻译虚拟键消息为字符消息。</summary>
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool TranslateMessage(ref MSG lpMsg);

		/// <summary>将消息分发到目标窗口过程。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr DispatchMessageW(ref MSG lpMsg);

		/// <summary>判断消息是否用于对话框并处理。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool IsDialogMessageW(IntPtr hDlg, ref MSG lpMsg);

		/// <summary>向消息队列投递退出消息。</summary>
		[DllImport("user32.dll")]
		private static extern void PostQuitMessage(int nExitCode);

		/// <summary>向窗口发送消息。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr SendMessageW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

		/// <summary>启用或禁用窗口。</summary>
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool EnableWindow(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool bEnable);

		/// <summary>获取窗口文本长度。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern int GetWindowTextLengthW(IntPtr hWnd);

		/// <summary>获取窗口文本。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern int GetWindowTextW(IntPtr hWnd, [Out] char[] lpString, int nMaxCount);

		/// <summary>获取当前光标位置。</summary>
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool GetCursorPos(out POINT lpPoint);

		/// <summary>根据点获取监视器句柄。</summary>
		[DllImport("user32.dll")]
		private static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

		/// <summary>获取监视器信息。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool GetMonitorInfoW(IntPtr hMonitor, ref MONITORINFO lpmi);

		/// <summary>获取系统参数到矩形结构。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SystemParametersInfoW(uint uiAction, uint uiParam, ref RECT pvParam, uint fWinIni);

		/// <summary>获取系统参数到非客户区度量结构。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SystemParametersInfoW(uint uiAction, uint uiParam, ref NONCLIENTMETRICSW pvParam, uint fWinIni);

		/// <summary>显示消息框。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern int MessageBoxW(IntPtr hWnd, string lpText, string lpCaption, uint uType);

		/// <summary>设置分层窗口颜色键或透明度。</summary>
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);

		/// <summary>获取系统颜色值。</summary>
		[DllImport("user32.dll")]
		private static extern uint GetSysColor(int nIndex);

		/// <summary>获取系统颜色画刷。</summary>
		[DllImport("user32.dll")]
		private static extern IntPtr GetSysColorBrush(int nIndex);

		/// <summary>根据窗口样式调整窗口矩形。</summary>
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool AdjustWindowRectEx(ref RECT lpRect, uint dwStyle, [MarshalAs(UnmanagedType.Bool)] bool bMenu, uint dwExStyle);

		/// <summary>加载光标资源。</summary>
		[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr LoadCursorW(IntPtr hInstance, IntPtr lpCursorName);

		/// <summary>判断窗口是否为指定父窗口的子窗口。</summary>
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);

		/// <summary>获取模块句柄。</summary>
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr GetModuleHandleW(string? lpModuleName);

		/// <summary>根据逻辑字体创建字体对象。</summary>
		[DllImport("gdi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		private static extern IntPtr CreateFontIndirectW(ref LOGFONTW lplf);

		/// <summary>删除图形对象。</summary>
		[DllImport("gdi32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool DeleteObject(IntPtr hObject);

		/// <summary>获取库存图形对象。</summary>
		[DllImport("gdi32.dll")]
		private static extern IntPtr GetStockObject(int i);

		/// <summary>设置设备上下文背景混合模式。</summary>
		[DllImport("gdi32.dll")]
		private static extern int SetBkMode(IntPtr hdc, int mode);

		[DllImport("user32.dll")]
		public static extern int GetKeyboardState(byte[] lpKeyState);

		[DllImport("user32.dll")]
		public static extern int GetKeyState(int nVirtKey);

		#endregion

		#region 字段

		// _ 开头的为窗口属性

		/// <summary>
		/// 主窗口句柄
		/// </summary>
		private IntPtr _hwnd;
		private IntPtr _label;
		private IntPtr _combo;
		private IntPtr _okButton;
		private IntPtr _cancelButton;
		private IntPtr _font;
		private static NewFile? s_instance;
		public uint _dwStyle;
		public uint _exDwStyle;
		private bool _fontOwned;
		private bool _destroyed;
		private bool _loseClose;
		private bool _filterAdded;
		private bool _hasBeenActive;
		private bool _inModal;

		private static readonly char[] s_invalidFileNameChars = Path.GetInvalidFileNameChars();
		/// <summary>
		/// 事件处理
		/// </summary>
		private static readonly WndProc _windowProc = WindowProcess;



		#endregion

		#region WINDOWS FUNCTION
		/// <summary>
		/// 通过鼠标位置计算显示器绝对位置，并且顺便保证矩形不超出屏幕
		/// </summary>
		/// <param name="x">对应 X 轴位置</param>
		/// <param name="y">对应 Y 轴位置</param>
		/// <param name="width">矩形宽</param>
		/// <param name="height">矩形高</param>
		/// <param name="cursor">指针方向</param>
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
			;

			static void ClampToRect(ref int x, ref int y, int width, int height, RECT workArea) {
				if (x + width > workArea.right) x = workArea.right - width;
				if (y + height > workArea.bottom) y = workArea.bottom - height;
				if (x < workArea.left) x = workArea.left;
				if (y < workArea.top) y = workArea.top;
			}
		}

		/// <summary>
		/// 设置控件字体
		/// </summary>
		/// <param name="control">控件 ID</param>
		private void SetControlFont(IntPtr control) {
			if (control != IntPtr.Zero && _font != IntPtr.Zero) {
				SendMessageW(control, WM_SETFONT, _font, (IntPtr)1);
			}
		}

		/// <summary>
		/// 释放字体
		/// </summary>
		private void ReleaseFont() {
			if (_font != IntPtr.Zero && _fontOwned) {
				DeleteObject(_font);
			}
			_font = IntPtr.Zero;
			_fontOwned = false;
		}

		private static int LoWord(IntPtr value) {
			return (int)((long)value & 0xFFFF);
		}

		private static int HiWord(IntPtr value) {
			return (int)(((long)value >> 16) & 0xFFFF);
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

		#endregion

		#region 窗口初始化
		/// <summary>
		/// 纯 Win32 消息循环入口；不依赖 WinForms 的 Application.Run。
		/// 在 Program.cs 中可以写成：return newFile.Run(args);
		/// </summary>
		public static int Run(string[]? args = null) {
			string[] arguments = args ?? GetCommandLineArguments();
			NewFile window = new NewFile(arguments);

			if (window._hwnd == IntPtr.Zero) {
				//window.Dispose();
				return 1;
			}

			int getMessageResult;
			MSG msg;
			while ((getMessageResult = GetMessageW(out msg, IntPtr.Zero, 0, 0)) > 0) {
				// 焦点在组合框的编辑子控件上时，Ctrl+A 的 WM_KEYDOWN 只会发给该子控件，
				// 不会进入主窗口过程；这里先把它转交给 WindowProcess 统一处理全选。
				if (msg.message == WM_KEYDOWN &&
					((long)msg.wParam == 'A' || (long)msg.wParam == 'a') &&
					(GetKeyState(VK_CONTROL) & 0x8000) != 0 &&
					(msg.hwnd == window._hwnd || IsChild(window._hwnd, msg.hwnd))) {
					WindowProcess(window._hwnd, msg.message, msg.wParam, msg.lParam);
					continue;
				}

				if (!IsDialogMessageW(window._hwnd, ref msg)) {
					TranslateMessage(ref msg);
					DispatchMessageW(ref msg);
				}
			}

			//window.Dispose();
			return getMessageResult == 0 ? (int)msg.wParam : 1;
		}

		/// <summary>
		/// 此函数进行初始化窗口
		/// </summary>
		private void InitWindow() {
			// 创建一个窗口实例
			WNDCLASSEXW _windowClass = new WNDCLASSEXW {
				cbSize = (uint)Marshal.SizeOf(typeof(WNDCLASSEXW)),
				lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_windowProc), // 窗口事件过程
				hInstance = GetModuleHandleW(null), // 应用程序实例的句柄
				style = CS_HREDRAW | CS_VREDRAW,
				hCursor = LoadCursorW(IntPtr.Zero, (IntPtr)IDC_ARROW),
				hbrBackground = (IntPtr)(COLOR_BTNFACE + 1),
				lpszClassName = WindowClassName,
			};

			RegisterClassExW(ref _windowClass); // 注册窗口

			// 窗口样式等等
			_dwStyle = WS_POPUP | WS_CLIPCHILDREN;
			_exDwStyle = WS_EX_TOPMOST;

			// 初始化当前矩形
			int clientWidth = BaseClientWidth;
			int clientHeight = BaseClientHeight;

			//if (_useNoText) {
			//	clientWidth = ComboWidth;
			//	clientHeight = ComboClosedHeight;
			//} else if (_useNoButtons) {
			//	clientHeight = ButtonY;
			//}

			RECT rect = new RECT(0, 0, clientWidth, clientHeight);
			AdjustWindowRectEx(ref rect, _dwStyle, false, _exDwStyle);
			int windowWidth = rect.right - rect.left;
			int windowHeight = rect.bottom - rect.top;

			GetCursorPos(out POINT cursor);
			int windowX = cursor.x - (windowWidth / 3);
			int windowY = cursor.y - (windowHeight / 3);
			ClampToWorkArea(ref windowX, ref windowY, windowWidth, windowHeight, cursor);

			s_instance = this;

			// 创建主窗口
			_hwnd = CreateWindowExW(
				_exDwStyle,
				WindowClassName,
				WindowTitle,
				_dwStyle,
				windowX, windowY,
				windowWidth, windowHeight,
				IntPtr.Zero,
				IntPtr.Zero,
				GetModuleHandleW(null),
				IntPtr.Zero
			);

			if (_hwnd == IntPtr.Zero) {
				// 创建失败
				int error = Marshal.GetLastWin32Error();
				s_instance = null; // 置空内存
				ReleaseFont(); // 释放字体资源
				showError(IntPtr.Zero, "Unable to create the window.", new Win32Exception(error).Message);
				PostQuitMessage(0);
				return;
			}

			// 创建子控件
			InitializeComponent();

			ShowWindow(_hwnd, SW_SHOWNORMAL);
			UpdateWindow(_hwnd);
			SetForegroundWindow(_hwnd);
			SetFocus(_combo);
		}

		/// <summary>
		/// 加载子窗口
		/// </summary>
		private void InitializeComponent() {
			IntPtr hInstance = GetModuleHandleW(null);

			int comboX = ComboX;
			int comboY = ComboY;

			_label = CreateWindowExW(
					0, "STATIC", "LLLLLLLLLLLLLL",
					WS_CHILD | WS_VISIBLE | SS_LEFT | SS_NOPREFIX,
					LabelX, LabelY, LabelWidth, LabelHeight,
					_hwnd, (IntPtr)IdLabel, hInstance, IntPtr.Zero);
			CheckIntPtrIsZeroError(_label, "LABEL");
			SetControlFont(_label);

			_combo = CreateWindowExW(
				0, "COMBOBOX", null,
				WS_CHILD | WS_VISIBLE | WS_TABSTOP | WS_VSCROLL | CBS_DROPDOWN | CBS_AUTOHSCROLL,
				comboX, comboY, ComboWidth, ComboDropHeight,
				_hwnd, (IntPtr)IdCombo, hInstance, IntPtr.Zero);
			CheckIntPtrIsZeroError(_combo, "COMBOBOX");
			SetControlFont(_combo);

			_okButton = CreateWindowExW(
				0, "BUTTON", "&OK",
				WS_CHILD | WS_VISIBLE | WS_TABSTOP | WS_DISABLED | BS_DEFPUSHBUTTON,
				OkX, ButtonY, ButtonWidth, ButtonHeight,
				_hwnd, (IntPtr)IdOk, hInstance, IntPtr.Zero);
			CheckIntPtrIsZeroError(_combo, "OK_BUTTON");
			SetControlFont(_okButton);

			_cancelButton = CreateWindowExW(
				0, "BUTTON", "&Cancel",
				WS_CHILD | WS_VISIBLE | WS_TABSTOP | BS_PUSHBUTTON,
				CancelX, ButtonY, ButtonWidth, ButtonHeight,
				_hwnd, (IntPtr)IdCancel, hInstance, IntPtr.Zero);
			CheckIntPtrIsZeroError(_combo, "CANCEL_BUTTON");
			SetControlFont(_cancelButton);

			// 初始内容为空，OK 按钮应保持禁用。
			Combo_CharUpdata();
		}
		#endregion

		#region 窗口方法
		private void CheckIntPtrIsZeroError(IntPtr var, string message) {
			if (var == IntPtr.Zero) {
				int error = Marshal.GetLastWin32Error();
				s_instance = null; // 置空内存
				ReleaseFont(); // 释放字体资源
				showError(IntPtr.Zero, "Unable to create the sub-window.\n" + message, new Win32Exception(error).Message);
				PostQuitMessage(0);
				return;
			} else {
				return;
			}
		}

		/// <summary>
		/// 消息循环
		/// </summary>
		/// <param name="HWND">窗口句柄</param>
		/// <param name="msg">消息</param>
		/// <param name="wParam">消息</param>
		/// <param name="lParam">消息</param>
		/// <returns></returns>
		private static IntPtr WindowProcess(IntPtr HWND, uint msg, IntPtr wParam, IntPtr lParam) {
			NewFile? self = s_instance;
			if (self == null) {
				return DefWindowProcW(HWND, msg, wParam, lParam);
			}

			switch (msg) {
				case WM_COMMAND:
					return self.HandleCommand(wParam);

				case WM_ACTIVATE:
					switch (LoWord(wParam)) {
						case WA_INACTIVE:
							if (self._hasBeenActive && self._loseClose && !self._inModal) {
								self.Close();
							}
							break;

						default:
							self._hasBeenActive = true;
							break;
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

				case WM_KEYDOWN:
					// AIGC
					if (((long)wParam == 'A' || (long)wParam == 'a') &&
						(GetKeyState(VK_CONTROL) & 0x8000) != 0) { // Ctrl + A：0x8000 表示 Ctrl 处于按下状态
						if (self._combo != IntPtr.Zero) {
							SetFocus(self._combo);
							// CB_SETEDITSEL 的 lParam 低字为起点、高字为终点；(-1 << 16) 即 MAKELPARAM(0, -1)。
							SendMessageW(self._combo, CB_SETEDITSEL, IntPtr.Zero, (IntPtr)(-1 << 16));
						}
						return IntPtr.Zero;
					}
					// AIGC END
					return DefWindowProcW(HWND, msg, wParam, lParam);
				default:
					return DefWindowProcW(HWND, msg, wParam, lParam);
			}
		}

		/// <summary>
		/// 处理句柄
		/// </summary>
		/// <param name="wParam"></param>
		/// <returns></returns>
		private IntPtr HandleCommand(IntPtr wParam) {
			int id = LoWord(wParam);
			int notification = HiWord(wParam);

			switch (id) { // 寻找控件
				case IdOk:
					if (notification == BN_CLICKED) OkButton_Chick();
					return IntPtr.Zero;

				case IdCancel:
					if (notification == BN_CLICKED) CancelButton_Chick();
					return IntPtr.Zero;

				case IdCombo:
					switch (notification) {
						case CBN_EDITCHANGE:
						case CBN_EDITUPDATE:
						case CBN_SELCHANGE:
						case CBN_SELENDOK:
							Combo_CharUpdata();
							break;
					}
					return IntPtr.Zero;
			}

			return IntPtr.Zero;
		}

		/// <summary>
		/// 销毁，释放资源
		/// </summary>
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

		/// <summary>
		/// 取到当前输入框文本
		/// </summary>
		/// <returns>文本字符串</returns>
		private string GetComboText() {
			if (_combo == IntPtr.Zero) return string.Empty;

			int length = GetWindowTextLengthW(_combo);
			if (length <= 0) return string.Empty;

			char[] buffer = new char[length + 1];
			int copied = GetWindowTextW(_combo, buffer, buffer.Length);
			return copied > 0 ? new string(buffer, 0, copied) : string.Empty;
		}



		#endregion

		#region 显示错误
		private void ShowErrorDialog(string heading, string text) {
			_inModal = true;
			try {
				showError(_hwnd, heading, text);
				//MessageBoxW(_hwnd, heading + "\r\n\r\n" + text, WindowTitle, MB_OK | MB_ICONERROR);
			} finally {
				_inModal = false;
			}
		}
		public void showError(nint HWND, string head, string text) {
			_ = TaskDialog.ShowDialog(
				HWND,
				  //IntPtr.Zero,
				  new TaskDialogPage() {
					  Caption = "NewFile++",
					  Heading = head,
					  Text = text,
					  Icon = TaskDialogIcon.Error,
				  }
			);
			//this.Close();
		}
		#endregion
	}
}
