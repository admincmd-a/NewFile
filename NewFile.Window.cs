using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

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

		private const int ERROR_CLASS_ALREADY_EXISTS = 1410;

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

		//private static readonly WndProc s_wndProc = WindowProc;
		private static readonly char[] s_invalidFileNameChars = Path.GetInvalidFileNameChars();



		#endregion

		#region 窗口过程

		private static IntPtr WindowProcess(IntPtr HWND, uint msg, IntPtr wParam, IntPtr lParam) {
			

			return DefWindowProcW(HWND, msg, wParam, lParam);
		}

		#endregion


		#region 显示错误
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
