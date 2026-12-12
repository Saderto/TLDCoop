namespace SmokesByEMPEROR;

internal static class CollectionsViewport
{
    const int VisibleRows = 8;
    static IntPtr panel, firstSlot;
    static readonly Vector3[] anchors = new Vector3[VisibleRows];
    static int offset, lastSelection;
    static bool warnedLayout;

    static Panel_Log? ActiveList()
    {
        var log = InterfaceManager.GetPanel<Panel_Log>();
        if (log == null || !log.gameObject.activeInHierarchy) return null;
        var root = log.m_CollectionsSubSectionObject;
        var rows = log.m_CollectionList;
        if (root == null || !root.activeInHierarchy || rows == null || rows.Count <= VisibleRows) return null;
        var title = log.m_CollectionsNameLabel;
        if (!log.IsInCollectionsSelectScreen() && (title == null || !title.gameObject.activeInHierarchy)) return null;
        return log;
    }

    static GameObject? Slot(Panel_Log log, int index)
    {
        var rows = log.m_CollectionList;
        var row = rows[index];
        if (row == null) return null;
        var scroll = log.m_CollectionsScrollList;
        var slots = scroll == null ? null : scroll.m_ScrollObjects;
        if (slots != null && slots.Count == rows.Count)
        {
            var slot = slots[index];
            if (slot != null && (slot.Pointer == row.gameObject.Pointer || row.transform.IsChildOf(slot.transform)))
                return slot;
        }
        return row.gameObject;
    }

    static bool Capture(Panel_Log log)
    {
        var first = Slot(log, 0);
        var second = Slot(log, 1);
        if (first == null || second == null || first.Pointer == second.Pointer) return false;
        if (panel == log.Pointer && firstSlot == first.Pointer) return true;

        var y = first.transform.position.y;
        var gap = second.transform.position.y - y;
        if (Mathf.Abs(gap) < .00001f)
        {
            var third = Slot(log, 2);
            if (third != null) gap = (third.transform.position.y - y) / 2f;
        }
        if (Mathf.Abs(gap) < .00001f)
        {
            if (!warnedLayout)
            {
                warnedLayout = true;
                Safe.Info("Collections scroll: native row positions coincide; using the game's ScrollList.");
            }
            return false;
        }
        for (int i = 0; i < VisibleRows; i++)
        {
            var anchor = Slot(log, i);
            if (anchor == null) return false;
            anchors[i] = anchor.transform.position;
        }
        panel = log.Pointer;
        firstSlot = first.Pointer;
        offset = 0;
        lastSelection = log.m_CollectionListSelectedIndex;
        warnedLayout = false;
        Safe.Info($"Collections scroll: {log.m_CollectionList.Count} entries, {VisibleRows} native positions.");
        return true;
    }

    internal static void ReadInput()
    {
        try
        {
            var log = ActiveList();
            if (log == null) return;
            float wheel = Input.mouseScrollDelta.y;
            int direction = Input.GetKeyDown(KeyCode.PageDown) || wheel < 0f ? 1
                : Input.GetKeyDown(KeyCode.PageUp) || wheel > 0f ? -1 : 0;
            if (direction == 0) return;
            int last = log.m_CollectionList.Count - VisibleRows;
            if (!Capture(log))
            {
                var list = log.m_CollectionsScrollList;
                if (list != null)
                {
                    var index = Mathf.Clamp(list.GetTweenTargetIndex() + direction, 0, last);
                    list.SetTargetIndex(index, false);
                    Safe.Info($"Collections scroll: native window starts at row {index + 1}.");
                }
                return;
            }

            int next = Mathf.Clamp(offset + direction, 0, last);
            if (next == offset) return;
            offset = next;
            int indexInWindow = Mathf.Clamp(log.m_CollectionListSelectedIndex, offset, offset + VisibleRows - 1);
            if (indexInWindow != log.m_CollectionListSelectedIndex)
            {
                log.m_CollectionListSelectedIndex = indexInWindow;
                lastSelection = indexInWindow;
                log.UpdateCollectionListItemsColor();
            }
            Position(log);
            Safe.Info($"Collections scroll: showing rows {offset + 1}–{offset + VisibleRows}.");
            var rows = log.m_CollectionList;
            for (int i = offset; i < offset + VisibleRows; i++)
            {
                var row = rows[i];
                if (!IsCustom(row)) continue;
                var label = row.m_CollectionNameLabel;
                Safe.Info($"Collections scroll: {row.m_ItemInfo.m_NameLocID} at slot {i - offset + 1}, active {row.gameObject.activeInHierarchy}, label {(label != null ? label.alpha : -1f):0.00}.");
            }
        }
        catch (Exception e) { Safe.Log("Collections scroll input", e); }
    }

    internal static void Late()
    {
        try
        {
            var log = ActiveList();
            if (log != null && Capture(log)) Position(log);
        }
        catch (Exception e) { Safe.Log("Collections scroll layout", e); }
    }

    static void Position(Panel_Log log)
    {
        var rows = log.m_CollectionList;
        int selected = log.m_CollectionListSelectedIndex;
        if (selected != lastSelection && selected >= 0 && selected < rows.Count)
        {
            if (selected < offset) offset = selected;
            else if (selected >= offset + VisibleRows) offset = selected - VisibleRows + 1;
            lastSelection = selected;
        }
        offset = Mathf.Clamp(offset, 0, rows.Count - VisibleRows);
        for (int i = 0; i < rows.Count; i++)
        {
            var slot = Slot(log, i);
            if (slot == null) continue;
            int line = i - offset;
            bool visible = line >= 0 && line < VisibleRows;
            if (slot.activeSelf != visible) slot.SetActive(visible);
            if (!visible) continue;
            var row = rows[i];
            if (!row.gameObject.activeSelf) row.gameObject.SetActive(true);
            if (slot.transform.position != anchors[line]) slot.transform.position = anchors[line];
            if (IsCustom(row)) Reveal(row, slot);
        }
    }

    static bool IsCustom(CollectionListItem row)
    {
        if (row == null) return false;
        var info = row.m_ItemInfo;
        if (info == null) return false;
        return info.m_NameLocID == "SMOKES_COLL_LIGHTERS" || info.m_NameLocID == "MATCHBOX_COLL";
    }

    static void Reveal(CollectionListItem row, GameObject slot)
    {
        var rootWidget = slot.GetComponent<UIWidget>();
        if (rootWidget != null && rootWidget.alpha < .01f) rootWidget.alpha = 1f;
        var fade = row.m_FadeOnDeselectWidget;
        if (fade != null && fade.alpha < .01f) fade.alpha = .6f;
        var name = row.m_CollectionNameLabel;
        if (name != null && name.alpha < .01f) name.alpha = 1f;
        var count = row.m_CompletionLabel;
        if (count != null && count.alpha < .01f) count.alpha = 1f;
    }
}
