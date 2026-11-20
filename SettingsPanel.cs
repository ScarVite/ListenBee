using System;
using System.Drawing;
using System.Windows.Forms;
using DiscordRPC;

namespace MusicBeePlugin
{
    // ListenBee's section in MusicBee's Preferences > Plugins. Lives while the preferences window is open.
    internal sealed class SettingsPanel
    {
        public const int Height = 290;

        private const int InputLeft = 170;
        private const int InputWidth = 360;
        private const int RowHeight = 28;

        private readonly TextBox appId, details, state, largeText, detailsUrl;
        private readonly ComboBox statusDisplay;
        private readonly CheckBox showCovers, showWhenPaused;
        private readonly Panel panel;
        private int y;

        public SettingsPanel(Panel panel, Settings settings)
        {
            this.panel = panel;
            appId = Row("Discord application ID:", new TextBox { Text = settings.AppId });
            details = Row("Line 1 (details):", new TextBox { Text = settings.Details });
            state = Row("Line 2 (state):", new TextBox { Text = settings.State });
            largeText = Row("Cover text:", new TextBox { Text = settings.LargeText });
            detailsUrl = Row("Line 1 link (empty = off):", new TextBox { Text = settings.DetailsUrl });

            // Item order matches StatusDisplayType: Name = 0, State = 1, Details = 2.
            statusDisplay = Row("Member list shows:", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
            statusDisplay.Items.AddRange(new object[] { "Listening to <app name>", "Listening to <line 2>", "Listening to <line 1>" });
            statusDisplay.SelectedIndex = Math.Max(0, Math.Min(2, (int)settings.StatusDisplay));

            showCovers = Row("", new CheckBox { Text = "Show album covers (looked up on iTunes)", Checked = settings.ShowCovers });
            showWhenPaused = Row("", new CheckBox { Text = "Keep status while paused", Checked = settings.ShowWhenPaused });
            panel.Controls.Add(new Label
            {
                AutoSize = true,
                MaximumSize = new Size(InputLeft + InputWidth, 0),
                Location = new Point(0, y + 4),
                Text = "Placeholders: any MusicBee tag or file property in brackets, e.g. [TrackTitle] [Artist] [Album] "
                    + "[AlbumArtist] [Year] [Genre] [Kind] [SampleRate] [Bitrate]. Line 1 link values are URL-encoded.",
            });
        }

        public bool IsOpen => !appId.IsDisposed;

        public void ApplyTo(Settings settings)
        {
            settings.AppId = string.IsNullOrWhiteSpace(appId.Text) ? Settings.DefaultAppId : appId.Text.Trim();
            settings.Details = details.Text;
            settings.State = state.Text;
            settings.LargeText = largeText.Text;
            settings.DetailsUrl = detailsUrl.Text;
            settings.StatusDisplay = (StatusDisplayType)statusDisplay.SelectedIndex;
            settings.ShowCovers = showCovers.Checked;
            settings.ShowWhenPaused = showWhenPaused.Checked;
        }

        private T Row<T>(string label, T input) where T : Control
        {
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(0, y + 4) });
            input.Location = new Point(InputLeft, y);
            input.Width = InputWidth;
            panel.Controls.Add(input);
            y += RowHeight;
            return input;
        }
    }
}
