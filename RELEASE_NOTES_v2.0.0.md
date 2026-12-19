## Changed
- The 37 separate sliders are gone. One slider now sets the time for everything, in percent of the vanilla time (0-200%, 50% by default)
- If you want more control, turn on "Set each group separately" for six sliders: crates and boxes, boards and pallets, furniture, metal objects, curtains and cloth, branches and bushes
- The mod now covers everything in the game that can be broken down, including branches, bushes, curtains and metal chairs. Before, it only knew 37 objects

## Fixed
- The "vanilla" times in the old version were wrong for many objects, for example 1.5 h instead of 4 h for a small pile of pallets. Percentages use the game's own times
- The mod did not load without ModSettings. Now it is optional: without it there is no menu, and the settings are read from `Mods/ScavengeTweaks.json`

## Updating
Times from version 1.x cannot be carried over. After the update everything is at 50%, so set your percent once.

## Requires
- The Long Dark (checked on 2.61)
- [MelonLoader](https://melonwiki.xyz/) 0.7+
- Optional: [ModSettings](https://github.com/DigitalzombieTLD/ModSettings) 2.2+ for the in-game menu
