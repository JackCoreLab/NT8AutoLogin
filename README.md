<p align="center">
  <img src="docs/images/nt8-autologin.png" width="100%" alt="NT8 AutoLogin · Windows launcher for NinjaTrader 8.1.x">
</p>

<p align="center">
  <strong>English</strong> &nbsp;·&nbsp; <a href="README.zh-CN.md">简体中文</a>
</p>

<p align="center">
  <strong><a href="https://github.com/CaptainJack1568/NT8AutoLogin/releases/latest">Download for Windows</a></strong>
  &nbsp; · &nbsp; <a href="https://github.com/CaptainJack1568/NT8AutoLogin/releases">All releases</a>
  &nbsp; · &nbsp; <a href="PORTABLE.md#english">User guide</a>
  &nbsp; · &nbsp; <a href="LICENSE">MIT license</a>
</p>

**NT8 AutoLogin** starts NinjaTrader, fills in the sign-in form and submits it. Save your credentials once, then use **Priority Launch** for everyday sign-ins while keeping your local market data.

<p align="center">
  <img src="docs/images/launcher-en.png" width="580" alt="Main window with three actions on the left, the activity log on the right and the NinjaTrader executable path below">
</p>

| Action | What it does |
| --- | --- |
| **Priority Launch** | Starts NinjaTrader and submits your credentials. Requests high process priority and continues if Windows declines. |
| **Reset** | Removes the launcher’s saved credentials. Your executable path and market data stay in place. |
| **Clear Data** | Opens a separate page to select caches, logs and market history for deletion. |

## First sign-in

**Requirements** · Windows, NinjaTrader 8.1.x and [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) or a later 4.x release. No SDK is required to run the app.

1. Open [the latest release](https://github.com/CaptainJack1568/NT8AutoLogin/releases/latest) and download the **.exe** under **Assets**. Close NinjaTrader and double-click the downloaded file.
2. Check **Main Executable Path**. If needed, click **Browse...** and select your installed `NinjaTrader.exe`.
3. Click **Priority Launch**, enter your password and select **OK**. Leave the username blank only if NinjaTrader remembers the correct one.
4. Verify the result in NinjaTrader. The launcher remembers the executable path after submitting the sign-in form.

The same executable follows your Windows display language. Both Simplified and Traditional Chinese settings show Simplified Chinese. All other settings show English.

## Clear selected data

> [!WARNING]
> **From V1.2 onward, all eight items are selected by default, including market history.** Clicking **Clear selected** starts deletion immediately without a second prompt. Back up anything you need first. Deletion is permanent, and older market data may be unavailable for download.

Close NinjaTrader and check your launcher version. In V1.2 and later, **Clear Data** opens the selection page in the same window. Earlier versions may start deleting files immediately.

<p align="center">
  <img src="docs/images/cleanup-en.png" width="580" alt="All eight items selected across cache and temporary files, diagnostic logs and market history. Cancel is on the left and Clear selected is on the right.">
</p>

- **Keep your history** by unchecking daily, minute and tick data. To clear only caches and temporary files, uncheck both logs as well.
- **Cancel** or `Esc` returns to the main screen without deleting anything.
- **Clear selected** deletes only the checked items. The button is disabled if nothing is selected. When cleanup ends, the main screen returns automatically. Check the log on the right for results.

> [!CAUTION]
> **Command-line sign-in clears all eight items before launch.** Passing a username and password as arguments skips the selection page and deletes local market history. Passwords may also appear in shell history or process logs. Use **Priority Launch** for everyday sign-ins.

## Saved credentials and privacy

Windows encrypts the launcher’s saved credentials for the current user and stores them locally. Save credentials only on a trusted Windows account. To switch accounts or change a password, click **Reset** and enter the new details on the next **Priority Launch**.

If sign-in fails, check the activity log and verify the executable path. Remove account details from screenshots and logs before sharing.

<details>
<summary><strong>Build, test and package on Windows</strong></summary>

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and the [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net48). Run these commands in PowerShell from the repository root.

```powershell
dotnet build "NT8 AutoLogin.sln" -c Release
dotnet build tests\NT8AutoLogin.Tests.csproj -c Release
.\tests\bin\Release\net48\NT8AutoLogin.Tests.exe
```

Run `.\build-portable.ps1` to produce the Windows executable and a source ZIP. The default output directory is `发布`. If it already contains files, specify an empty directory with `-OutputDirectory`.

</details>

---

Released under the [MIT license](LICENSE).
