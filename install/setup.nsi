; NISEdit Next 脚本向导生成
; 请在编译前检查文件路径、产品信息和区段选项。
; --------------------------------
; 头文件

!include MUI2.nsh
!include Sections.nsh

; --------------------------------
; 产品信息

!define PRODUCT_NAME "NewFile++"
!define PRODUCT_VERSION "1.0.2.1"
!define PRODUCT_PUBLISHER "Admincmd"
!define PRODUCT_WEB_SITE "https://newfile.admincmd.xyz"
!define PRODUCT_EXE "NewFile++.exe"
!define PRODUCT_DIR_REGKEY "Software\Microsoft\Windows\CurrentVersion\App Paths\${PRODUCT_EXE}"
!define PRODUCT_UNINST_KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\${PRODUCT_NAME}"
!define SOURCE_DIR    "publish"         ; dotnet publish 输出目录（相对本脚本所在目录）
!define APP_GUID      "{38A86434-51DA-465D-81DB-FC127F64BBAA}"   ; 控制面板入口 CLSID

; --------------------------------
; 属性设置

; 启用 Unicode
Unicode true
; 设置压缩方式
SetCompressor lzma
; 设置运行权限
RequestExecutionLevel admin

; --------------------------------
; 基本设置

; 设置显示名称
Name "${PRODUCT_NAME} ${PRODUCT_VERSION}"
; 设置品牌文字
BrandingText "Admincmd"
; 设置输出文件
OutFile "${PRODUCT_NAME}_Setup_v${PRODUCT_VERSION}.exe"
; 设置安装目录
InstallDir "$PROGRAMFILES\${PRODUCT_NAME}"
; 读取安装目录
InstallDirRegKey HKLM "${PRODUCT_DIR_REGKEY}" ""


; 写入版本信息
VIProductVersion "1.0.2.1"
VIAddVersionKey /LANG=1029 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1043 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1033 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1036 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1031 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1038 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1040 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1041 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1042 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1045 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1046 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1049 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=2052 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1034 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1053 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1028 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1055 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1058 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1029 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1043 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1033 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1036 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1031 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1038 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1040 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1041 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1042 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1045 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1046 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1049 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=2052 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1034 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1053 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1028 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1055 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1058 "FileVersion" "1.0.2.1"
VIAddVersionKey /LANG=1029 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1043 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1033 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1036 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1031 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1038 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1040 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1041 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1042 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1045 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1046 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1049 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=2052 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1034 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1053 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1028 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1055 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1058 "FileDescription" "${PRODUCT_NAME} Installer"
VIAddVersionKey /LANG=1029 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1043 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1033 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1036 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1031 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1038 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1040 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1041 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1042 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1045 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1046 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1049 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=2052 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1034 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1053 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1028 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1055 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1058 "CompanyName" "Admincmd"
VIAddVersionKey /LANG=1029 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1043 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1033 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1036 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1031 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1038 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1040 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1041 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1042 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1045 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1046 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1049 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=2052 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1034 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1053 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1028 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1055 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1058 "LegalCopyright" "Copyright (C) Admincmd"
VIAddVersionKey /LANG=1029 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1043 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1033 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1036 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1031 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1038 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1040 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1041 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1042 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1045 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1046 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1049 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=2052 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1034 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1053 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1028 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1055 "Comments" "https://newfile.admincmd.xyz"
VIAddVersionKey /LANG=1058 "Comments" "https://newfile.admincmd.xyz"

; --------------------------------
; 界面设置

; 设置安装图标
!define MUI_ICON "${NSISDIR}\Contrib\Graphics\Icons\modern-install-blue.ico"
; 设置卸载图标
!define MUI_UNICON "${NSISDIR}\Contrib\Graphics\Icons\modern-uninstall-blue.ico"
; 启用安装中止警告
!define MUI_ABORTWARNING
; 启用卸载中止警告
!define MUI_UNABORTWARNING
; 完成页保持打开
!define MUI_FINISHPAGE_NOAUTOCLOSE
; 设置完成后运行
!define MUI_FINISHPAGE_RUN "$PROGRAMFILES64\${PRODUCT_NAME}\NewFile++.exe"
!define MUI_FINISHPAGE_RUN_NOTCHECKED

; --------------------------------
; Modern UI 状态

