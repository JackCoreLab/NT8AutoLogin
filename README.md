<p align="center">
  <img src="docs/images/nt8-autologin.png" width="100%" alt="NT8 AutoLogin — Windows launcher for NinjaTrader 8.1.x">
</p>

<p align="center">
  <strong><a href="https://github.com/CaptainJack1568/NT8-AutoLogin/releases/download/v1.1/NT8-AutoLogin-V1.1.zip">Download v1.1 for Windows (ZIP)</a></strong>
  &nbsp; · &nbsp; <a href="https://github.com/CaptainJack1568/NT8-AutoLogin/releases">All releases</a>
  &nbsp; · &nbsp; <a href="NT8%20AutoLogin_UserManual.txt">User guide</a>
  &nbsp; · &nbsp; <a href="LICENSE">MIT license</a>
</p>

**NT8 AutoLogin** starts NinjaTrader 8.1.x, fills in the sign-in form and submits it. After the first setup, use **Priority Launch** to sign in again without clearing your local market data.

<p align="center">
  <img src="docs/images/MainForm.png" width="586" alt="NT8 AutoLogin v1.1 with Priority Launch at the top left, the activity log on the right and the NinjaTrader path below">
</p>

## First launch

You’ll need Windows, NinjaTrader 8.1.x and [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48). The v1.1 app runs from a single executable.

1. Close NinjaTrader. Extract the ZIP and open `NT8 AutoLogin.exe`.
2. Check **Main Executable Path**. If you installed NinjaTrader in a different folder, use **Browse...** to select your copy of `NinjaTrader.exe`.
3. Click **Priority Launch**. Enter your password and select **OK**. Leave the username blank only if NinjaTrader already remembers it.
4. Check the sign-in result in NinjaTrader. The launcher submits the form, and NinjaTrader handles authentication.

<p align="center">
  <img src="docs/images/CredentialsForm.png" width="366" alt="First-run sign-in dialog with an optional username and a required password">
</p>

The app remembers the executable path after a successful launch. It tries to set the NinjaTrader process priority to **High** and continues if Windows declines the change.

## Saved credentials

The app saves credentials entered in the sign-in dialog locally and encrypts them with Windows DPAPI for the current Windows user. Use a trusted Windows account. To switch accounts, click **Reset** and enter new details on the next **Priority Launch**. Reset leaves your NinjaTrader data in place.

## Before you clear data

> [!WARNING]
> **Clear Data** and **command-line sign-in with a username and password** delete local data without a confirmation prompt. Back up anything you need first. Your data provider may be unable to restore older market history.

| Action | What happens |
| --- | --- |
| **Priority Launch** | Starts NinjaTrader and submits the sign-in form. Keeps local history. |
| **Clear Data** | Requires NinjaTrader to be closed. Deletes and recreates the eight folders below. |
| **Command-line sign-in** | Runs the same cleanup before launching. Passwords passed as arguments may appear in process logs. |

<details>
<summary>Which folders are affected?</summary>

Under the NinjaTrader 8 folder in Documents, cleanup affects these groups.

| Contents | Folders |
| --- | --- |
| Cached and temporary files | `cache`, `db\cache`, `tmp` |
| Logs and diagnostic traces | `log`, `trace` |
| Daily, minute and tick history | `db\day`, `db\minute`, `db\tick` |

Market Replay files in `db\replay` are outside the cleanup list. Historical Playback may need tick data again after cleanup.

</details>

## Releases

| Version | Windows package | Changes |
| --- | --- | --- |
| [**v1.1**](https://github.com/CaptainJack1568/NT8-AutoLogin/releases/tag/v1.1) | [Download ZIP](https://github.com/CaptainJack1568/NT8-AutoLogin/releases/download/v1.1/NT8-AutoLogin-V1.1.zip) | Priority Launch comes first. DPI settings are built into the EXE. |
| [v1.0](https://github.com/CaptainJack1568/NT8-AutoLogin/releases/tag/v1.0) | [Original ZIP](https://github.com/CaptainJack1568/NT8-AutoLogin/releases/download/v1.0/NT8-AutoLogin-V1.0.zip) | First release with automatic sign-in, encrypted local credentials and data cleanup. |

## Build from source

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and the [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net48) on Windows. Run this command from the repository root.

```powershell
dotnet build "NT8 AutoLogin.sln" -c Release
```

The executable is in `NT8 AutoLogin\bin\Release\net48\`. See the [v1.1 technical notes](https://github.com/CaptainJack1568/NT8-AutoLogin/blob/v1.1/README.md) for the WinForms and Windows UI Automation implementation.

## Help and feedback

Read the [user guide](NT8%20AutoLogin_UserManual.txt) or [open an issue](https://github.com/CaptainJack1568/NT8-AutoLogin/issues). Include the app version, NinjaTrader version and steps to reproduce the problem. Remove account details from logs and screenshots before sharing.
