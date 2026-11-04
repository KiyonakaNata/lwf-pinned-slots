// LWF Pinned Slots 2.0
//
// -- 本体の仕様（0.31.0 で変わった）-------------------------------------------
// 画面下の所持品欄（12 枠。キー 1〜9・0・-・=）の整列を本体が実装した。
//   ・設定「所持品ホットバー整列」: 左詰め（InventorySortMode.Auto）／固定位置（Fixed）
//   ・固定位置の並びは LwfSaveDataAccessor.GetInventorySortOrder()（12 品目の順）。設定画面でドラッグして変える
//   ・枠の絵は PlayerHotbarLayout（表示枠 → DB セルの写像）が描く。DB のセル順はもう画面に出ない
// 1.x が DB のセルを並べ替えていた仕事は本体の「固定位置」が引き受けた。
//
// -- 何をするか ---------------------------------------------------------------
// 本体の整列の上に、足りない 2 つだけを足す。
//   ・固定位置で在庫 0 の枠に、その品目の薄い絵と「0」（1 個なら「1」）
//   ・枠をドラッグして別の枠に落とす → 固定位置の順を入れ替える（本体の設定を書く。
//     左詰め中なら、いま見えている順を固定位置の順にして切り替える）
// 本体のメソッドには Harmony を掛けない。所持品欄ができたら（InventoryManager.playerInventory）
// 本体の描き直し（Hotbar.OnChanged・OnInventorySortChanged）を購読して、後ろから描き足すだけ。
// 1.x の cfg [2. Slots] は、初回に本体の固定位置へ写してから消す。
//
// -- 書き方の制約 -------------------------------------------------------------
// C# 5 コンパイラ（csc.exe / .NET Framework 4.0）でビルドするため、
// 文字列補間・?. 演算子・式形式メンバ・out var・nameof は使えない。

using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using Items.Inventory;
using Utility.SaveData;

namespace LwfPinnedSlots
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed class PinnedSlotsPlugin : BaseUnityPlugin
    {
        internal const string PluginGuid = "kiyonakanata.lwfpinnedslots";
        internal const string PluginName = "LWF Pinned Slots";
        internal const string PluginVersion = "2.0.0";

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<bool> ShowCounts;
        internal static ConfigEntry<int> GhostBrightness;

        private InventoryManager _attached;

        // 本体は 0.29.1 から、起動中に例外が出るとゲームごと止まる。MOD だけ止める
        private void Awake()
        {
            Log = Logger;
            try
            {
                Boot();
            }
            catch (Exception e)
            {
                Log.LogWarning("[boot] " + PluginName + " " + PluginVersion
                    + " disabled (the game version may have changed): " + e);
                Config.SettingChanged -= OnSettingChanged;
                enabled = false;
            }
        }

        private void Boot()
        {
            Enabled = Config.Bind("1. General", "Enabled", true, "");
            // 固定位置の空の枠に品目の絵を薄く出して「0」、1 個なら「1」を出す（キー名は 1.x から据え置き）
            ShowCounts = Config.Bind("3. View", "Show 0 and 1 on pinned slots", true, "");
            GhostBrightness = Config.Bind("3. View", "Empty pinned slot icon brightness (%)", 35,
                new ConfigDescription("", new AcceptableValueRange<int>(0, 100)));
            Config.SettingChanged += OnSettingChanged;
            Log.LogInfo("[boot] " + PluginName + " " + PluginVersion
                + " (game " + BaseSystem.BuildDefinition.GetCurrentVersionNumber() + ")");
        }

        // 所持品欄はシフト開始で作られ、終了で消える。できたら購読を付け直す（F6 の読み直しも同じ道）
        private void Update()
        {
            InventoryManager inv = InventoryManager.playerInventory;
            if (object.ReferenceEquals(inv, _attached)) { return; }
            _attached = inv;
            if (inv != null)
            {
                OldSlots.MigrateOnce(Config, inv);
                SlotView.Attach(inv);
            }
        }

        private void OnSettingChanged(object sender, SettingChangedEventArgs e)
        {
            SlotView.RefreshAll();
        }

        private void OnDestroy()
        {
            Config.SettingChanged -= OnSettingChanged;
            SlotView.Detach();
        }
    }

    /// <summary>1.x の cfg [2. Slots]（Slot 1〜11 = 品目ID）を本体の固定位置へ写し、項目を消す。</summary>
    internal static class OldSlots
    {
        private const int OldSlotCount = 11;
        private static bool _done;

        internal static void MigrateOnce(ConfigFile cfg, InventoryManager inv)
        {
            if (_done) { return; }
            _done = true;
            try
            {
                string[] seats = new string[OldSlotCount];
                bool any = false;
                for (int i = 0; i < OldSlotCount; i++)
                {
                    ConfigDefinition def = new ConfigDefinition("2. Slots", "Slot " + (i + 1));
                    ConfigEntry<string> e = cfg.Bind(def, "", new ConfigDescription(""));
                    seats[i] = e.Value == null ? "" : e.Value.Trim();
                    if (seats[i].Length > 0) { any = true; }
                    cfg.Remove(def);
                }
                // 1.x の印の設定も消す（読み込んでいない項目は Remove しても書き戻されるので、一度 Bind してから消す）
                ConfigDefinition size = new ConfigDefinition("3. View", "Pin marker size");
                ConfigDefinition color = new ConfigDefinition("3. View", "Pin marker color");
                cfg.Bind(size, 14, new ConfigDescription(""));
                cfg.Bind(color, "#FFFFFF", new ConfigDescription(""));
                cfg.Remove(size);
                cfg.Remove(color);
                cfg.Save();

                // 本体側がまだ既定（左詰め・既定順）のときだけ写す。設定画面で触っていたら本体を優先
                if (!any) { return; }
                if (LwfSaveDataAccessor.GetInventorySortMode() != InventorySortMode.Auto) { return; }
                string[] defaults = InventorySortOrder.Normalize(null);
                string[] saved = InventorySortOrder.Normalize(LwfSaveDataAccessor.GetInventorySortOrder());
                for (int i = 0; i < defaults.Length; i++)
                {
                    if (i >= saved.Length || saved[i] != defaults[i]) { return; }
                }

                string[] order = new string[defaults.Length];
                List<string> rest = new List<string>(defaults);
                for (int i = 0; i < OldSlotCount && i < order.Length; i++)
                {
                    if (seats[i].Length > 0 && rest.Remove(seats[i])) { order[i] = seats[i]; }
                }
                for (int i = 0; i < order.Length; i++)
                {
                    if (order[i] == null) { order[i] = rest[0]; rest.RemoveAt(0); }
                }
                LwfSaveDataAccessor.SetInventorySort(InventorySortMode.Fixed, order);
                PinnedSlotsPlugin.Log.LogInfo("[migrate] copied 1.x pinned slots into the game's fixed positions: "
                    + string.Join(", ", order));
            }
            catch (Exception e)
            {
                PinnedSlotsPlugin.Log.LogWarning("[migrate] " + e);
            }
        }
    }
}
