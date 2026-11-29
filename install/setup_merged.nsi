; ============================================================
;  NewFile++ 安装脚本
; ============================================================

; --------------------------------
; 头文件

!include "MUI2.nsh"
!include "Sections.nsh"

Unicode true
SetCompressor /SOLID lzma
RequestExecutionLevel admin

; --------------------------------
; 信息 / 路径定义

!ifndef APP_NAME
  !define APP_NAME      "NewFile++"
!endif
!ifndef APP_VERSION
  !define APP_VERSION   "0.0.1.21"        ; 需为 4 段 x.x.x.x，用于安装包文件版本信息
!endif
!ifndef APP_EXE
  !define APP_EXE       "NewFile++.exe"
!endif
!ifndef APP_PUBLISHER
  !define APP_PUBLISHER "Admincmd"        ; 发布者（与软件名区分，见 ARP 的 Publisher / CompanyName）
!endif
!ifndef SOURCE_DIR
  !define SOURCE_DIR    "..\publish"         ; dotnet publish 输出目录（相对本脚本所在目录）
!endif
!ifndef OUT_FILE
  !define OUT_FILE      "NewFile++_windows_${APP_VERSION}_setup.exe"
!endif
!ifndef APP_GUID
  !define APP_GUID      "{38A86434-51DA-465D-81DB-FC127F64BBAA}"   ; 控制面板入口 CLSID
!endif
!ifndef LICENSE_FILE
  !define LICENSE_FILE  "..\LICENSE.txt"     ; 许可证页读取的文本（相对本脚本所在目录）
!endif

; ---- PRODUCT_* 别名（兼容 setup.nsi 的写法，单一只需改上面的 APP_*） ----
!define PRODUCT_NAME        "${APP_NAME}"
!define PRODUCT_VERSION     "${APP_VERSION}"
!define PRODUCT_EXE         "${APP_EXE}"
!define PRODUCT_PUBLISHER   "${APP_PUBLISHER}"
!define PRODUCT_WEB_SITE    "https://newfile.admincmd.xyz"

!define PRODUCT_UNINST_KEY  "Software\Microsoft\Windows\CurrentVersion\Uninstall\${PRODUCT_NAME}"
!define PRODUCT_DIR_REGKEY  "Software\Microsoft\Windows\CurrentVersion\App Paths\${PRODUCT_EXE}"
!define PRODUCT_INSTALL_KEY "Software\${PRODUCT_NAME}"

; --------------------------------
; 基本设置

Name             "${APP_NAME} ${APP_VERSION}"
BrandingText     "Admincmd"
OutFile          "${OUT_FILE}"
InstallDir       "$PROGRAMFILES64\${APP_NAME}"   ; 32 位版请改成 $PROGRAMFILES

; --------------------------------
; 安装包版本信息（右键安装包 -> 属性）

VIProductVersion "${APP_VERSION}"
VIAddVersionKey "ProductName"     "${APP_NAME}"
VIAddVersionKey "ProductVersion"  "${APP_VERSION}"
VIAddVersionKey "FileVersion"     "${APP_VERSION}"
VIAddVersionKey "FileDescription" "${APP_NAME} 安装程序"
VIAddVersionKey "CompanyName"     "${APP_PUBLISHER}"
VIAddVersionKey "LegalCopyright"  "Copyright (C) ${APP_PUBLISHER}"

; --------------------------------
; 界面设置

!define MUI_ICON   "${NSISDIR}\Contrib\Graphics\Icons\modern-install-blue.ico"
!define MUI_UNICON "${NSISDIR}\Contrib\Graphics\Icons\modern-uninstall-blue.ico"
!define MUI_ABORTWARNING
!define MUI_UNABORTWARNING
!define MUI_FINISHPAGE_NOAUTOCLOSE
!define MUI_FINISHPAGE_RUN "$INSTDIR\${APP_EXE}"
!define MUI_FINISHPAGE_RUN_NOTCHECKED

; Modern UI 状态
Var StartMenuFolder
!define MUI_STARTMENUPAGE_DEFAULTFOLDER "${APP_NAME}"
!define MUI_STARTMENUPAGE_REGISTRY_ROOT HKLM
!define MUI_STARTMENUPAGE_REGISTRY_KEY "Software\${APP_NAME}"
!define MUI_STARTMENUPAGE_REGISTRY_VALUENAME "StartMenuFolder"
!define MUI_LANGDLL_REGISTRY_ROOT HKLM
!define MUI_LANGDLL_REGISTRY_KEY "Software\${APP_NAME}"
!define MUI_LANGDLL_REGISTRY_VALUENAME "InstallerLanguage"

; --------------------------------
; 安装页面

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_LICENSE "${LICENSE_FILE}"
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_STARTMENU Application $StartMenuFolder
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

; --------------------------------
; 卸载页面

!insertmacro MUI_UNPAGE_WELCOME
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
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

