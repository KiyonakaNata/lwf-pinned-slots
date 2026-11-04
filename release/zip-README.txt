LWF Pinned Slots
Lazy Witch's Factory の所持品欄の固定位置を見やすく、ドラッグで入れ替える MOD
Shows what belongs in each fixed hotbar slot of Lazy Witch's Factory and swaps them by drag-and-drop

ver0.31 以降。本体の設定 → 一般 → 所持品ホットバー整列 が「固定位置」のときだけ働く
Game ver0.31 or later. Works only in Settings > General > Inventory Hotbar Sorting > "Fixed Positions"

────────────────────────────────
入れかた
────────────────────────────────

1. BepInEx 5 を落として、ゲームのフォルダ
   （LazyWitchsFactory.exe と同じ場所）へ展開する

     https://github.com/BepInEx/BepInEx/releases
     BepInEx_win_x64_5.4.x.zip

2. 一度ゲームを起動して終了すると、BepInEx/plugins などが作られる

3. LwfPinnedSlots.dll を BepInEx/plugins/ に入れる

4. ゲームを起動し、設定 → 一般 → 所持品ホットバー整列 → 整列方法 を「固定位置」にする

MOD管理ソフトを使うなら Thunderstore から

     https://thunderstore.io/c/lazy-witchs-factory/p/KiyonakaNata/LwfPinnedSlots/

────────────────────────────────
使いかた
────────────────────────────────

在庫 0 の枠 → その品目の薄いアイコンと「0」（1 個なら「1」）
枠をドラッグして別の枠へ → 固定位置を入れ替え

────────────────────────────────
消しかた
────────────────────────────────

BepInEx/plugins/LwfPinnedSlots.dll を消す
設定も消すなら BepInEx/config/kiyonakanata.lwfpinnedslots.cfg

────────────────────────────────

Lazy Witch's Factory ver 0.31.1 / BepInEx 5.4.23.5 で確認
非公式のMOD、公式のサポート対象外

説明と画面は GitHub

     https://github.com/KiyonakaNata/lwf-pinned-slots


────────────────────────────────
English
────────────────────────────────

Install

1. Unpack BepInEx 5 (win x64) into the game folder

     https://github.com/BepInEx/BepInEx/releases

2. Start the game once and quit, so BepInEx/plugins is created

3. Put LwfPinnedSlots.dll into BepInEx/plugins/

4. Start the game and set Settings > General > Inventory Hotbar Sorting to "Fixed Positions"

With a mod manager, install from Thunderstore

     https://thunderstore.io/c/lazy-witchs-factory/p/KiyonakaNata/LwfPinnedSlots/

Use

Empty slot → a dimmed icon of its item and "0" ("1" at one item)
Drag a slot onto another slot → the fixed positions swap

Remove

Delete BepInEx/plugins/LwfPinnedSlots.dll
Delete BepInEx/config/kiyonakanata.lwfpinnedslots.cfg to drop the settings

Tested with Lazy Witch's Factory ver 0.31.1 / BepInEx 5.4.23.5
Unofficial mod, not supported by the developer

     https://github.com/KiyonakaNata/lwf-pinned-slots
