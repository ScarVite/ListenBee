# ListenBee

MusicBee plugin that shows your current track on Discord as "Listening to" instead of "Playing".
Similar to [DiscordBee](https://github.com/sll552/DiscordBee).

## Features

- "Listening to" status with the track in the member list
- Progress bar
- Clickable title (YouTube search by default)
- Album covers from iTunes
- Reconnects when Discord starts after MusicBee
- Hidden while paused (optional)

## Install

Requires the .NET SDK 6 or newer.

```powershell
dotnet build -c Release
.\install.ps1   # from an elevated PowerShell
```

Restart MusicBee afterwards. Don't run DiscordBee at the same time.

## Settings

Edit → Preferences → Plugins → ListenBee, saved to `%APPDATA%\MusicBee\ListenBee.json`.

| Setting | Default |
|---|---|
| Discord application ID | `409394531948298250` (DiscordBee's "MusicBee" app) |
| Line 1 | `[TrackTitle]` |
| Line 2 | `[Artist]` |
| Cover text | `[Album]` |
| Line 1 link | `https://www.youtube.com/results?search_query=[Artist]+[TrackTitle]` |
| Member list shows | Line 1 |

Text fields accept any MusicBee tag in brackets, e.g. `[AlbumArtist]`, `[Year]` or `[Genre]`.

To show a name other than "MusicBee", create an application in the
[Discord Developer Portal](https://discord.com/developers/applications), upload `logo` and `pause` art assets and
put its application ID in the settings.
