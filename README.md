# NocturneCraft

[Download the public beta (v2.0.0)](https://github.com/mk0870525/NocturneCraft/releases/tag/v2.0.0)

**Public beta 2.0.0 | V Rising | Windows dedicated servers and private host & play**

Five independent races, Paranoia Story Mode, Ranked Raid Extraction, Castle Dungeon, champions, runes and a Goldsun Coin item shop. All mod interface text is English. The bundle contains **NocturneCraft.dll** and **Paranoia.dll**; install them together.

## Install

### Thunderstore Mod Manager / r2modman

1. Download the ZIP from [GitHub Releases](https://github.com/mk0870525/NocturneCraft/releases/tag/v2.0.0), select your V Rising profile, and import the ZIP through Settings > Profile > Import local mod.
2. Install the declared dependencies if the manager does not install them automatically.
3. Start the game with **Start Modded**. For private host & play, the included ServerLaunchFix dependency makes the child server use the same installed mods.
4. Join your world, then use the commands below. Press **J** for the native spellbook or **F8** for the Nocturne panel.

For a separate dedicated server, install this package and its dependencies on the server too. Install the matching package on clients for the complete spellbook, race display and mouse-operated Souls interface.

### Manual installation

Install the dependencies first. Extract both DLLs from the ZIP root into the same folder, `BepInEx/plugins/NocturnePrivateHost/`, in your selected profile or dedicated-server installation. For Thunderstore local import, select the ZIP itself under Settings > Profile > Import local mod. Keep just one active copy of each DLL per client/server plugin tree. ServerLaunchFix handles the local child server; do not manually overwrite its linked plugins directory. Verify that the client and server logs show Nocturne Race System 2.0.0 and that the server loads Paranoia Story, Ranked Raids and Castle Dungeon/Skins/Gold Shop. If the game times out without these plugin messages, check installation before troubleshooting gameplay.

Required dependencies:

- [BepInExPack V Rising](https://thunderstore.io/c/v-rising/p/BepInEx/BepInExPack_V_Rising/), preferred version 1.733.2.
- [VampireCommandFramework](https://thunderstore.io/c/v-rising/p/deca/VampireCommandFramework/), preferred version 0.11.0.
- [ServerLaunchFix](https://thunderstore.io/c/v-rising/p/Mythic/ServerLaunchFix/), preferred version 0.2.0, for the private-host launch workflow.

Bloodcraft is optional and is not bundled. The dynamic boss level reader uses Bloodcraft XP level when enabled; otherwise it uses native gear level. A deferred compatibility guard is included for its zero-interval automatic rifts; compatibility with every other mod combination has not been verified.

## Quick start

| Feature | Command or control |
| --- | --- |
| Show your race | `.race` |
| Vampire | `.race vampire` |
| Werewolf | `.race werewolf` |
| Sorcerer | `.race sorcerer` |
| Soul Reaper | `.race reaper` or `.race soulreaper` |
| Hunter | `.race hunter` |
| Hunter progression | `.hunter` |
| Choose Sorcerer spells | Unlock in **J**, select unlocked spells in **F8 > Sorcerer Spells** |
| Choose Reaper spells | Unlock and equip permitted spells in **J** |
| Open the mod panel | **F8** or the Nocturne launcher |
| Collect and manage Reaper souls | **Nocturne > Souls** |
| Begin Paranoia | `.story start` |
| Story status and clues | `.story`, `.story talk`, `.story rune`, `.story code` |
| Open the next story chapter | `.story next` |
| Begin the next ranked raid group | `.raid` |
| Raid progress and rank | `.raid info` |
| Secure raid EXP | `.raid extract` |
| Castle Dungeon | `.dungeon info`, `.dungeon start`, `.dungeon hard`, `.dungeon stop` |
| Champion requirements | `.champion list` |
| Goldsun Coin balance | `.gold` |

## Five separate races

One race is active at a time. It stays selected after reconnect and changes through the race command. There are no Covenants, selection statues, custom player levels or stamina systems. Existing items, runes and unlocked champions remain available to every race, subject to its native equipment rules.

**Vampire** uses native weapons and temporary blood-dependent assassin bonuses. Active blood type and quality determine extra physical critical chance/damage, leech, attack speed and type-specific bonuses. Blood-dependent defense penetration reaches 60%; physical execution adds damage below 25% target health, with separate PvP limits. No permanent racial blood stacks.

**Werewolf** uses optional, manually acquired native claws, the native Werewolf body, and permanent kill progression. LMB is the native Werewolf melee attack; Q/E use equipped and unlocked claw skills. R/T/C are intended to use Bite, Leap and Howl (according to native action bindings). No free claws. Movement and damage-reduction bonuses are capped at 25% and 45%; racial speed and cooldown bonuses are capped separately. Native blood remains temporary. Old shadow skill effects are explicitly cleaned, but native model appearance and gameplay remain unverified.

**Sorcerer** is weaponless. Choose Blood, Chaos (Abyss), Frost, Illusion (Earth), Storm (Thunder) or Unholy (Soul Reaper). The non-Unholy schools share the Sorcerer race and its learned six-slot loadout. Unlock native player spells in J and select learned spells in F8 > Sorcerer Spells. Chaos ignites PvE targets; Frost chills and freezes eligible non-boss PvE targets; Illusion periodically grants a native shield; Storm grants scaling spell critical stats. Blood retains its own leech and spell-power bonus. Cast stacks reset on death, disconnect or school/race change. The stack damage multiplier is not capped; the cooldown reduction has a cap.

**Soul Reaper** is the Unholy school represented by a separate legacy race identity and saved loadout. It retains the native summoning restrictions: Corrupted Skull, Death Knight, Ward of the Damned, Unstable Arachnid and Army of the Dead. Fallen Angel is disabled. Only naturally unlocked skills may be used. Space remains a separate dash.

**Hunter** uses native Longbow, Crossbow or Pistols, without spells or magical dash. Native qualifying hits gain +5% base damage per metre (up to +100%) and a 10% target-max-health component after mitigation. Permanent kill categories provide independent bonuses. Historical Blacksmith save identifiers are retained for compatibility; old forge commissions are retired.

**Caster starter attacks:** Empty learned primary selections retain the native unarmed primary; no custom mana or free spell unlocks.

## Champion roster

All 64 native story boss identities have a champion profile, alongside five preserved composite kits (69 total). The original nine boss kits retain their existing abilities and stats; the 55 new profiles use themed native player spell groups and adapted stat bonuses, not exact NPC AI moves. Select skills + stats, stats only or skills only. Defeat the required boss and spend one unspent story key on first unlock; ownership and legacy command keys are preserved. Use `.champion list 2` for additional pages or F8 > Champions. A missing native prefab blocks the first unlock before a key is spent. Runtime casting of the expanded roster still requires validation in a test world.

## Soul collection

Reaper kills collect reusable souls without automatically raising them. Open **Nocturne > Souls**, choose any saved entry with the mouse and click **Raise soul**. Use **Dismiss** on an active entry to free a slot. A maximum of **three souls** may be active.

There is no fixed summon duration. Owner death, disconnect or a race change ends active summons while preserving the collection. Reconnecting never raises them automatically. Menu data updates on opening, explicit refresh and collection/companion changes instead of recurring full-list polling.

## Story, raids and progression

- **Paranoia:** 64 native V Blood chapters. Earn chapter keys through the required boss, world mission and puzzle. Story grants no rank rewards or player stat buffs and does not spawn replacement bosses or teleport players.
- **Story keys:** spend each key once on chapter progression, a confirmed story-boss revival, or a boss-qualified permanent champion unlock. A PvP killer takes all unspent keys carried by the victim. Replay the story to earn keys again.
- **Ranked raids:** 64 command-started groups, ten distinct mobs then one boss. Extract to bank EXP; death or disconnect forfeits unbanked EXP, and eligible PvP deaths transfer it. Banked EXP determines nine ranks from Iron through Challenger (300,000 EXP). Rank boosts native health and physical/spell power globally, up to 25%.
- **Home Raid:** daily 18:00–19:00 server local time by default, 64 waves with rising wave/day strength. Offline protection and encounter limits are configurable. Use `.homeraid info` or F8. Admin-only `.homeraidtest start 1` tests one wave without direct building damage or daily progress.
- **Castle Dungeon:** 100 on-demand solo floors near your own Castle Heart. Normal and Hard clears unlock floors, ranks and Dungeon Coins; redeem one-time Goldsun packs. Confirmed clears are journaled for recovery after restart. Ranked Raid and Dungeon cannot overlap for one player.
- **Champions, runes, skins and items:** native game content, saved unlocks and selections. Shop purchases use native Goldsun Coins. Skins apply supported native clothing bonuses to the character.

## Age of Ascension and boss difficulty

Evolution titles, optional combat combos, item loadouts, soul roles, world secrets, daily challenges, the Hall of Legends and the world activity report extend existing gameplay. Boss phases are experimental and disabled by default. The dynamic scaling adds 50%, 100% or 150% health and damage over the existing fixed strengthening according to the first qualifying player's level relative to the native boss. Ranked Raid and Castle Dungeon encounters retain their separate rules. No new key sources are added.

## Saves and updates

Configuration and progress are created at runtime in `Data/Client/` and `Data/Server/` beside the two DLLs. Shared player progress is stored in `Data/Server/RespawnTest/raid_players.json`. This download contains no player data or preconfigured world.

Back up that `Data` folder before an update; restore it beside both DLLs if your mod manager replaces or relocates the package folder. The package does not include or overwrite your V Rising world saves.

For users of the earlier combined Sorcerer/Reaper development build, collected souls remain saved. Legacy summon choices move into Reaper's independent loadout with Fallen Angel removed. If the exact automatically forced six-summon Sorcerer template was present, choose normal Sorcerer spells again in J. Selecting Sorcerer never automatically selects Reaper.

Private-host startup includes a bounded local content-loading grace, defaulting to ten minutes. The first modded launch may take longer while native caches are generated. Remote connection timing is not changed.

## Current validation and limitations

This public beta contains the unchanged DLLs from the supplied working installation; their SHA-256 hashes match its successful Release build receipt. The developer reported 184 passing regression checks on the corrected source. A fresh Thunderstore installation and native gameplay, multiplayer and performance have not been independently verified. This is not a stable release. Build success does not guarantee crash-free play. The League metadata includes 863 items and 62 runes, but only explicitly supported gameplay effects are available; not all passives or actives are implemented. Optional isolated Trailer Studio development tools are not bundled.

Soul snapshots preserve native powers and maximum HP. Player souls use native NPC AI and are not full copies of player equipment, abilities, appearance or final damage per hit. Native non-combat prefabs without a combat controller remain collected but cannot be raised. Companion following, special boss phases and native model fading still need live validation.

Historical forge records remain in saves for compatibility. Do not edit the shared save to remove them.

When reporting a problem, include the package version, client/server logs, relevant command and your other installed mods. Omit player saves and personal identifiers unless they are needed for the report.
