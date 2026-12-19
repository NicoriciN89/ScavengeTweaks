using ModSettings;
using System.Reflection;

namespace ScavengeTweaks
{
    // Everything that needs ModSettings is in this file. Core only touches it when ModSettings is installed.
    internal static class ModMenu
    {
        internal static ScavengeSettings Instance;

        internal static void Register()
        {
            Instance = new ScavengeSettings();
            Instance.AddToModSettings("Scavenge Tweaks", MenuType.Both);
            Instance.UpdateFields();
            Instance.Publish();
        }
    }

    // Same fields as Config, see Publish().
    internal class ScavengeSettings : JsonModSettings
    {
        [Section("ST.SECTION", Localize = true)]

        [Name("ST.ALL", Localize = true)]
        [Description("ST.DESC_ALL", Localize = true)]
        [Slider(0f, 200f, 41, NumberFormat = "{0:0}%")]
        public float allPercent = Config.Defaults.allPercent;

        [Name("ST.SEPARATE", Localize = true)]
        [Description("ST.DESC_SEPARATE", Localize = true)]
        public bool separateGroups = Config.Defaults.separateGroups;

        [Name("ST.BOXES", Localize = true)]
        [Description("ST.DESC_BOXES", Localize = true)]
        [Slider(0f, 200f, 41, NumberFormat = "{0:0}%")]
        public float boxesPercent = Config.Defaults.boxesPercent;

        [Name("ST.BOARDS", Localize = true)]
        [Description("ST.DESC_BOARDS", Localize = true)]
        [Slider(0f, 200f, 41, NumberFormat = "{0:0}%")]
        public float boardsPercent = Config.Defaults.boardsPercent;

        [Name("ST.FURNITURE", Localize = true)]
        [Description("ST.DESC_FURNITURE", Localize = true)]
        [Slider(0f, 200f, 41, NumberFormat = "{0:0}%")]
        public float furniturePercent = Config.Defaults.furniturePercent;

        [Name("ST.METAL", Localize = true)]
        [Description("ST.DESC_METAL", Localize = true)]
        [Slider(0f, 200f, 41, NumberFormat = "{0:0}%")]
        public float metalPercent = Config.Defaults.metalPercent;

        [Name("ST.CLOTH", Localize = true)]
        [Description("ST.DESC_CLOTH", Localize = true)]
        [Slider(0f, 200f, 41, NumberFormat = "{0:0}%")]
        public float clothPercent = Config.Defaults.clothPercent;

        [Name("ST.BRANCHES", Localize = true)]
        [Description("ST.DESC_BRANCHES", Localize = true)]
        [Slider(0f, 200f, 41, NumberFormat = "{0:0}%")]
        public float branchesPercent = Config.Defaults.branchesPercent;

        private bool? _shown;

        // Sliders are only shown while they count. Called every frame: ModSettings does not
        // report when it resets unconfirmed values as the menu is closed.
        internal void UpdateFields()
        {
            if (separateGroups == _shown)
                return;
            _shown = separateGroups;
            SetFieldVisible(nameof(allPercent), !separateGroups);
            SetFieldVisible(nameof(boxesPercent), separateGroups);
            SetFieldVisible(nameof(boardsPercent), separateGroups);
            SetFieldVisible(nameof(furniturePercent), separateGroups);
            SetFieldVisible(nameof(metalPercent), separateGroups);
            SetFieldVisible(nameof(clothPercent), separateGroups);
            SetFieldVisible(nameof(branchesPercent), separateGroups);
        }

        protected override void OnConfirm()
        {
            base.OnConfirm();
            Publish();
            Core.Log.Msg($"Settings saved. Breakdown time: {Config.Current.Describe()}");
        }

        /// <summary>Puts the confirmed values into effect.</summary>
        internal void Publish()
        {
            var config = new Config();
            foreach (FieldInfo field in typeof(Config).GetFields(BindingFlags.Public | BindingFlags.Instance))
                field.SetValue(config, GetType().GetField(field.Name).GetValue(this));
            Config.Current = config;
        }
    }
}