; 保存开始菜单文件夹
Var StartMenuFolder
!define MUI_STARTMENUPAGE_DEFAULTFOLDER "${PRODUCT_NAME}"
!define MUI_STARTMENUPAGE_REGISTRY_ROOT HKLM
!define MUI_STARTMENUPAGE_REGISTRY_KEY "Software\${PRODUCT_NAME}"
!define MUI_STARTMENUPAGE_REGISTRY_VALUENAME "StartMenuFolder"
; 保存安装程序语言
!define MUI_LANGDLL_REGISTRY_ROOT HKLM
!define MUI_LANGDLL_REGISTRY_KEY "Software\${PRODUCT_NAME}"
!define MUI_LANGDLL_REGISTRY_VALUENAME "InstallerLanguage"

; --------------------------------
; 安装页面

; 添加欢迎页
!insertmacro MUI_PAGE_WELCOME
; 添加许可证页
!insertmacro MUI_PAGE_LICENSE "I:\NewFile - 副本\LICENSE.txt"
; 添加组件页
!insertmacro MUI_PAGE_COMPONENTS
; 添加目录页
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_STARTMENU Application $StartMenuFolder
; 添加安装页
!insertmacro MUI_PAGE_INSTFILES
; 添加完成页
!insertmacro MUI_PAGE_FINISH

; --------------------------------
; 卸载页面

; 添加卸载欢迎页
!insertmacro MUI_UNPAGE_WELCOME
; 添加卸载确认页
!insertmacro MUI_UNPAGE_CONFIRM
; 添加卸载执行页
!insertmacro MUI_UNPAGE_INSTFILES
; 添加卸载完成页
!insertmacro MUI_UNPAGE_FINISH

; --------------------------------
; 安装程序语言

!insertmacro MUI_LANGUAGE "Afrikaans"
!insertmacro MUI_LANGUAGE "Albanian"
!insertmacro MUI_LANGUAGE "Arabic"
!insertmacro MUI_LANGUAGE "Armenian"
!insertmacro MUI_LANGUAGE "Asturian"
!insertmacro MUI_LANGUAGE "Basque"
!insertmacro MUI_LANGUAGE "Belarusian"
!insertmacro MUI_LANGUAGE "Bosnian"
!insertmacro MUI_LANGUAGE "Breton"
!insertmacro MUI_LANGUAGE "Bulgarian"
!insertmacro MUI_LANGUAGE "Catalan"
!insertmacro MUI_LANGUAGE "Corsican"
!insertmacro MUI_LANGUAGE "Croatian"
!insertmacro MUI_LANGUAGE "Czech"
!insertmacro MUI_LANGUAGE "Danish"
!insertmacro MUI_LANGUAGE "Dutch"
!insertmacro MUI_LANGUAGE "English"
!insertmacro MUI_LANGUAGE "Esperanto"
!insertmacro MUI_LANGUAGE "Estonian"
!insertmacro MUI_LANGUAGE "Farsi"
!insertmacro MUI_LANGUAGE "Finnish"
!insertmacro MUI_LANGUAGE "French"
!insertmacro MUI_LANGUAGE "Galician"
!insertmacro MUI_LANGUAGE "Georgian"
!insertmacro MUI_LANGUAGE "German"
!insertmacro MUI_LANGUAGE "Greek"
!insertmacro MUI_LANGUAGE "Hebrew"
!insertmacro MUI_LANGUAGE "Hindi"
!insertmacro MUI_LANGUAGE "Hungarian"
!insertmacro MUI_LANGUAGE "Icelandic"
!insertmacro MUI_LANGUAGE "Indonesian"
!insertmacro MUI_LANGUAGE "Irish"
!insertmacro MUI_LANGUAGE "Italian"
!insertmacro MUI_LANGUAGE "Japanese"
!insertmacro MUI_LANGUAGE "Korean"
!insertmacro MUI_LANGUAGE "Kurdish"
!insertmacro MUI_LANGUAGE "Latvian"
!insertmacro MUI_LANGUAGE "Lithuanian"
!insertmacro MUI_LANGUAGE "Luxembourgish"
!insertmacro MUI_LANGUAGE "Macedonian"
!insertmacro MUI_LANGUAGE "Malay"
!insertmacro MUI_LANGUAGE "Mongolian"
!insertmacro MUI_LANGUAGE "Norwegian"
!insertmacro MUI_LANGUAGE "NorwegianNynorsk"
!insertmacro MUI_LANGUAGE "Pashto"
!insertmacro MUI_LANGUAGE "Polish"
!insertmacro MUI_LANGUAGE "Portuguese"
!insertmacro MUI_LANGUAGE "PortugueseBR"
!insertmacro MUI_LANGUAGE "Romanian"
!insertmacro MUI_LANGUAGE "Russian"
!insertmacro MUI_LANGUAGE "ScotsGaelic"
!insertmacro MUI_LANGUAGE "Serbian"
!insertmacro MUI_LANGUAGE "SerbianLatin"
!insertmacro MUI_LANGUAGE "SimpChinese"
!insertmacro MUI_LANGUAGE "Slovak"
!insertmacro MUI_LANGUAGE "Slovenian"
!insertmacro MUI_LANGUAGE "Spanish"
!insertmacro MUI_LANGUAGE "SpanishInternational"
!insertmacro MUI_LANGUAGE "Swedish"
!insertmacro MUI_LANGUAGE "Tatar"
!insertmacro MUI_LANGUAGE "Thai"
!insertmacro MUI_LANGUAGE "TradChinese"
!insertmacro MUI_LANGUAGE "Turkish"
!insertmacro MUI_LANGUAGE "Ukrainian"
!insertmacro MUI_LANGUAGE "Uzbek"
!insertmacro MUI_LANGUAGE "Vietnamese"
!insertmacro MUI_LANGUAGE "Welsh"

