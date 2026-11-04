// 固定位置の見える化。在庫 0 の枠にその品目の絵を薄く出して「0」、1 個のときは「1」を出す。
//
// 本体（InventoryManager の SyncHotbar）は枠の絵と数字を「品目の絵・2 個以上なら数字」で描き、
// 変わった枠だけ描き直す。0 個の枠は "None" の絵（空）で数字も無いので、どの枠がどの品目か分からない。
// 本体が描いたあと（Hotbar.OnChanged・OnInventorySortChanged。本体が先に購読しているので
// こちらが後）に、固定位置モードのときだけ上書きする。
//
// 触るのは CellComponents の絵・色・文字だけ。DB にも本体の設定にも触らない（設定を書くのは SlotOrder）。
// 薄くした枠は覚えておき、戻すときは本体と同じ手順（None の絵・空文字・白）で戻す。
// 本体は「変わった枠だけ」描くので、こちらが汚した枠は自分で元に戻さないと残る。
using System;
using System.Collections.Generic;
using Items;
using Items.Inventory;
using R3;
using UI.SelectableWindow.Cell;
using UnityEngine;
using Utility.SaveData;

namespace LwfPinnedSlots
{
    internal static class SlotView
    {
        private const string NoneId = "None";
        // 未実装の支援者（ベルゼブブ）の触媒。本体の既定順に入っているが手に入らないので薄い絵も出さない
        private const string CaretakerId = "Summon-Caretaker";

        private static readonly HashSet<CellComponents> _ghosted = new HashSet<CellComponents>();
        private static IDisposable _changed;
        private static IDisposable _sortChanged;

        /// <summary>所持品欄ができたときに呼ぶ。本体の描き直しを購読して、後ろから描き足す。</summary>
        internal static void Attach(InventoryManager inv)
        {
            Detach();
            if (inv == null || inv.Hotbar == null) { return; }
            _changed = inv.Hotbar.OnChanged.Subscribe(delegate(Unit _) { RefreshAll(); });
            _sortChanged = LwfSaveDataAccessor.OnInventorySortChanged.Subscribe(delegate(Unit _) { RefreshAll(); });
            RefreshAll();
        }

        internal static void Detach()
        {
            if (_changed != null) { _changed.Dispose(); _changed = null; }
            if (_sortChanged != null) { _sortChanged.Dispose(); _sortChanged = null; }
            _ghosted.Clear();
            SlotMouse.DetachAll();
        }

        internal static void RefreshAll()
        {
            InventoryManager inv = InventoryManager.playerInventory;
            if (inv == null || inv.GetWindow() == null || inv.Hotbar == null) { return; }
            try
            {
                List<CellComponents> cells = inv.GetWindow().GetCellComponentsList();
                if (cells == null) { return; }
                bool fixedMode = LwfSaveDataAccessor.GetInventorySortMode() == InventorySortMode.Fixed;
                string[] order = InventorySortOrder.Normalize(LwfSaveDataAccessor.GetInventorySortOrder());
                bool show = PinnedSlotsPlugin.Enabled.Value && PinnedSlotsPlugin.ShowCounts.Value && fixedMode;
                float a = Mathf.Clamp(PinnedSlotsPlugin.GhostBrightness.Value, 0, 100) / 100f;
                for (int i = 0; i < cells.Count; i++)
                {
                    CellComponents cell = cells[i];
                    if (cell == null) { continue; }
                    SlotMouse.Ensure(cell, i);
                    string shown = inv.Hotbar.ItemID(i);
                    int count = inv.Hotbar.ItemCount(i);
                    bool empty = count <= 0 || shown == NoneId;
                    string owner = (fixedMode && i < order.Length) ? order[i] : null;

                    if (show && owner != null && empty && owner != CaretakerId)
                    {
                        Sprite sprite = ItemParamGetter.GetSprite(owner);
                        if (sprite != null) { cell.SetImageSprite(sprite); }
                        cell.SetImageColor(new Color(1f, 1f, 1f, a));
                        cell.SetText("0");
                        _ghosted.Add(cell);
                        continue;
                    }
                    if (_ghosted.Remove(cell))
                    {
                        cell.SetImageColor(Color.white);
                        if (empty)
                        {
                            cell.SetImageSprite(ItemParamGetter.GetSprite(NoneId));
                            cell.SetText("");
                        }
                    }
                    // 杖は常に 1 本なので数字を出さない
                    if (!empty && count == 1)
                    {
                        cell.SetText(show && owner != null && shown != "Wand" ? "1" : "");
                    }
                }
            }
            catch (Exception e)
            {
                PinnedSlotsPlugin.Log.LogError("[view] " + e);
            }
        }
    }

    /// <summary>固定位置の順の書き換え。本体の設定（LwfSaveDataAccessor）を書くだけで、描き直しは本体に任せる。</summary>
    internal static class SlotOrder
    {
        private const string NoneId = "None";

        /// <summary>表示枠 a と b の品目を入れ替える。左詰め中なら、いま見えている順を固定位置にして切り替える。</summary>
        internal static void Swap(int a, int b)
        {
            InventoryManager inv = InventoryManager.playerInventory;
            if (inv == null || inv.Hotbar == null || a == b) { return; }
            List<string> order;
            bool wasAuto = LwfSaveDataAccessor.GetInventorySortMode() != InventorySortMode.Fixed;
            if (wasAuto)
            {
                List<string> seen = new List<string>();
                for (int i = 0; i < inv.Hotbar.Count; i++)
                {
                    string id = inv.Hotbar.ItemID(i);
                    if (id != NoneId && inv.Hotbar.ItemCount(i) > 0 && !seen.Contains(id)) { seen.Add(id); }
                }
                order = new List<string>(InventorySortOrder.Normalize(seen));
            }
            else
            {
                order = new List<string>(InventorySortOrder.Normalize(LwfSaveDataAccessor.GetInventorySortOrder()));
            }
            if (a < 0 || b < 0 || a >= order.Count || b >= order.Count) { return; }
            string t = order[a];
            order[a] = order[b];
            order[b] = t;
            LwfSaveDataAccessor.SetInventorySort(InventorySortMode.Fixed, order);
            if (Sounds.UISoundPlayer.Instance != null) { Sounds.UISoundPlayer.Instance.PlayRotateSE(); }
            PinnedSlotsPlugin.Log.LogInfo("[edit] swap slot " + (a + 1) + " <-> " + (b + 1)
                + " (" + order[b] + " <-> " + order[a] + ")" + (wasAuto ? " and switched to fixed positions" : ""));
        }
    }
}
