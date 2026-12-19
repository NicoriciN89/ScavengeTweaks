# Scavenge Tweaks

A MelonLoader mod for The Long Dark that lets you choose how long it takes to break down furniture, crates, branches and everything else that can be broken down.

[Nexus Mods page](https://www.nexusmods.com/thelongdark/mods/87)

## Settings

Options → Mod Settings → Scavenge Tweaks

![Settings with separate groups](images/settings.png)

- **All objects**: 0-200% of the vanilla time (50% by default, twice as fast). Big things still take longer than small ones. At 0% everything takes about a minute.
- **Set each group separately** (off by default): replaces that slider with one for each group.

| Group | What is in it | Vanilla time |
|---|---|---|
| Crates and boxes | Wooden crates, cardboard boxes, barrels | 12 min - 1.5 h |
| Boards and pallets | Planks, pallets, pallet piles | 12 min - 4 h |
| Furniture | Chairs, tables, shelves, benches, workbenches, other wooden things | 10 min - 6.25 h |
| Metal objects | Metal shelves, lockers, chairs, lamps, hand trucks, buckets, pans | 15 min - 3 h |
| Curtains and cloth | Curtains, towels, pillows, old bedrolls | 6 - 45 min |
| Branches and bushes | Fallen limbs, branches, dead bushes | 10 min - 2 h |

Vanilla times are without a tool bonus: a hatchet and other tools shorten them as usual. Changes apply the next time you open the breakdown screen.

Moving corpses and removing decorations is not changed.

The menu follows the game's language; all languages of the game are supported.

## Requirements
- The Long Dark (checked on 2.61)
- [MelonLoader](https://melonwiki.xyz/) 0.7+
- Optional: [ModSettings](https://github.com/DigitalzombieTLD/ModSettings) 2.2+ for the in-game menu. Without it, edit `Mods/ScavengeTweaks.json` (made on the first start) and restart the game.

## Install
Extract the zip into the game folder, so that `ScavengeTweaks.dll` ends up in `Mods`.

## Build from source
Install MelonLoader and ModSettings into the game and start it once, then:

```
dotnet build -c Release -p:GameDir="path to The Long Dark"
```

The DLL is copied to the game's `Mods` folder. `.\pack-release.ps1` makes the release zip in `dist`.

## License
MIT