; --------------------------------
; 单实例保护

!define PRODUCT_MUTEX_NAME "$(^Name)"
!ifndef NSIS_PTR_SIZE & SYSTYPE_PTR
  !define SYSTYPE_PTR i
!else
  !define /ifndef SYSTYPE_PTR p
!endif

!macro SingleInstanceMutex
  System::Call 'KERNEL32::CreateMutex(${SYSTYPE_PTR}0, i1, t"${PRODUCT_MUTEX_NAME}")?e'
  Pop $0
  IntCmpU $0 183 0 single_instance_launch single_instance_launch
    StrCpy $3 ""
  single_instance_findloop:
  FindWindow $3 "#32770" "" "" $3
  StrCmp 0 $3 single_instance_abort
    StrLen $0 "$(^UninstallCaption)"
  IntOp $0 $0 + 1
  System::Call 'USER32::GetWindowText(${SYSTYPE_PTR}r3, t.r0, ir0)'
  StrCmp $0 "$(^UninstallCaption)" single_instance_windowfound ""
    StrLen $0 "$(^SetupCaption)"
  IntOp $0 $0 + 1
  System::Call 'USER32::GetWindowText(${SYSTYPE_PTR}r3, t.r0, ir0)'
  StrCmp $0 "$(^SetupCaption)" single_instance_windowfound single_instance_findloop
  single_instance_windowfound:
  SendMessage $3 0x112 0xF120 0 /TIMEOUT=2000
  System::Call 'USER32::SetForegroundWindow(${SYSTYPE_PTR}r3)'
  single_instance_abort:
  Abort
  single_instance_launch:
!macroend

; --------------------------------
; 主安装区段

; 主应用程序文件
Section "MainSection" SEC_MAIN
  SectionIn RO
    
    
  SetRegView 64                        ; x64 应用：卸载信息写入 64 位注册表视图

  SetOutPath "$INSTDIR"
  File /r "${SOURCE_DIR}\*.*"          ; 递归包含发布目录下所有文件（含子目录）

    
    ; ============ 控制面板入口（Namespace + CLSID，安装时写入） ============
  ; 1) 在控制面板“所有控制面板项”里注册一个条目，指向下面的 CLSID
  WriteRegStr HKLM "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\ControlPanel\NameSpace\${APP_GUID}" "" "${APP_NAME}"
  ; 2) CLSID 定义（HKEY_CLASSES_ROOT\CLSID 即 HKLM\Software\Classes\CLSID 的机器视图）
  WriteRegStr   HKLM "Software\Classes\CLSID\${APP_GUID}" "" "${APP_NAME}"
  WriteRegDWORD HKLM "Software\Classes\CLSID\${APP_GUID}" "System.ControlPanel.Category" 1
  WriteRegStr   HKLM "Software\Classes\CLSID\${APP_GUID}\DefaultIcon" "" `"$INSTDIR\${APP_EXE}",0`
  WriteRegStr   HKLM "Software\Classes\CLSID\${APP_GUID}\Shell\Open\command" "" `"$INSTDIR\${APP_EXE}"`
SectionEnd

; 创建开始菜单快捷方式
Section "-开始菜单快捷方式" SEC_STARTMENU_SHORTCUT
  !insertmacro MUI_STARTMENU_WRITE_BEGIN Application
  CreateDirectory "$SMPROGRAMS\$StartMenuFolder"
  CreateShortcut "$SMPROGRAMS\$StartMenuFolder\${PRODUCT_NAME}.lnk" "$INSTDIR\${PRODUCT_EXE}"
  CreateShortcut "$SMPROGRAMS\$StartMenuFolder\Uninstall.lnk" "$INSTDIR\Uninstall.exe"
  !insertmacro MUI_STARTMENU_WRITE_END
