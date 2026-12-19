using HarmonyLib;
using Il2Cpp;
using System;
using UnityEngine;

namespace ScavengeTweaks
{
    // The object carries the new time only while its breakdown screen is open.
    [HarmonyPatch(typeof(Panel_BreakDown), nameof(Panel_BreakDown.Enable))]
    internal static class BreakDownPatch
    {
        private static BreakDown _open;
        private static float _vanillaHours;

        private static void Postfix(Panel_BreakDown __instance, bool enable)
        {
            if (_open != null)
                _open.m_TimeCostHours = _vanillaHours;
            _open = null;

            BreakDown target = __instance.m_BreakDown;
            // Zero: there is nothing to break down, the object can only be removed when decorating.
            if (!enable || target == null || target.m_CorpseRemoval || target.m_TimeCostHours <= 0f)
                return;
            _open = target;
            _vanillaHours = target.m_TimeCostHours;
            target.m_TimeCostHours = Config.Current.GetHours(GetGroup(target), _vanillaHours);
        }

        /// <summary>Sorts by the name shown to the player, then by what the object gives.</summary>
        internal static Group GetGroup(BreakDown target)
        {
            string id = target.m_LocalizedDisplayName?.m_LocalizationID ?? "";
            if (Has(id, "Branch") || Has(id, "DeadBush")) return Group.Branches;
            if (Has(id, "Crate") || Has(id, "CardboardBox") || Has(id, "Barrel")) return Group.Boxes;
            if (Has(id, "Plank") || Has(id, "Pallet")) return Group.Boards;

            bool metal = false, cloth = false;
            if (target.m_YieldObject != null)
                foreach (GameObject item in target.m_YieldObject)
                {
                    if (item == null) continue;
                    if (Has(item.name, "Wood") || Has(item.name, "Vice")) return Group.Furniture; // a vice comes from a workbench
                    metal |= Has(item.name, "ScrapMetal");
                    cloth |= Has(item.name, "Cloth");
                }
            return metal ? Group.Metal : cloth ? Group.Cloth : Group.Furniture;
        }

        private static bool Has(string text, string part) => text.Contains(part, StringComparison.OrdinalIgnoreCase);
    }
}
