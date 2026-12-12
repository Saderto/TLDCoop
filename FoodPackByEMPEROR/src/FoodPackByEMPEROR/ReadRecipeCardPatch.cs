using System;
using HarmonyLib;
using Il2Cpp;

namespace FoodPackByEMPEROR;

[HarmonyPatch]
internal static class ReadRecipeCardPatch
{
    static string Description(ItemDef definition)
    {
        var key = "SEAGULL_" + definition.CardFor + "_DESC";
        var result = Texts.Get(key);
        return result == key ? Texts.Get("SEAGULL_" + definition.Id + "_DESC") : result;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(GearItem), nameof(GearItem.GetDescription))]
    static void GearDescription(GearItem __instance, ref string __result)
    {
        if (Items.TryGet(__instance.name, out var def) && !string.IsNullOrEmpty(def.CardFor))
            __result = Description(def);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Panel_Log), nameof(Panel_Log.UpdateExamineCollectible))]
    static void Examine(Panel_Log __instance) => ReadCard(__instance);

    [HarmonyPostfix, HarmonyPatch(typeof(Panel_Log), nameof(Panel_Log.LateUpdate))]
    static void ReadCard(Panel_Log __instance)
    {
        var titleLabel = __instance.m_CollectibleNameExamineLabel;
        var readLabel = __instance.m_CollectibleReadTextLabel;
        if (titleLabel == null || readLabel == null || !titleLabel.gameObject.activeInHierarchy || !readLabel.gameObject.activeInHierarchy) return;
        var title = titleLabel.text?.Trim();
        if (string.IsNullOrEmpty(title)) return;

        ItemDef card = null;
        for (int i = 0; i < Data.Items.Count; i++)
        {
            var def = Data.Items[i];
            if (string.IsNullOrEmpty(def.CardFor)) continue;
            if (!string.Equals(Texts.Get("SEAGULL_" + def.Id + "_NAME").Trim(), title, StringComparison.OrdinalIgnoreCase)) continue;
            card = def;
            break;
        }
        if (card == null)
        {
            var selected = __instance.GetSelectedCollectibleGearItem();
            if (selected == null || !Items.TryGet(selected.name, out card) || string.IsNullOrEmpty(card.CardFor)) return;
        }
        var text = Description(card);
        if (readLabel.text != text) readLabel.text = text;
    }
}
