# NorGuete: Password Manager

**English** | [Español](README.es.md)

Desktop password manager for Windows that stores everything locally, with no third-party services.

> **Pre-release (v0.1.0).** This is a learning project that has not been security audited. It cannot export or import your data yet.

## Features

- Password generator, available without creating an account.
- Accounts protected by a master password and a recovery code.
- Vault to add, view, copy, open, edit and delete passwords.
- Passwords grouped by site.
- Light, Dark, Midnight and system themes, plus accent color.
- Separate settings for each user.

The app interface is in Spanish.

## Security

- The key is derived with **PBKDF2-SHA256** (3,000,000 iterations).
- Platform names, usernames, passwords, URLs and notes are encrypted with **AES-256-GCM**.
- Your account name, dates and the number of platforms and passwords are **not encrypted**.
- Copied data stays out of the Windows clipboard history and is not synced.
- If you lose both the master password **and** the recovery code, your data cannot be recovered.

## Where data is stored

In `%LocalAppData%\NorGuete\Password Manager` (`vault.db`, `settings.json` and `Backups`).

**Portable mode:** if a `portable.txt` file sits next to the `.exe`, data is stored in the `UserData` folder beside the app.

## Building

Requirements:

- 64-bit Windows 10 (version 1809 or later).
- Visual Studio with the WinUI application development tools.
- .NET 10 SDK.

Steps:

1. Clone the repository.
2. Open `Password Manager.slnx`.
3. Set `Password Manager` as the startup project and select the `x64` platform.
4. Run.

## Project structure

| Folder | Contents |
|---|---|
| `Password Manager` | The application |
| `Noriega.UI` | Reusable component library |
| `Password Manager.Tests` | Tests (MSTest) |

## Built with

C#, .NET 10, WinUI 3, Entity Framework Core and SQLite.

## Roadmap

- Automatic clipboard clearing.
- Auto-lock on inactivity.
- Database export and import.
- Account, Security and Drive pages.
- Password generator inside the form.
- Site icons.
