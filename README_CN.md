<h1 align="left">
    <img src="./readme/h1.svg" alt="NewFile++" />
</h1>

NewFile++ 是一款新建文件小工具。她支持输入任何合法的文件名或者相对路径来创建文件或文件夹。
她最初旨在解决 Windows 新建文件菜单项太多以及无法创建少见文件的问题。其使用 .NET 10 构建。

选择语言（Select Language）
[English](README.md) | **简体中文**

> [!IMPORTANT]
> 此项目仍在开发中，部分功能尚未完成，可能存在不良 BUG，程序可能存在缺陷。

## 概述
![NewFile++ 主界面](./readme/DEMO.GIF)

### 速览
- 主窗口支持输入任意合法文件名或相对路径创建文件
- 若文件类型在注册表注册了“新建”菜单，支持按注册表配置生成或复制模板
- 主窗口拥有与资源管理器原生新建文件几乎一致的速度
- 可自定义的资源管理器菜单配置，支持自定义文本、图标、位置等
- 支持可选的窗口样式

### 特性

NewFile++ 提供了一个界面，可以让你通过输入任意合法文件名或者相对路径来为你创建文件（类似于 Visual Studio 等 IDE 的新建文件逻辑实现）。如果该文件在注册表中注册了新建文件菜单，那么 NewFile++ 将会根据注册表的配置来生成或复制新文件（其效果相当于你在“新建”菜单新建文件）

为了有接近资源管理器原生的新建文件的速度，主界面放弃了 .NET 的 WinForms 抽象层，转而使用 Win32 直接创建窗口。现在，主窗口从点击菜单项到可以输入文件名的时间，与资源管理器新建文件到可以输入文件名的时间基本持平。

此外，为了方便调用 NewFile++ 打开主界面，NewFile++ 还提供了可选且灵活的文件资源管理器菜单配置，默认包括文件资源管理器 Win32 菜单的目录背景菜单，以及文件资源管理器的新建菜单。

例如，你可以自行修改 NewFile++ 预设菜单的文本、图标和位置，亦或是否启用。
![NewFile++ 配置界面，和文件资源管理器中添加的 NewFile++ 菜单项目](./readme/000001.PNG)

此外，NewFile++ 提供了几个选项，可以修改主窗口，实现诸如仅有一个文本框等样式，后续将加入更多选项。
![NewFile++ 主界面预设：只有文本框](./readme/000002.PNG)

*此设置为：使用无文本样式；使用无标题栏样式。*

### 系统要求
- .NET 10
- ≥ Windows 10 1809 

## 贡献
本项目由个人维护，时间精力和能力有限，代码可能不尽人意。欢迎提 Issue 或 PR。

## 安装
### 已编译程序
你可以在右侧的 [Releases](https://github.com/admincmd-a/NewFile/releases) 下载最新的发布版。
或者，你也可以 clone 本仓库来自行构建。


### Runtime
NewFile++ 使用 .NET 10 构建，如果你的计算机上尚未安装 .NET 10 Desktop Runtime 等运行环境，你需要安装该环境，才能使用 NewFile++.

前往微软网站下载 Desktop Runtime:
[https://dotnet.microsoft.com/zh-cn/download/dotnet/10.0](https://dotnet.microsoft.com/zh-cn/download/dotnet/10.0)

或者，使用 WinGet 下载并安装 Desktop Runtime
```
winget install Microsoft.DotNet.DesktopRuntime.10
```
## 使用
### 打开配置界面
用法：
`NewFile++.exe`

对于普通用户，你可以前往开始菜单中打开 `NewFile++` 直接打开配置窗口。
你也可以在控制面板的 *外观和个性化* 中找到 `NewFile++` 来打开配置界面。

### 打开主窗口
用法：
`NewFile++.exe <Path>`

其中：
- `<Path>`: 起始路径位置，支持文件路径或者目录。

对于普通用户，你只需要在配置窗口中设置预设菜单项即可。如果想在更多的位置添加 NewFile++，请提出 Issue 或者使用诸如 [`ContextMenuManager`](https://github.com/BluePointLilac/ContextMenuManager) 等菜单配置工具来完成。

## FAQ
- **Q:** NewFile++ 会取代文件资源管理器的新建菜单吗？
- **A:** 不会，NewFile++ 的菜单项与原生菜单相独立。

## 许可协议
本项目使用 Apache 2.0 许可协议授权，法律文本详见 ./LICENSE.TXT 或应用内关于界面。

## 第三方软件
详见应用内关于页面。
