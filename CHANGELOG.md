# Changelog

## 2.0.1 — 2026-12-25

- Added support for Beelzebub (game v0.34)

## 2.0.0 — 2026-11-04

- Rebuilt for game v0.31.0, which added its own hotbar sorting (Settings > General > Inventory Hotbar Sorting > Fixed Positions). The game now keeps the positions
- Fixes 1.0.2 on v0.31.0: the hotbar icons did not match the shortcut keys and the selected slot
- Added: a dimmed icon and `0` (or `1`) on empty fixed slots
- Added: drag a slot onto another slot to swap the fixed positions. Dropping in "Pack Left" mode switches to "Fixed Positions" with the order you see
- Removed: R-Click pin/unpin and the pin marker (every slot is fixed in that mode)
- On first start, slots pinned in the 1.x config are copied into the game's fixed positions, then removed from the config

## 1.0.2 — 2026-10-21

- Tested on game v0.29.3
- Fixed: summonables received from Orders, Request Signs and the Public Telephone stayed in empty pinned slots
- Fixed: when an item moved to another slot, the slot it first landed in also bounced

## 1.0.1 — 2026-10-08

- Checked on game v0.29.1 (1.0.0 also works)
- If a future game update breaks the mod, the mod turns itself off instead of stopping the game from starting

## 1.0.0 — 2026-09-14

- Pins the position of icons in the inventory
- R-Click a slot to pin or unpin
- Drag and drop to swap slots, pins included
- Marker on pinned slots, `0` shown at zero stock
