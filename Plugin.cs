using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using DiscordRPC;

namespace MusicBeePlugin
{
    // MusicBee entry points. The presence itself is built in Plugin.Presence.cs.
    public partial class Plugin
    {
        private const string PluginName = "ListenBee";

        private readonly PluginInfo about = new PluginInfo();
        private readonly object sync = new object();
        private MusicBeeApiInterface mb;
        private Settings settings = new Settings();
        private string settingsFile;
        private SettingsPanel settingsPanel;
        private DiscordRpcClient discord;
        private System.Threading.Timer timer;
        private volatile bool dirty;
        private volatile bool reconnect;

        static Plugin()
        {
            // Dependencies live in Plugins\ListenBee\ so they can't clash with other plugins' copies.
            AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
            {
                var location = typeof(Plugin).Assembly.Location;
                if (location.Length == 0)
                {
                    return null;
                }

                var file = Path.Combine(Path.GetDirectoryName(location), PluginName, new AssemblyName(e.Name).Name + ".dll");
                return File.Exists(file) ? Assembly.LoadFrom(file) : null;
            };
        }

        public PluginInfo Initialise(IntPtr apiInterfacePtr)
        {
            mb = new MusicBeeApiInterface();
            mb.Initialise(apiInterfacePtr);
            about.PluginInfoVersion = PluginInfoVersion;
            about.Name = PluginName;
            about.Description = "Shows \"Listening to\" on Discord with the current track";
            about.Author = "ScarVite";
            about.TargetApplication = "";
            about.Type = PluginType.General;
            about.VersionMajor = 1;
            about.VersionMinor = 0;
            about.Revision = 0;
            about.MinInterfaceVersion = MinInterfaceVersion;
            about.MinApiRevision = MinApiRevision;
            about.ReceiveNotifications = ReceiveNotificationFlags.PlayerEvents;
            about.ConfigurationPanelHeight = SettingsPanel.Height;

            // MusicBee may run with .NET's legacy TLS defaults; the cover lookup needs TLS 1.2.
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            settingsFile = Path.Combine(mb.Setting_GetPersistentStoragePath(), PluginName + ".json");
            settings = Settings.Load(settingsFile);
            timer = new System.Threading.Timer(_ => Tick(), null, Timeout.Infinite, Timeout.Infinite);
            return about;
        }

        public bool Configure(IntPtr panelHandle)
        {
            if (panelHandle != IntPtr.Zero)
            {
                settingsPanel = new SettingsPanel((Panel)Control.FromHandle(panelHandle), settings);
            }

            return false;
        }

        // Called when the user clicks Save/Apply in MusicBee's preferences.
        public void SaveSettings()
        {
            if (settingsPanel == null || !settingsPanel.IsOpen)
            {
                return;
            }

            var oldAppId = settings.AppId;
            settingsPanel.ApplyTo(settings);
            settings.Save(settingsFile);
            reconnect |= settings.AppId != oldAppId;
            Refresh();
        }

        public void Close(PluginCloseReason reason)
        {
            timer?.Dispose();
            // No lock: never block MusicBee's thread on a running Tick. A racing Tick fails and logs.
            var client = discord;
            discord = null;
            client?.Dispose(); // Discord drops the activity when the connection closes
        }

        public void Uninstall()
        {
            if (File.Exists(settingsFile))
            {
                File.Delete(settingsFile);
            }
        }

        public void ReceiveNotification(string sourceFileUrl, NotificationType type)
        {
            switch (type)
            {
                case NotificationType.PluginStartup:
                    reconnect = true;
                    Refresh();
                    break;
                case NotificationType.TrackChanged:
                case NotificationType.PlayStateChanged:
                    Refresh();
                    break;
            }
        }

        // Debounces MusicBee's event bursts, then keeps polling every 5 s to catch seeks (MusicBee sends no event).
        private void Refresh()
        {
            dirty = true;
            timer?.Change(250, 5000);
        }

        private void Tick()
        {
            try
            {
                // All Discord work runs here on the timer thread, so MusicBee's UI thread never waits on sync.
                lock (sync)
                {
                    if (reconnect)
                    {
                        reconnect = false;
                        discord?.Dispose();
                        // The client retries until Discord is running and re-sends the last presence on reconnect.
                        discord = new DiscordRpcClient(settings.AppId);
                        discord.Initialize();
                    }

                    if (dirty || Seeked())
                    {
                        dirty = false;
                        UpdatePresence();
                    }
                }
            }
            catch (Exception ex)
            {
                // an exception escaping a timer thread would crash MusicBee
                mb.MB_Trace(PluginName + ": " + ex);
            }
        }
    }
}