SectionEnd

; 组件页中显示的区段说明。
!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
!insertmacro MUI_DESCRIPTION_TEXT ${SEC_MAIN} "主应用程序文件"
!insertmacro MUI_FUNCTION_DESCRIPTION_END

; 安装完成后写入卸载信息和应用路径。
Section "-Post"
  ; 生成卸载程序
  WriteUninstaller "$INSTDIR\Uninstall.exe"

  ; 记录安装目录和 App Paths
  WriteRegStr HKLM "Software\${PRODUCT_NAME}" "InstallDir" "$INSTDIR"
  WriteRegStr HKLM "${PRODUCT_DIR_REGKEY}" "" "$INSTDIR\${PRODUCT_EXE}"
  WriteRegStr HKLM "${PRODUCT_DIR_REGKEY}" "Path" "$INSTDIR"

  ; 写入“程序和功能”卸载信息
  WriteRegStr HKLM "${PRODUCT_UNINST_KEY}" "DisplayName" "${PRODUCT_NAME}"
  WriteRegStr HKLM "${PRODUCT_UNINST_KEY}" "DisplayVersion" "1.0.2.1"
  WriteRegStr HKLM "${PRODUCT_UNINST_KEY}" "DisplayIcon" "$INSTDIR\${PRODUCT_EXE}"
  WriteRegStr HKLM "${PRODUCT_UNINST_KEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKLM "${PRODUCT_UNINST_KEY}" "Publisher" "${PRODUCT_PUBLISHER}"
  WriteRegStr HKLM "${PRODUCT_UNINST_KEY}" "URLInfoAbout" "${PRODUCT_WEB_SITE}"
  WriteRegStr HKLM "${PRODUCT_UNINST_KEY}" "UninstallString" "$\"$INSTDIR\Uninstall.exe$\""
  WriteRegStr HKLM "${PRODUCT_UNINST_KEY}" "QuietUninstallString" "$\"$INSTDIR\Uninstall.exe$\" /S"

  ; 写入估算安装大小（KB）
  SectionGetSize ${SEC_MAIN} $0
  WriteRegDWORD HKLM "${PRODUCT_UNINST_KEY}" "EstimatedSize" $0
SectionEnd

; --------------------------------
; 安装初始化回调

Function .onInit
  ; 初始化插件目录
  InitPluginsDir
  ; 防止重复运行
  !insertmacro SingleInstanceMutex
  ; 显示语言选择
  !insertmacro MUI_LANGDLL_DISPLAY
FunctionEnd

; --------------------------------
; 卸载区段

Section "Uninstall"

  ; 删除开始菜单快捷方式
  !insertmacro MUI_STARTMENU_GETFOLDER Application $R0
  Delete "$SMPROGRAMS\$R0\${PRODUCT_NAME}.lnk"
  Delete "$SMPROGRAMS\$R0\Uninstall.lnk"
  RMDir "$SMPROGRAMS\$R0"

  ; 安装目录
  RMDir /r "$INSTDIR"

  ; 删除安装程序写入的注册表项
  DeleteRegKey HKLM "Software\${PRODUCT_NAME}"
  DeleteRegKey HKLM "${PRODUCT_DIR_REGKEY}"
  DeleteRegKey HKLM "${PRODUCT_UNINST_KEY}"
    
  ; ============ 清理注册键 ============
  ; HKEY_CLASSES_ROOT 是 HKCU\Software\Classes 与 HKLM\Software\Classes 的合并视图，
  DeleteRegKey HKLM "Software\Classes\.new_file_occupancy"
  DeleteRegKey HKCU "Software\Classes\.new_file_occupancy"
  DeleteRegKey HKLM "Software\Classes\directory\background\shell\NewFile++"
  DeleteRegKey HKCU "Software\Classes\directory\background\shell\NewFile++"
  DeleteRegKey HKLM "Software\Classes\xyz.admincmd.NewFile.occupancy"
  DeleteRegKey HKCU "Software\Classes\xyz.admincmd.NewFile.occupancy"
  DeleteRegKey HKCU "Software\xyz.admincmd.newfile"

  ; ============ 控制面板入口清理（卸载时删除） ============
  DeleteRegKey HKLM "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\ControlPanel\NameSpace\${APP_GUID}"
  DeleteRegKey HKLM "Software\Classes\CLSID\${APP_GUID}"

SectionEnd

; --------------------------------
; 卸载初始化回调

Function un.onInit
  ; 初始化插件目录
  InitPluginsDir
  ; 防止重复运行
  !insertmacro SingleInstanceMutex
FunctionEnd
