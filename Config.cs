using MelonLoader.Utils;
using System;
using System.IO;
using System.Text.Json;

namespace ScavengeTweaks
{
    internal enum Group { Boxes, Boards, Furniture, Metal, Cloth, Branches }

    /// <summary>
    /// The settings in effect, in percent of the vanilla time. Does not depend on ModSettings, which is optional.
    /// Field names are the keys of the player's ScavengeTweaks.json: renaming one resets that setting.
    /// </summary>
    public sealed class Config
    {
        internal static readonly Config Defaults = new();
        internal static Config Current = new();

        public float allPercent = 50f;
        public bool separateGroups = false;
        public float boxesPercent = 50f;
        public float boardsPercent = 50f;
        public float furniturePercent = 50f;
        public float metalPercent = 50f;
        public float clothPercent = 50f;
        public float branchesPercent = 50f;

        private const float MinHours = 1f / 60f;

        internal float GetHours(Group group, float vanillaHours)
        {
            float percent = !separateGroups ? allPercent : group switch
            {
                Group.Boxes    => boxesPercent,
                Group.Boards   => boardsPercent,
                Group.Metal    => metalPercent,
                Group.Cloth    => clothPercent,
                Group.Branches => branchesPercent,
                _              => furniturePercent,
            };
            return Math.Max(vanillaHours * percent / 100f, MinHours);
        }

        internal string Describe() => separateGroups
            ? $"boxes {boxesPercent:0}%, boards {boardsPercent:0}%, furniture {furniturePercent:0}%, metal {metalPercent:0}%, "
                + $"cloth {clothPercent:0}%, branches {branchesPercent:0}% of vanilla"
            : $"{allPercent:0}% of vanilla";

        /// <summary>Reads the file that ModSettings would use, or creates it, so it can be edited by hand.</summary>
        internal static void LoadFile()
        {
            string path = Path.Combine(MelonEnvironment.ModsDirectory, "ScavengeTweaks.json");
            var options = new JsonSerializerOptions { IncludeFields = true, WriteIndented = true };
            try
            {
                string text = File.Exists(path) ? File.ReadAllText(path) : "";
                if (text.Contains(nameof(allPercent)))
                    Current = JsonSerializer.Deserialize<Config>(text, options) ?? new();
                else // no file yet, or one from version 1.x with other settings
                    File.WriteAllText(path, JsonSerializer.Serialize(Current, options));
            }
            catch (Exception ex)
            {
                Core.Log.Warning($"Could not read {path}, using the defaults: {ex.Message}");
            }
        }
    }
}
