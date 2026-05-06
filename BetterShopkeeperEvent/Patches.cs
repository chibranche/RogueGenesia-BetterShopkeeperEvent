using System;
using HarmonyLib;
using RogueGenesia;
using RogueGenesia.Data;

namespace BetterShopkeeperEvent;

// Replaces the vanilla event-chance logic to (a) drop the MerchantDemon avatar block
// and (b) multiply the resulting weight by the configurable rarity multiplier.
// Vanilla source: ShopKeeperInvestmentEvent.GetChanceToGetEvent
[HarmonyPatch(typeof(ShopKeeperInvestmentEvent), nameof(ShopKeeperInvestmentEvent.GetChanceToGetEvent))]
public static class GetChanceToGetEventPatch
{
    public static bool Prefix(ref float __result)
    {
        if (GameData.PlayerDatabase == null
            || GameData.PlayerDatabase.Count == 0
            || GameData.PlayerDatabase[0].Gold < 1000.0)
        {
            __result = 0f;
            return false;
        }

        float baseChance;
        double currentInvestment = GameData.PersistantGameData.GetStatValue("ShopKeeperInvestment");
        double gold = GameData.PlayerDatabase[0].Gold;

        if (currentInvestment < 50001.0 && gold > 10000.0)
            baseChance = 2.5f;
        else if (gold > 100000.0)
            baseChance = 1f;
        else
            baseChance = 0.35f;

        __result = baseChance * Plugin.GetRarityMultiplier();
        return false;
    }
}

// Replaces the hardcoded 15% cap with a configurable cap.
// Vanilla source: RGUtils.GetShopKeeperInvestmentDiscount
[HarmonyPatch(typeof(RGUtils), nameof(RGUtils.GetShopKeeperInvestmentDiscount))]
public static class GetShopKeeperInvestmentDiscountPatch
{
    public static bool Prefix(double overrideValue, ref double __result)
    {
        double num = GameData.PersistantGameData.GetStatValue("ShopKeeperInvestment");
        if (overrideValue > 0.0) num = overrideValue;

        if (num < 1000.0)
        {
            __result = 0.0;
            return false;
        }

        double cap = Plugin.GetMaxDiscountFraction();
        __result = Math.Min(cap, Math.Log(num, 2.0) * Math.Log10(num) * 0.001);
        return false;
    }
}
