; ============================================================
;  NewFile++ 安装脚本（NSIS 3.x，Unicode）
;
;  编译：  H:\PF\X32\NSIS_3.12\makensis.exe NewFile++.nsi
;  覆盖参数（可选）：
;      makensis.exe /DSOURCE_DIR="publish" /DOUT_FILE="dist\xxx.exe" NewFile++.nsi
;
;  说明：
;    * 安装只做「复制文件 + 开始菜单快捷方式 + 卸载程序 + 添加/删除程序」。
;    * 卸载时会额外清理程序运行时创建的注册表项（见卸载段），安装时不写这些键。
; ============================================================

Unicode true

!include "MUI2.nsh"

; ---------------- 可配置项 ----------------
!ifndef APP_NAME
  !define APP_NAME      "NewFile++"
!endif
!ifndef APP_VERSION
  !define APP_VERSION   "1.0.5.21"        ; 注意：需为 4 段 x.x.x.x，用于安装包文件版本信息
!endif
!ifndef APP_EXE
  !define APP_EXE       "NewFile++.exe"
!endif
!ifndef APP_PUBLISHER
  !define APP_PUBLISHER "NewFile++"
!endif
!ifndef SOURCE_DIR
  !define SOURCE_DIR    "publish"         ; dotnet publish 输出目录（相对本脚本所在目录）
!endif
!ifndef OUT_FILE
  !define OUT_FILE      "NewFile++_setup.exe"
!endif
!ifndef APP_GUID
  !define APP_GUID      "{38A86434-51DA-465D-81DB-FC127F64BBAA}"   ; 控制面板入口 CLSID
!endif

; ---------------- 基本信息 ----------------
Name             "${APP_NAME}"
OutFile          "${OUT_FILE}"
InstallDir       "$PROGRAMFILES64\${APP_NAME}"   ; 32 位版请改成 $PROGRAMFILES
RequestExecutionLevel admin                       ; 写 Program Files 需要管理员
SetCompressor    /SOLID lzma
ShowInstDetails  show
ShowUninstDetails show

; ---------------- 安装包版本信息（右键安装包 -> 属性） ----------------
VIProductVersion "${APP_VERSION}"
VIAddVersionKey "ProductName"     "${APP_NAME}"
VIAddVersionKey "ProductVersion"  "${APP_VERSION}"
VIAddVersionKey "FileVersion"     "${APP_VERSION}"
VIAddVersionKey "FileDescription" "${APP_NAME} 安装程序"
VIAddVersionKey "CompanyName"     "${APP_PUBLISHER}"
VIAddVersionKey "LegalCopyright"  "${APP_PUBLISHER}"

; ---------------- 页面 ----------------
!insertmacro MUI_PAGE_WELCOME
!define MUI_LICENSEPAGE_CHECKBOX
!insertmacro MUI_PAGE_LICENSE "LICENSE.txt"
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "SimpChinese"
!insertmacro MUI_LANGUAGE "English"

; ============================================================
;  安装
; ============================================================
Section "主程序" SEC01
  SetRegView 64                        ; x64 应用：卸载信息写入 64 位注册表视图

  SetOutPath "$INSTDIR"
  File /r "${SOURCE_DIR}\*.*"          ; 递归包含发布目录下所有文件（含 regjump\、zh-CN\ 等子目录）

  ; 开始菜单快捷方式
  CreateDirectory "$SMPROGRAMS\${APP_NAME}"
  CreateShortcut "$SMPROGRAMS\${APP_NAME}\${APP_NAME}.lnk" "$INSTDIR\${APP_EXE}"

  ; 卸载程序
  WriteUninstaller "$INSTDIR\uninstall.exe"

  ; 添加/删除程序
  WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_NAME}" "DisplayName"     "${APP_NAME}"
  WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_NAME}" "DisplayVersion"  "${APP_VERSION}"
  WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_NAME}" "Publisher"       "${APP_PUBLISHER}"
  WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_NAME}" "UninstallString" '"$INSTDIR\uninstall.exe"'
  WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_NAME}" "InstallLocation" "$INSTDIR"
  WriteRegDWORD HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_NAME}" "NoModify" 1
  WriteRegDWORD HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_NAME}" "NoRepair" 1

  ; ============ 控制面板入口（Namespace + CLSID，安装时写入） ============
  ; 1) 在控制面板“所有控制面板项”里注册一个条目，指向下面的 CLSID
  WriteRegStr HKLM "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\ControlPanel\NameSpace\${APP_GUID}" "" "${APP_NAME}"
  ; 2) CLSID 定义（HKEY_CLASSES_ROOT\CLSID 即 HKLM\Software\Classes\CLSID 的机器视图）
  WriteRegStr   HKLM "Software\Classes\CLSID\${APP_GUID}" "" "${APP_NAME}"
  WriteRegDWORD HKLM "Software\Classes\CLSID\${APP_GUID}" "System.ControlPanel.Category" 1
  WriteRegStr   HKLM "Software\Classes\CLSID\${APP_GUID}\DefaultIcon" "" `"$INSTDIR\${APP_EXE}",0`
  WriteRegStr   HKLM "Software\Classes\CLSID\${APP_GUID}\Shell\Open\command" "" `"$INSTDIR\${APP_EXE}"`
SectionEnd

; ============================================================
;  卸载
; ============================================================
Section "Uninstall"
  SetRegView 64

  ; 快捷方式
  Delete "$SMPROGRAMS\${APP_NAME}\${APP_NAME}.lnk"
  RMDir  "$SMPROGRAMS\${APP_NAME}"

  ; 安装目录（uninstall.exe 一并删除；卸载器运行时会自动驻留到临时目录）
  RMDir /r "$INSTDIR"

  ; 添加/删除程序
  DeleteRegKey HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_NAME}"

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
