# ListenBee

MusicBee plugin that shows the current track on Discord as **"Listening to"**, not "Playing". It works like
[DiscordBee](https://github.com/sll552/DiscordBee) but uses Discord's newer activity features.

## Features

- **Listening activity:** your profile shows *Listening to MusicBee*.
- **Track in the member list:** the status line can show *Listening to &lt;track title&gt;*. You can switch it to the
  artist line or the app name.
- **Progress bar:** the card shows elapsed and total time. Seeking in MusicBee is picked up within about 5 seconds.
- **Clickable title:** line 1 links to a URL. By default this is a YouTube search for the track. Leave the link empty
  to turn it off.
- **Album covers for local files:** the cover is looked up on iTunes by album artist and album. Nothing is uploaded and
  no API key is needed. If no match is found, the MusicBee logo is shown.
- **Reconnects by itself** when Discord starts after MusicBee.
- **Hides while paused** by default. You can keep it visible instead, with a pause icon.

## Build & install

You need the .NET SDK (6 or newer). The plugin targets .NET Framework 4.8, which ships with Windows.

```powershell
dotnet build -c Release
# from an elevated PowerShell:
.\install.ps1
```

`dist\` mirrors the Plugins folder: `mb_ListenBee.dll` goes in `Plugins\`, and `DiscordRPC.dll` and
`Newtonsoft.Json.dll` go in `Plugins\ListenBee\`. Restart MusicBee after installing.

Don't run DiscordBee at the same time. Both would fight over the same Discord status.

## Settings

The settings are under Edit → Preferences → Plugins → ListenBee. They are saved to `%APPDATA%\MusicBee\ListenBee.json`.

| Setting | Default |
|---|---|
| Discord application ID | `409394531948298250` (DiscordBee's public "MusicBee" app) |
| Line 1 (details) | `[TrackTitle]` |
| Line 2 (state) | `[Artist]` |
| Cover text | `[Album]` |
| Line 1 link | `https://www.youtube.com/results?search_query=[Artist]+[TrackTitle]` |
| Member list shows | Listening to &lt;line 1&gt; |

Any MusicBee tag or file property name in brackets works as a placeholder. Examples include `[TrackTitle]`,
`[Artist]`, `[AlbumArtist]`, `[Album]`, `[Year]`, `[Genre]`, `[Composer]`, `[TrackNo]`, `[Kind]`, `[SampleRate]` and
`[Bitrate]`. A placeholder name that doesn't exist stays visible as typed, so typos are easy to spot.

### Own Discord application

The name in "Listening to **MusicBee**" is the Discord application's name. To change it:

1. Create an application at <https://discord.com/developers/applications>.
2. Under *Rich Presence → Art Assets*, upload a `logo` image (used when no cover is found) and a `pause` image.
3. Paste the Application ID into the settings.

## Code

| File | Purpose |
|---|---|
| `Plugin.cs` | MusicBee entry points, Discord connection, update timer |
| `Plugin.Presence.cs` | Builds the "Listening to" activity from the playing track |
| `SettingsPanel.cs` | The settings section in MusicBee's preferences |
| `Settings.cs` | Settings and their defaults, stored as JSON |
| `Covers.cs` | Album cover lookup on iTunes |
| `Text.cs` | Fits text and links to Discord's limits, matches album titles |
| `MusicBeeInterface.cs` | MusicBee's plugin API (unchanged) |
