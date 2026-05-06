# Better Shopkeeper Event

A mod for [Rogue Genesia](https://store.steampowered.com/app/2089120/Rogue_Genesia/)
that tweaks the Shopkeeper Investment event in Rog Mode:

- **Adjustable rarity multiplier** (1× to 10×) — make the event appear more often.
- **Adjustable max discount cap** (15% to 100%) — let your investments pay off bigger.
- **The event can now trigger when playing as the Shopkeeper avatar** (vanilla blocks it entirely).

Both adjustments are exposed as in-game sliders under a new **Better Shopkeeper Event**
options tab — no config files, no game restart.

## Settings

| Setting | Range | Default | Notes |
|---|---|---|---|
| Event Rarity Multiplier | 1× → 10× | **3×** | Multiplies the event's weight in the picker. Vanilla = 1×. |
| Max Discount % | 15% → 100% | **30%** | Replaces the hardcoded 15% cap on shopkeeper discounts. |

The rarity slider boosts the event's *relative* weight in the random event picker
([EventManager.GetRandomEvent](https://example.invalid)), not its absolute probability.
At 3× a typical event-roll node where the shopkeeper is at its high-gold tier (vanilla
weight 2.5) goes from ~25% pick chance to ~50%; at 10× it dominates eligible nodes.
See the in-mod tooltip for shorthand.

## Building

Requires:
- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- A Rogue Genesia install on the **Modded** branch (the `Managed` folder must exist
  at `<game install>/Modded/Rogue Genesia_Data/Managed/`)
- Visual Studio 2022, or `dotnet build` from the command line

### Configure your game install path

The csproj defaults to `E:\SteamLibrary\steamapps\common\Rogue Genesia\Modded\...`.
If your install is elsewhere, set the `RogueGenesiaManaged` environment variable
before building. Persist it once with PowerShell:

```powershell
[Environment]::SetEnvironmentVariable(
  'RogueGenesiaManaged',
  'C:\Path\To\SteamLibrary\steamapps\common\Rogue Genesia\Modded\Rogue Genesia_Data\Managed',
  'User')
```

Then restart Visual Studio / your terminal so it picks up the variable.

Or pass it on the command line for a one-off build:

```powershell
dotnet build -c Release -p:RogueGenesiaManaged="C:\Path\To\Managed"
```

You can also override the install destination with `ModInstallFolder` if you don't
want the build to copy into the game's `Mods` folder.

### Build

In Visual Studio: **Build → Build Solution** (Ctrl+Shift+B).
From the command line: `dotnet build -c Release` from the repo root.

After a successful build, the mod files are copied automatically to
`<game install>/Modded/Mods/BetterShopkeeperEvent/`. Restart the game and enable
the mod from the in-game mod manager.

## Project layout

```
BetterShopkeeperEvent.sln
BetterShopkeeperEvent/
├── BetterShopkeeperEvent.csproj   Project + auto-install build target
├── Plugin.cs                       Mod entry, option registration, value getters
├── Patches.cs                      Harmony patches (event chance + discount cap)
├── ModInfo.rgmod                   Mod metadata read by the game
├── ModPreview.png                  800×800 Workshop preview
└── ModIcon.png                     256×256 in-game list icon
```

## What's patched

Two Harmony **prefix** patches that fully replace the vanilla logic:

- `ShopKeeperInvestmentEvent.GetChanceToGetEvent` — preserves vanilla's gold/investment
  weight tiers (2.5 / 1.0 / 0.35), drops the MerchantDemon-avatar early-return, and
  multiplies the result by the rarity slider.
- `RGUtils.GetShopKeeperInvestmentDiscount` — same logarithmic curve as vanilla,
  but with the hardcoded 0.15 cap replaced by the max-discount slider value.

The Black Market shopkeeper (`RGUtils.GetShopKeeperBlackMarketInvestmentDiscount`)
is a separate system and is **not** modified by this mod.

## Steam Workshop

Once built and tested locally, upload from the in-game mod manager:
*Mods → select this mod → Upload to Workshop*. The first upload reserves a
Workshop ID and writes it back into `ModInfo.rgmod` — commit the updated file
so future uploads target the same Workshop entry.
