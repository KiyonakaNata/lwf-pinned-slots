[日本語](README.md)

# LWF Pinned Slots

Shows what belongs in each fixed hotbar slot and swaps them by drag-and-drop in **Lazy Witch's Factory**

![LWF Pinned Slots](img/icon.png)

**[Download the latest release](https://github.com/KiyonakaNata/lwf-pinned-slots/releases/latest)** / **[Thunderstore](https://thunderstore.io/c/lazy-witchs-factory/p/KiyonakaNata/LwfPinnedSlots/)** (easy install with a mod manager)

> **Since 2.0** (game ver0.31 or later)
> - The game keeps the positions (Settings > General > Inventory Hotbar Sorting > **Fixed Positions**)
> - This mod works only in "Fixed Positions". It adds the two things below
> - 1.x misaligns the icons with the keys on ver0.31. Update to 2.0

---

## Features

### Empty slots

![Empty slots](img/pin-keep.webp)

- A dimmed icon of the item and `0`
- `1` at one item

### Swap

- Drag a slot onto another slot → the fixed positions swap
- Dropping in "Pack Left" switches to Fixed Positions with that order

### From 1.x

- Slots pinned in the 1.x config are copied into the game's fixed positions on first start (not if you already changed the game's sorting)

---

## Install (manual)

1. Install **BepInEx 5** — [releases](https://github.com/BepInEx/BepInEx/releases)
   - Download `BepInEx_win_x64_5.4.x.zip`
   - Extract it into the game folder (next to `LazyWitchsFactory.exe`)

     > **Where is the game folder?** (Steam)
     > Right-click the game in your library → Manage → Browse local files

2. Run the game once and quit, so that `BepInEx/plugins` is created
3. Put `LwfPinnedSlots.dll` from this mod's zip into **`BepInEx/plugins/`**
4. Start the game and set Settings > General > Inventory Hotbar Sorting > Sorting Method to **Fixed Positions**

## Uninstall

**This mod only**

- `BepInEx/plugins/LwfPinnedSlots.dll`
- Also delete `BepInEx/config/kiyonakanata.lwfpinnedslots.cfg` to remove settings

**BepInEx entirely** (stops all other mods too)

- The `BepInEx` folder
- `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` in the game folder

---

## Settings

`BepInEx/config/kiyonakanata.lwfpinnedslots.cfg` (created after running the game once)

The slot order is a game setting, not in this file

**[1. General]**

| Entry | Default | Values |
|---|---|---|
| Enabled | `true` | |

**[3. View]**

| Entry | Default | Values |
|---|---|---|
| Show 0 and 1 on pinned slots | `true` | |
| Empty pinned slot icon brightness (%) | `35` | 0–100 |

---

## Requirements

| | |
|---|---|
| Lazy Witch's Factory | Tested on **ver 0.31.1** (0.31.0 or later) |
| BepInEx | Tested on **5.4.23.5** (any 5.4.x should work) |

If a game update breaks this mod, that is the end of its life — remove it.

## Troubleshooting

Check `BepInEx/LogOutput.log` first

| Symptom | State |
|---|---|
| No `[boot] LWF Pinned Slots ...` line | **Not loaded** — check where the DLL is |
| No dimmed icons | The game's sorting is **Pack Left**. Switch to Fixed Positions |

**Bug reports** should include

- A screenshot
- `BepInEx/LogOutput.log`

---

## Disclaimer

- **Unofficial mod** — not supported by the developer
- Any issues, crashes, or save corruption while modded are at your own risk
- Made in accordance with the [official modding policy](https://store.steampowered.com/news/app/3971650/view/699897618302503133)

Source code is MIT licensed (screenshots in `img/` are captures of the game; rights belong to the developer)
