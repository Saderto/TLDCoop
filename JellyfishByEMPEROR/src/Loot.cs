using System.Globalization;
using System.Text;

namespace JellyfishByEMPEROR;

/// <summary>One deterministic jar roll per actual first search, not per scene population.</summary>
internal sealed class JarLootGate
{
    readonly HashSet<string> pending = new();
    readonly HashSet<string> finished = new();

    public static bool Roll(string key, bool coast)
    {
        unchecked
        {
            uint h = 2166136261;
            foreach (char c in "JF|jar|" + key) { h ^= c; h *= 16777619; }
            h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
            return h % 100000 < (coast ? 6667u : 2667u);
        }
    }

    public static bool IsRecoveryName(string? name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        var s = new string(name.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
        return s.Contains("lostandfound") || s.Contains("lostfound") || s.Contains("lostgear")
            || s.Contains("lostitem") || s.Contains("recovery") || (s.Contains("забыт") && s.Contains("вещ"))
            || (s.Contains("потерян") && s.Contains("вещ"));
    }

    // No first-search authorization on saved/searched, player-created or recovery containers.
    public void Begin(string key, bool eligible, bool coast)
    {
        if (!eligible) { pending.Remove(key); return; }
        if (finished.Contains(key) || pending.Contains(key)) return;
        if (Roll(key, coast)) pending.Add(key);
        else finished.Add(key);
    }

    // Consume before calling any Unity/game API, including recursive calls through GetItems/AddGear.
    public bool Take(string key)
    {
        if (!pending.Remove(key)) return false;
        return finished.Add(key);
    }

    public void ClearPending() => pending.Clear();
    public void Reset() { pending.Clear(); finished.Clear(); }
}

[HarmonyPatch]
internal static class Loot
{
    static readonly JarLootGate gate = new();
    static string sceneScope = "";
    public static void Reset() { gate.Reset(); sceneScope = ""; }

    static bool Restoring() => SaveGameSystem.IsRestoreInProgress() || SaveGameSystem.IsSceneRestoreInProgress();

    static string Key(Container c)
    {
        var scene = GameManager.m_ActiveScene ?? "";
        var save = SaveGameSystem.GetCurrentSaveName() ?? "";
        int seed = GameManager.m_SceneTransitionData != null ? GameManager.m_SceneTransitionData.m_GameRandomSeed : 0;
        string scope = $"{seed}|{save}|{scene}";
        if (scope != sceneScope) { gate.ClearPending(); sceneScope = scope; }
        var pos = c.transform.position;
        // Stable between co-op peers: scene, seed, location and container hierarchy.
        var parts = new List<string>();
        for (var t = c.transform; t != null; t = t.parent) parts.Add($"{t.name}:{t.GetSiblingIndex()}");
        return $"{seed}|{scene}|{Mathf.RoundToInt(pos.x*100)}|{Mathf.RoundToInt(pos.y*100)}|{Mathf.RoundToInt(pos.z*100)}|{string.Join("/", parts)}";
    }

    static bool Recovery(Container c)
    {
        for (var t = c.transform; t != null; t = t.parent)
            if (JarLootGate.IsRecoveryName(t.name)) return true;
        return JarLootGate.IsRecoveryName(c.m_ContainerFilterName)
            || JarLootGate.IsRecoveryName(c.m_LocalizedDisplayName?.m_LocalizationID);
    }

    static bool Eligible(Container c) => !Restoring() && !c.m_Inspected && !c.m_StartInspected
        && !c.m_DisableSerialization && !c.m_CanNeverBeOpened && !Recovery(c)
        && (c.m_LootTableData != null || c.m_LootTablePrefab != null
            || c.m_LockedLootTableData != null || c.m_LockedLootTablePrefab != null || c.m_LootTable != null);

    [HarmonyPrefix, HarmonyPatch(typeof(Container), nameof(Container.BeginContainerOpen))]
    static void Begin(Container __instance)
    {
        try
        {
            if (__instance == null || Restoring()) return;
            gate.Begin(Key(__instance), Eligible(__instance), Defs.CoastScenes.Contains(GameManager.m_ActiveScene ?? ""));
        }
        catch (Exception e) { Safe.Log("Jar first search", e); }
    }

    static bool HoldsJar(Container c)
    {
        var list = new Il2CppSystem.Collections.Generic.List<GearItem>();
        c.GetItems(list);
        foreach (var g in list)
            if (g != null && Defs.Is(g, out var d) && d.Id == "Jar") return true;
        return false;
    }

    static void Finish(Container c)
    {
        GearItem? created = null;
        try
        {
            if (c == null || Restoring() || Recovery(c) || !gate.Take(Key(c))) return;
            if (HoldsJar(c)) return;
            created = Items.Spawn("Jar");
            if (created == null) return;
            created.m_RolledSpawnChance = true;
            c.AddGear(created);
            Safe.Debug($"Jar added on first search of {c.name}");
        }
        catch (Exception e)
        {
            // Only our newly created, unattached object may be cleaned up on failure.
            try { if (created != null && !created.m_InsideContainer && !created.m_InPlayerInventory && !HoldsJar(c)) UnityEngine.Object.Destroy(created.gameObject); } catch { }
            Safe.Log("Jar first search spawn", e);
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Container), nameof(Container.InstantiateContents))]
    static void AfterContents(Container __instance) => Finish(__instance);

    // Some empty containers do not instantiate a list at all. Give the jar before the
    // inventory panel opens when no pending vanilla draw exists, otherwise after it opens.
    [HarmonyPrefix, HarmonyPatch(typeof(Container), nameof(Container.ShowItemsAfterSearch))]
    static void BeforeShow(Container __instance)
    {
        try { if (__instance != null && (__instance.m_GearToInstantiate == null || __instance.m_GearToInstantiate.Count == 0)) Finish(__instance); }
        catch (Exception e) { Safe.Log("Jar search display", e); }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Container), nameof(Container.ShowItemsAfterSearch))]
    static void AfterShow(Container __instance) => Finish(__instance);
}
