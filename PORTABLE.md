# NT8 AutoLogin · 便携版使用说明

[简体中文](#简体中文) · [English](#english)

## 简体中文

在已安装 NinjaTrader 8.1.x 和 .NET Framework 4.8 或更高 4.x 版本的 Windows 电脑上，下载 EXE 即可直接运行。无需安装 SDK。Windows 显示语言为简体或繁体中文时，程序显示简体中文，其他语言环境显示英文。

### 登录与换号

1. 关闭 NinjaTrader，双击从 GitHub 下载的 `NT8AutoLoginV1.2.exe`。本地构建的文件名为 `NT8 AutoLogin V1.2.exe`。
2. 检查 **主程序路径**。如有需要，点击 **浏览** 并选择已安装的 `NinjaTrader.exe`。
3. 点击 **优先启动**。首次使用时请输入密码。只有在 NinjaTrader 已记住正确用户名时，才可留空用户名。
4. 在 NinjaTrader 中确认登录结果。下次使用 **优先启动** 即可再次登录，保留本地行情数据。

请仅在可信的 Windows 账户下保存登录信息。Windows 会为当前用户加密并在本机保存这些信息。更换账号或更新密码时，点击 **重置**，再点 **优先启动** 重新填写。重置保留主程序路径和行情数据。

### 清理前先备份

**默认勾选全部 8 项，包括历史行情。点击“确定清除”立即执行，不会再次询问。** 删除无法撤销，历史行情可能无法重新下载。请先备份需要保留的数据。

关闭 NinjaTrader，点击 **清除数据**。原窗口会切换到同尺寸的选择页，打开本页不会删除文件。

- 取消勾选要保留的项目。若只需清理应用缓存、数据库缓存和临时文件，请取消勾选跟踪日志、运行日志及日线、分钟、逐笔 (Tick) 数据。没有勾选任何项目时，**确定清除** 按钮不可用。
- 点击左下角的 **取消** 或按 `Esc`，可返回主界面并保留所有数据。
- 点击右下角的 **确定清除**，立即清理勾选项。操作结束后自动返回主界面，可在右侧日志查看结果。

**请避免通过命令行传入用户名和密码。** 这种登录方式会跳过选择页，在启动前清理全部 8 项，包括历史行情。密码也可能出现在命令历史或进程日志中。

---

## English

Download the EXE on a Windows PC with NinjaTrader 8.1.x and .NET Framework 4.8 or a later 4.x release. No SDK is required. The app displays Simplified Chinese when the Windows display language is Simplified or Traditional Chinese. Otherwise, it displays English.

### Sign in or switch accounts

1. Close NinjaTrader and double-click `NT8AutoLoginV1.2.exe` from GitHub. Local builds use the filename `NT8 AutoLogin V1.2.exe`.
2. Check **Main Executable Path**. If needed, click **Browse** and select your installed `NinjaTrader.exe`.
3. Click **Priority Launch**. Enter your password on first use. Leave the username blank only if NinjaTrader already remembers the correct username.
4. Verify the result in NinjaTrader. Next time, click **Priority Launch** to sign in again while keeping your local market data.

Save credentials only on a trusted Windows account. Windows encrypts them for the current user and stores them locally. To switch accounts or update a password, click **Reset**, then **Priority Launch** and enter the new credentials. Reset keeps your executable path and market data.

### Back up data before cleanup

**All eight items are selected by default, including market history. Clicking “Clear selected” starts cleanup immediately without another prompt.** Deletion is permanent. You may be unable to download older market history again. Back up anything you need first.

Close NinjaTrader and click **Clear Data**. The selection page opens in the same window without resizing it or deleting files.

- Uncheck anything you want to keep. To clear only the application cache, database cache and temporary files, uncheck trace logs, application logs and daily, minute and tick data. **Clear selected** is disabled when nothing is selected.
- Click **Cancel** at the bottom left or press `Esc` to return to the main screen without deleting anything.
- Click **Clear selected** at the bottom right to delete the checked items immediately. The launcher automatically returns to the main screen when cleanup ends. Check the log on the right for the result.

**Avoid passing your username and password as command-line arguments.** This sign-in method skips the selection page and clears all eight items before launch, including market history. Passwords may also appear in shell history or process logs.
