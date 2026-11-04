// マウスでの枠の操作。
//
//   ドラッグ＆ドロップ : 落とした枠と固定位置を入れ替える（SlotOrder.Swap）
//
// 枠の Button が付いている GameObject に SlotCellHandle（MonoBehaviour）を足して、
// Unity UI のポインタイベント（IDrag… / IDropHandler）で受ける。
// 同じ GameObject の Button はクリックしか拾わないので、本体の「枠を選ぶ」はそのまま生きる。
// 本体のキー設定には依存しない。
//
// ドラッグ中は絵の写しをカーソルに付けて出す（raycastTarget を切って、落とし先の判定を邪魔しない）。
//
// F6（ScriptEngine）で読み直すと古い型の部品が残るので、DetachAll で全部外す。

using System.Collections.Generic;
using Items;
using Items.Inventory;
using UI.SelectableWindow.Cell;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utility.SaveData;

namespace LwfPinnedSlots
{
    internal static class SlotMouse
    {
        /// <summary>枠に部品を付ける（何度呼んでも 1 つ）。</summary>
        internal static void Ensure(CellComponents cell, int index)
        {
            GameObject host = HostOf(cell);
            if (host == null) { return; }
            SlotCellHandle handle = host.GetComponent<SlotCellHandle>();
            if (handle == null) { handle = host.AddComponent<SlotCellHandle>(); }
            handle.Index = index;
            handle.Cell = cell;
        }

        internal static void DetachAll()
        {
            SlotCellHandle.DestroyGhost();
            InventoryManager inv = InventoryManager.playerInventory;
            if (inv == null || inv.GetWindow() == null) { return; }
            List<CellComponents> cells = inv.GetWindow().GetCellComponentsList();
            if (cells == null) { return; }
            foreach (CellComponents cell in cells)
            {
                if (cell == null) { continue; }
                GameObject host = HostOf(cell);
                if (host == null) { continue; }
                SlotCellHandle h = host.GetComponent<SlotCellHandle>();
                if (h != null) { Object.Destroy(h); }
            }
        }

        private static GameObject HostOf(CellComponents cell)
        {
            Button b = cell.GetButton();
            if (b != null) { return b.gameObject; }
            return cell.GetGameObject();
        }
    }

    /// <summary>枠 1 つ分のポインタ処理。</summary>
    internal sealed class SlotCellHandle : MonoBehaviour,
        IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    {
        private const string GhostName = "LwfPinnedSlots.Ghost";
        private const string NoneId = "None";
        private static GameObject _ghost;

        internal int Index;
        internal CellComponents Cell;

        public void OnBeginDrag(PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left || !PinnedSlotsPlugin.Enabled.Value) { return; }
            InventoryManager inv = InventoryManager.playerInventory;
            if (inv == null || inv.Hotbar == null) { return; }
            string shown = inv.Hotbar.ItemID(Index);
            bool has = inv.Hotbar.ItemCount(Index) > 0 && shown != NoneId;
            string owner = null;
            if (LwfSaveDataAccessor.GetInventorySortMode() == InventorySortMode.Fixed)
            {
                string[] order = InventorySortOrder.Normalize(LwfSaveDataAccessor.GetInventorySortOrder());
                if (Index < order.Length) { owner = order[Index]; }
            }
            // 何も無く固定位置でもない枠は掴めない
            if (!has && owner == null) { return; }
            MakeGhost(ItemParamGetter.GetSprite(has ? shown : owner), e);
        }

        public void OnDrag(PointerEventData e)
        {
            MoveGhost(e);
        }

        public void OnEndDrag(PointerEventData e)
        {
            DestroyGhost();
        }

        public void OnDrop(PointerEventData e)
        {
            if (!PinnedSlotsPlugin.Enabled.Value || e.pointerDrag == null) { return; }
            SlotCellHandle src = e.pointerDrag.GetComponent<SlotCellHandle>();
            if (src == null || src == this || src.Index == Index) { return; }
            SlotOrder.Swap(src.Index, Index);
        }

        private void MakeGhost(Sprite sprite, PointerEventData e)
        {
            DestroyGhost();
            Image icon = Cell != null ? Cell.GetImage() : null;
            Canvas canvas = GetComponentInParent<Canvas>();
            if (icon == null || canvas == null) { return; }
            canvas = canvas.rootCanvas;

            _ghost = new GameObject(GhostName, typeof(RectTransform), typeof(Image));
            _ghost.transform.SetParent(canvas.transform, false);
            _ghost.transform.SetAsLastSibling();
            Image img = _ghost.GetComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            img.color = new Color(1f, 1f, 1f, 0.8f);
            RectTransform rt = _ghost.GetComponent<RectTransform>();
            rt.sizeDelta = icon.rectTransform.rect.size;
            MoveGhost(e);
        }

        private static void MoveGhost(PointerEventData e)
        {
            if (_ghost == null) { return; }
            RectTransform rt = _ghost.GetComponent<RectTransform>();
            Canvas canvas = _ghost.GetComponentInParent<Canvas>();
            if (canvas == null) { return; }
            Vector3 world;
            Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    canvas.transform as RectTransform, e.position, cam, out world))
            {
                rt.position = world;
            }
        }

        internal static void DestroyGhost()
        {
            if (_ghost != null) { Object.Destroy(_ghost); _ghost = null; }
        }

        private void OnDisable()
        {
            DestroyGhost();
        }
    }
}
