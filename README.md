<p align="center">
  <img src="docs/images/nt8-autologin.png" width="100%" alt="NT8 AutoLogin — Windows launcher for NinjaTrader 8.1.x">
</p>

<p align="center">
  <strong><a href="https://github.com/CaptainJack1568/NT8-AutoLogin/releases/latest">Download for Windows</a></strong>
  &nbsp; · &nbsp; <a href="https://github.com/CaptainJack1568/NT8-AutoLogin/releases">All releases</a>
  &nbsp; · &nbsp; <a href="NT8%20AutoLogin_UserManual.txt">User guide</a>
  &nbsp; · &nbsp; <a href="LICENSE">MIT license</a>
</p>

**NT8 AutoLogin** starts NinjaTrader, fills in the sign-in form and submits it. Once you’ve saved your credentials, click **Priority Launch** to sign in again without clearing local market data.

<p align="center">
  <img src="docs/images/launcher.png" width="580" alt="Launcher preview with Priority Launch, Reset, Clear Data, the activity log and the NinjaTrader path"><br>
  <sub>Launcher preview · Start NinjaTrader, reset saved credentials or clear local data.</sub>
</p>

## First launch

You’ll need Windows, NinjaTrader 8.1.x and [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48).

1. Select **Download for Windows** above and choose the app ZIP on the release page.
2. Close NinjaTrader, extract the ZIP and open `NT8 AutoLogin.exe`.
3. Check **Main Executable Path**. If needed, use **Browse...** to select your installed `NinjaTrader.exe`.
4. Click **Priority Launch**. Enter your password and select **OK**. Leave the username blank only if NinjaTrader already remembers it.
5. Check the sign-in result in NinjaTrader.

<p align="center">
  <img src="docs/images/CredentialsForm.png" width="366" alt="First-run sign-in dialog with an optional username and a required password">
</p>

The app remembers the executable path after a successful launch. It tries to set the NinjaTrader process priority to **High** and continues if Windows declines the change.

## Saved credentials

The app encrypts credentials from the sign-in dialog with Windows DPAPI and saves them locally for the current Windows user. Only save credentials on a trusted Windows account.

To switch accounts, click **Reset** and enter new details on the next **Priority Launch**. Reset leaves your NinjaTrader data in place.

## Before you clear data

> [!WARNING]
> **Clear Data** and **command-line sign-in with a username and password** delete local data without a confirmation prompt. Back up anything you need first. Your data provider may be unable to restore older market history.

| Action | What happens |
| --- | --- |
| **Priority Launch** | Starts NinjaTrader and submits the sign-in form. Keeps local history. |
| **Clear Data** | Requires NinjaTrader to be closed. Deletes and recreates the eight folders below. |
| **Command line** | Signing in with credentials runs the same cleanup first. Passwords passed as arguments may appear in process logs. |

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

## Build from source

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and the [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net48) on Windows. Run this command from the repository root.

```powershell
dotnet build "NT8 AutoLogin.sln" -c Release
```

The executable is in `NT8 AutoLogin\bin\Release\net48\`.

## Help and feedback

The [user guide](NT8%20AutoLogin_UserManual.txt) covers installation, sign-in and troubleshooting. For downloads and changes in each release, see [Releases](https://github.com/CaptainJack1568/NT8-AutoLogin/releases).

To [report a problem](https://github.com/CaptainJack1568/NT8-AutoLogin/issues), include the app version, NinjaTrader version and steps to reproduce it. Remove account details from logs and screenshots before sharing.
