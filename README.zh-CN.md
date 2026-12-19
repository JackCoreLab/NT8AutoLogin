<p align="center">
  <img src="docs/images/nt8-autologin.png" width="100%" alt="NT8 AutoLogin · 适用于 Windows 的 NinjaTrader 8.1.x 启动工具">
</p>

<p align="center">
  <a href="README.md">English</a> &nbsp;·&nbsp; <strong>简体中文</strong>
</p>

<p align="center">
  <strong><a href="https://github.com/CaptainJack1568/NT8AutoLogin/releases/latest">下载 Windows 版</a></strong>
  &nbsp; · &nbsp; <a href="https://github.com/CaptainJack1568/NT8AutoLogin/releases">全部版本</a>
  &nbsp; · &nbsp; <a href="PORTABLE.md">使用说明</a>
  &nbsp; · &nbsp; <a href="LICENSE">MIT 许可证</a>
</p>

**NT8 AutoLogin** 可以启动 NinjaTrader，自动填写并提交登录表单。首次保存登录信息后，日常使用时点击 **优先启动** 即可再次登录，保留本地行情数据。

<p align="center">
  <img src="docs/images/launcher-zh.png" width="580" alt="主界面左侧是三个操作按钮，右侧为操作日志，底部可设置 NinjaTrader 主程序路径">
</p>

| 操作 | 功能 |
| --- | --- |
| **优先启动** | 启动 NinjaTrader 并提交登录信息。程序会尝试将进程优先级设为高，Windows 拒绝调整时仍会继续登录。 |
| **重置** | 删除启动器保存的登录信息，保留主程序路径和行情数据。 |
| **清除数据** | 打开独立选择页，可按需清理缓存、日志和历史行情。 |

## 首次登录

**系统要求** · Windows、NinjaTrader 8.1.x 和 [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) 或更高的 4.x 版本。运行程序无需安装 SDK。

1. 打开[最新版本](https://github.com/CaptainJack1568/NT8AutoLogin/releases/latest)，在 **Assets** 下下载 **.exe** 文件。关闭 NinjaTrader，双击下载的文件即可运行。
2. 检查 **主程序路径**。如有需要，点击 **浏览...**，选择已安装的 `NinjaTrader.exe`。
3. 点击 **优先启动**，填写密码并点击 **确定**。只有在 NinjaTrader 已记住正确用户名时，才可留空用户名。
4. 在 NinjaTrader 中确认登录结果。启动器会在提交登录表单后记住主程序路径。

同一个程序随 Windows 显示语言切换。简体和繁体中文环境都显示简体中文，其他语言环境显示英文。

## 按需清理本地数据

> [!WARNING]
> **从 V1.2 起，默认勾选全部 8 项，包括历史行情。** 点击 **确定清除** 立即执行，不会再次询问。请先备份需要保留的数据。删除无法撤销，历史行情可能无法重新下载。

关闭 NinjaTrader 并核对启动器版本。V1.2 及更高版本点击 **清除数据** 后，原窗口会切换到选择页。旧版可能直接开始清理。

<p align="center">
  <img src="docs/images/cleanup-zh.png" width="580" alt="缓存与临时文件、诊断日志及历史行情共 8 项全部勾选，左下角为取消，右下角为确定清除">
</p>

- **保留历史行情** 时，请取消勾选日线、分钟和逐笔 (Tick) 数据。若只清理缓存和临时文件，还需取消勾选两项日志。
- 点击 **取消** 或按 `Esc` 返回主界面，保留所有数据。
- 点击 **确定清除** 只会删除勾选项。没有勾选任何项目时，按钮不可用。操作结束后自动返回主界面，可在右侧日志查看结果。

> [!CAUTION]
> **命令行登录会在启动前清理全部 8 项。** 通过命令行传入用户名和密码时，程序会跳过选择页，删除本地历史行情。密码还可能出现在命令历史或进程日志中。日常登录推荐使用 **优先启动**。

## 登录信息与隐私

Windows 会为当前用户加密启动器保存的登录信息，并将其保存在本机。请仅在可信的 Windows 账户下保存。更换账号或密码时，点击 **重置**，下次 **优先启动** 时重新填写。

如果登录未完成，请查看操作日志并核对主程序路径。分享截图或日志前，请遮盖账号信息。

<details>
<summary><strong>在 Windows 上构建、测试与打包</strong></summary>

安装 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) 或 [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)，以及 [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net48)。在项目根目录打开 PowerShell，依次运行以下命令。

```powershell
dotnet build "NT8 AutoLogin.sln" -c Release
dotnet build tests\NT8AutoLogin.Tests.csproj -c Release
.\tests\bin\Release\net48\NT8AutoLogin.Tests.exe
```

运行 `.\build-portable.ps1` 可生成 Windows 可执行文件和源码 ZIP。默认输出目录为 `发布`。如果该目录已有文件，请用 `-OutputDirectory` 指定一个空目录。

</details>

---

本项目采用 [MIT 许可证](LICENSE)。
