using System;
using System.Collections.Generic;
using HarmonyLib;
using ModGenesia;
using RogueGenesia.Data;
using UnityEngine;

namespace BetterShopkeeperEvent;

public class Plugin : RogueGenesiaMod
{
    public const string RarityOptionId = "bse_rarity_multiplier";
    public const string MaxDiscountOptionId = "bse_max_discount_percent";

    public const float DefaultRarityMultiplier = 3f;
    public const float DefaultMaxDiscountPercent = 30f;
    public const float VanillaMaxDiscountPercent = 15f;

    private const string HarmonyId = "chibranche.bettershopkeeperevent";

    private static Harmony _harmony;

    public override void OnModLoaded(ModData modData)
    {
        Debug.Log("[BetterShopkeeperEvent] OnModLoaded - applying Harmony patches");
        try
        {
            _harmony = new Harmony(HarmonyId);
            _harmony.PatchAll(typeof(Plugin).Assembly);
            Debug.Log("[BetterShopkeeperEvent] Harmony patches applied successfully");
        }
        catch (Exception e)
        {
            Debug.LogError("[BetterShopkeeperEvent] Failed to apply Harmony patches: " + e);
        }
    }

    public override void OnRegisterModdedContent()
    {
        RegisterRaritySlider();
        RegisterMaxDiscountSlider();
    }

    public override void OnModUnloaded()
    {
        if (_harmony != null)
        {
            _harmony.UnpatchAll(HarmonyId);
            _harmony = null;
        }
    }

    private static void RegisterRaritySlider()
    {
        var name = new LocalizationDataList("Event Rarity Multiplier")
        {
            localization = new List<LocalizationData> {
                new LocalizationData { Key = "en", Value = "Event Rarity Multiplier" }
            }
        };
        var tooltip = new LocalizationDataList("Event Rarity Multiplier Tooltip")
        {
            localization = new List<LocalizationData> {
                new LocalizationData {
                    Key = "en",
                    Value = "Multiplies the chance of the Shopkeeper Investment event appearing in Rog Mode. 1x = vanilla, 10x = ten times more likely. Default 3x."
                }
            }
        };
        var slider = ModOption.MakeSliderDisplayValueOption(
            name: RarityOptionId,
            LocalisedName: name,
            minValue: 1f,
            maxValue: 10f,
            defaultValue: DefaultRarityMultiplier,
            steps: 9,
            displayPercent: false,
            LocalisedTooltip: tooltip);
        ModOption.AddModOption(slider, "Better Shopkeeper Event", "Better Shopkeeper Event");
    }

    private static void RegisterMaxDiscountSlider()
    {
        var name = new LocalizationDataList("Max Discount %")
        {
            localization = new List<LocalizationData> {
                new LocalizationData { Key = "en", Value = "Max Discount %" }
            }
        };
        var tooltip = new LocalizationDataList("Max Discount Tooltip")
        {
            localization = new List<LocalizationData> {
                new LocalizationData {
                    Key = "en",
                    Value = "Maximum shopkeeper discount cap. Vanilla is 15%, default 30%, can go up to 100%."
                }
            }
        };
        var slider = ModOption.MakeSliderDisplayValueOption(
            name: MaxDiscountOptionId,
            LocalisedName: name,
            minValue: 15f,
            maxValue: 100f,
            defaultValue: DefaultMaxDiscountPercent,
            steps: 17,
            displayPercent: true,
            LocalisedTooltip: tooltip);
        ModOption.AddModOption(slider, "Better Shopkeeper Event", "Better Shopkeeper Event");
    }

    public static float GetRarityMultiplier()
    {
        if (GameData.OptionData == null) return DefaultRarityMultiplier;
        float v = GameData.OptionData.GetValueFloat(RarityOptionId);
        return v <= 0f ? DefaultRarityMultiplier : v;
    }

    public static double GetMaxDiscountFraction()
    {
        if (GameData.OptionData == null) return DefaultMaxDiscountPercent / 100.0;
        float v = GameData.OptionData.GetValueFloat(MaxDiscountOptionId);
        if (v < VanillaMaxDiscountPercent) v = VanillaMaxDiscountPercent;
        return v / 100.0;
    }
}
