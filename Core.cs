using MelonLoader;
using System;
using System.Runtime.CompilerServices;

[assembly: MelonInfo(typeof(ScavengeTweaks.Core), "Scavenge Tweaks", ScavengeTweaks.Core.Version, "NnicolaeN")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonColor(255, 200, 150, 80)]
[assembly: MelonOptionalDependencies("ModSettings")]

namespace ScavengeTweaks
{
    public sealed class Core : MelonMod
    {
        public const string Version = "2.0.0";
        internal static MelonLogger.Instance Log;
        private static bool _menu;

        public override void OnInitializeMelon()
        {
            Log = LoggerInstance;
            // ModSettings is optional: without it these calls fail as their types cannot be loaded.
            try
            {
                RegisterMenu();
                _menu = true;
            }
            catch (Exception ex) when (ex is System.IO.FileNotFoundException or TypeLoadException)
            {
                Log.Warning("ModSettings is not installed, so there is no settings menu. Settings are read from Mods/ScavengeTweaks.json.");
                Config.LoadFile();
            }
            Log.Msg($"Scavenge Tweaks v{Version} loaded. Breakdown time: {Config.Current.Describe()}");
        }

        public override void OnUpdate()
        {
            if (_menu)
                UpdateMenu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void RegisterMenu() => ModMenu.Register();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void UpdateMenu() => ModMenu.Instance.UpdateFields();
    }
}