; ============================================================
;  安装
; ============================================================
Section "主程序" SEC01
  SectionIn RO
  SetRegView 64                        ; x64 应用：卸载信息写入 64 位注册表视图

  SetOutPath "$INSTDIR"
  File /r "${SOURCE_DIR}\*.*"          ; 递归包含发布目录下所有文件（含子目录）

  ; 卸载程序
  WriteUninstaller "$INSTDIR\uninstall.exe"

  ; 写入“程序和功能”卸载信息
  WriteRegStr   HKLM "${PRODUCT_UNINST_KEY}" "DisplayName"     "${PRODUCT_NAME}"
  WriteRegStr   HKLM "${PRODUCT_UNINST_KEY}" "DisplayVersion"  "${PRODUCT_VERSION}"
  WriteRegStr   HKLM "${PRODUCT_UNINST_KEY}" "DisplayIcon"     "$INSTDIR\${PRODUCT_EXE}"
  WriteRegStr   HKLM "${PRODUCT_UNINST_KEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr   HKLM "${PRODUCT_UNINST_KEY}" "Publisher"       "${PRODUCT_PUBLISHER}"
  WriteRegStr   HKLM "${PRODUCT_UNINST_KEY}" "URLInfoAbout"    "${PRODUCT_WEB_SITE}"
  WriteRegStr   HKLM "${PRODUCT_UNINST_KEY}" "UninstallString" "$\"$INSTDIR\uninstall.exe$\""
  WriteRegStr   HKLM "${PRODUCT_UNINST_KEY}" "QuietUninstallString" "$\"$INSTDIR\uninstall.exe$\" /S"
  WriteRegDWORD HKLM "${PRODUCT_UNINST_KEY}" "NoModify" 1
  WriteRegDWORD HKLM "${PRODUCT_UNINST_KEY}" "NoRepair" 1

  ; 估算安装大小（KB）
  SectionGetSize ${SEC01} $0
  WriteRegDWORD HKLM "${PRODUCT_UNINST_KEY}" "EstimatedSize" $0

  ; 记录安装目录 + App Paths（供“运行”对话框使用，并为升级沿用旧目录）
  WriteRegStr HKLM "${PRODUCT_INSTALL_KEY}" "InstallDir" "$INSTDIR"
  WriteRegStr HKLM "${PRODUCT_DIR_REGKEY}" "" "$INSTDIR\${PRODUCT_EXE}"
  WriteRegStr HKLM "${PRODUCT_DIR_REGKEY}" "Path" "$INSTDIR"

  ; ============ 控制面板入口（Namespace + CLSID，安装时写入） ============
  ; 1) 在控制面板“所有控制面板项”里注册一个条目，指向下面的 CLSID
  WriteRegStr HKLM "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\ControlPanel\NameSpace\${APP_GUID}" "" "${APP_NAME}"
  ; 2) CLSID 定义（HKEY_CLASSES_ROOT\CLSID 即 HKLM\Software\Classes\CLSID 的机器视图）
  WriteRegStr   HKLM "Software\Classes\CLSID\${APP_GUID}" "" "${APP_NAME}"
  WriteRegDWORD HKLM "Software\Classes\CLSID\${APP_GUID}" "System.ControlPanel.Category" 1
  WriteRegStr   HKLM "Software\Classes\CLSID\${APP_GUID}\DefaultIcon" "" `"$INSTDIR\${APP_EXE}",0`
  WriteRegStr   HKLM "Software\Classes\CLSID\${APP_GUID}\Shell\Open\command" "" `"$INSTDIR\${APP_EXE}"`
SectionEnd

; 开始菜单快捷方式
Section "-开始菜单快捷方式"
  !insertmacro MUI_STARTMENU_WRITE_BEGIN Application
  CreateDirectory "$SMPROGRAMS\$StartMenuFolder"
  CreateShortcut "$SMPROGRAMS\$StartMenuFolder\${APP_NAME}.lnk" "$INSTDIR\${APP_EXE}"
  !insertmacro MUI_STARTMENU_WRITE_END
SectionEnd

; 组件页中显示的区段说明
!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
!insertmacro MUI_DESCRIPTION_TEXT ${SEC01} "主程序文件及其快捷方式、卸载信息"
!insertmacro MUI_FUNCTION_DESCRIPTION_END

; --------------------------------
; 安装初始化回调

Function .onInit
  InitPluginsDir
  ; 统一使用 64 位注册表视图（App Paths / 卸载信息 / 界面偏好都写在该视图）
  SetRegView 64
  ; 未用 /D 指定目录时，沿用上次安装位置
  StrCmp $INSTDIR "$PROGRAMFILES64\${PRODUCT_NAME}" 0 oninit_dir_done
  ReadRegStr $0 HKLM "${PRODUCT_DIR_REGKEY}" "Path"
  StrCmp $0 "" oninit_dir_done
  StrCpy $INSTDIR $0
  oninit_dir_done:
  !insertmacro SingleInstanceMutex
  !insertmacro MUI_LANGDLL_DISPLAY
FunctionEnd

; ============================================================
;  卸载（注册表清理取自 setup_old.nsi）
; ============================================================
Section "Uninstall"
  SetRegView 64

  ; 快捷方式（文件夹名来自开始菜单页写入的注册表值，缺失时回退到默认名）
  !insertmacro MUI_STARTMENU_GETFOLDER Application $R0
  StrCmp $R0 "" 0 +2
  StrCpy $R0 "${APP_NAME}"
  Delete "$SMPROGRAMS\$R0\${APP_NAME}.lnk"
  RMDir  "$SMPROGRAMS\$R0"

  ; 安装目录（uninstall.exe 一并删除；卸载器运行时会自动驻留到临时目录）
  RMDir /r "$INSTDIR"

  ; 添加/删除程序 + App Paths + 安装目录记录
  DeleteRegKey HKLM "${PRODUCT_UNINST_KEY}"
  DeleteRegKey HKLM "${PRODUCT_DIR_REGKEY}"
  DeleteRegKey HKLM "${PRODUCT_INSTALL_KEY}"

  ; ============ 额外注册表清理（仅卸载执行，安装时不写这些键） ============
  ; HKEY_CLASSES_ROOT 是 HKCU\Software\Classes 与 HKLM\Software\Classes 的合并视图，
  ; 这里两处都删，保证“按用户/按机器”两种注册方式都能清干净。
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
  InitPluginsDir
  !insertmacro SingleInstanceMutex
FunctionEnd
