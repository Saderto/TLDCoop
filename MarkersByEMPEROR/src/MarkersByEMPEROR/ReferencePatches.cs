using System;
using HarmonyLib;
using Il2Cpp;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace MarkersByEMPEROR;

[HarmonyPatch]
internal static class ReferencePatches
{
	private static bool Ours(AssetReference r)
	{
		return r?.AssetGUID == "SEAGULLMARKER:TrailMarker";
	}

	[HarmonyPrefix]
	[HarmonyPatch(typeof(GearItem), "InstantiateGearItem", new Type[] { typeof(AssetReference) })]
	private static bool Spawn(AssetReference assetReference, ref GearItem __result)
	{
		if (!Ours(assetReference))
		{
			return true;
		}
		__result = GearItem.InstantiateGearItem("GEAR_SeagullMarker_TrailMarker");
		return false;
	}

	[HarmonyPrefix]
	[HarmonyPatch(typeof(GearItem), "InstantiateAndDeserializeGearItem", new Type[]
	{
		typeof(AssetReference),
		typeof(string),
		typeof(Transform),
		typeof(bool),
		typeof(Il2CppSystem.Action<GearItem>)
	})]
	private static bool LoadText(AssetReference assetReference, string serializedGearItem, Transform parent, bool applyPositioningFix, Il2CppSystem.Action<GearItem> preDeserializeCallback, ref GearItem __result)
	{
		if (!Ours(assetReference))
		{
			return true;
		}
		__result = GearItem.InstantiateAndDeserializeGearItem("GEAR_SeagullMarker_TrailMarker", serializedGearItem, parent, applyPositioningFix, preDeserializeCallback);
		return false;
	}

	[HarmonyPrefix]
	[HarmonyPatch(typeof(GearItem), "InstantiateAndDeserializeGearItem", new Type[]
	{
		typeof(AssetReference),
		typeof(GearItemSaveDataProxy),
		typeof(Transform),
		typeof(bool),
		typeof(Il2CppSystem.Action<GearItem>)
	})]
	private static bool LoadProxy(AssetReference assetReference, GearItemSaveDataProxy proxy, Transform parent, bool applyPositioningFix, Il2CppSystem.Action<GearItem> preDeserializeCallback, ref GearItem __result)
	{
		if (!Ours(assetReference))
		{
			return true;
		}
		__result = GearItem.InstantiateAndDeserializeGearItem("GEAR_SeagullMarker_TrailMarker", proxy, parent, applyPositioningFix, preDeserializeCallback);
		return false;
	}

	[HarmonyPrefix]
	[HarmonyPatch(typeof(PlayerManager), "InstantiateItemInPlayerInventory", new Type[]
	{
		typeof(AssetReferenceGearItem),
		typeof(int),
		typeof(float),
		typeof(PlayerManager.InventoryInstantiateFlags)
	})]
	private static bool Inventory(PlayerManager __instance, AssetReferenceGearItem assetReference, int units, float normalizedCondition, PlayerManager.InventoryInstantiateFlags flags, ref GearItem __result)
	{
		if (!Ours((AssetReference)(object)assetReference))
		{
			return true;
		}
		__result = __instance.InstantiateItemInPlayerInventory("GEAR_SeagullMarker_TrailMarker", units, normalizedCondition, flags);
		return false;
	}
}
