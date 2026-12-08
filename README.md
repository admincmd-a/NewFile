<h1 align="left">
    <img src="./readme/h1.svg" alt="NewFile++" />
</h1>

NewFile++ is a new file creation utility. She supports creating files or folders by entering any valid file name or relative path. She was originally designed to solve the problems of the Windows "New" menu having too many items and the inability to create rare file types. It is built using .NET 10.

选择语言（Select Language）
[简体中文](./README_CN.md) | **English**

> [!IMPORTANT]
> 本内容使用机器或 AI 翻译，其意义可能与原文有偏差。
>
> This content is translated by machine or AI, and its meaning may differ from the original.

> [!IMPORTANT]
> This project is still under development. Some features are not yet complete, there may be undesirable bugs, and the program may have defects.

## Overview
![NewFile++ Main Interface](./readme/DEMO.GIF)

### Quick Look
- The main window supports creating files or folders by entering any valid file name or relative path.
- If the file type has a "New" menu registered in the registry, it supports generating or copying templates according to the registry configuration.
- The main window features a speed almost identical to the native File Explorer's "New" file creation.
- Customizable File Explorer menu configuration, supporting custom text, icons, positions, etc.
- Supports optional window styles.

### Features

NewFile++ provides an interface that allows you to create files by entering any valid file name or relative path (similar to the new file logic implemented in IDEs like Visual Studio). If the file is registered in the registry with a "New" menu, NewFile++ will generate or copy a new file according to the registry configuration (the effect is equivalent to creating a new file from the native "New" menu).

To achieve a speed close to the native File Explorer, the main interface abandons the .NET WinForms abstraction layer and instead uses Win32 to create the window directly. Now, the time from clicking the menu item to being able to type a file name in the main window is essentially the same as the time from creating a new file in File Explorer to typing a file name.

Additionally, to facilitate invoking NewFile++ to open the main interface, NewFile++ provides optional and flexible File Explorer menu configurations, including the directory background menu of the File Explorer Win32 menu and the "New" menu by default.

For example, you can modify the text, icon, and position of the preset menus for NewFile++, or choose whether to enable them.
![NewFile++ Configuration interface and the NewFile++ menu items added in File Explorer](./readme/000001.PNG)

Furthermore, NewFile++ offers several options to modify the main window, enabling styles such as having only a text box. More options will be added in the future.
![NewFile++ Main Interface Preset: Text box only](./readme/000002.PNG)

*This setting is: Use no-text style; Use no-title-bar style.*

### System Requirements
- .NET 10
- Windows 10 1809 or higher

## Contributing
This project is maintained by an individual with limited time, energy, and ability, so the code may not be perfect. Issues and PRs are welcome.

## Installation
### Compiled Binaries
You can download the latest release from the [Releases](https://github.com/admincmd-a/NewFile/releases) section on the right.
Alternatively, you can clone this repository and build it yourself.

### Runtime
NewFile++ is built using .NET 10. If the .NET 10 Desktop Runtime is not already installed on your computer, you will need to install it to use NewFile++.

Go to the Microsoft website to download the Desktop Runtime:
[https://dotnet.microsoft.com/zh-cn/download/dotnet/10.0](https://dotnet.microsoft.com/zh-cn/download/dotnet/10.0)

Or, use WinGet to download and install the Desktop Runtime:
```
winget install Microsoft.DotNet.DesktopRuntime.10
```


## Usage
### Opening the Configuration Interface
Usage:
`NewFile++.exe`

For regular users, you can open the configuration window by going to the Start menu and clicking `NewFile++`.
You can also find `NewFile++` in the Control Panel under *Appearance and Personalization* to open the configuration interface.

### Opening the Main Window
Usage:
`NewFile++.exe <Path>`

Where:
- `<Path>`: The starting path location, supporting file paths or directories.

For regular users, you only need to set up the preset menu items in the configuration window. If you want to add NewFile++ to more locations, please submit an Issue or use menu configuration tools such as [`ContextMenuManager`](https://github.com/BluePointLilac/ContextMenuManager).

## FAQ
- **Q:** Will NewFile++ replace the native File Explorer "New" menu?
- **A:** No, NewFile++ menu items are independent of the native menu.

## License
This project is licensed under the Apache License 2.0. For the legal text, please refer to `./LICENSE.TXT` or the About interface within the application.

## Third-Party Software
See the About page within the application for details.
