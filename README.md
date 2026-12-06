# Pilgrimage

RPG game systems for .NET, built for Battle Force 2249 and usable in other games.

## Packages

| Package | What it's for |
|---------|---------------|
| `Pilgrimage` | The systems themselves: quests, inventory, levels and mailbox. |
| `Pilgrimage.Abstractions` | Shared IDs and interfaces, for code that integrates with Pilgrimage without depending on the implementation. |

```
dotnet add package Pilgrimage
```

## Systems

**Quests.** Start and complete quests, with:

- prerequisites: earlier quests completed, or a minimum player level;
- item requirements, handed in on completion;
- items given up front when a quest starts;
- item rewards that are either listed (shown to the player, need room in the inventory) or hidden (a secret
  until they drop), each with a drop chance;
- experience rewards;
- repeat rules: once only, a cooldown, or a daily reset at a set time in a chosen time zone.

**Inventory.** Bags of slots. Each item's definition sets how many fit in one slot; adding merges into existing
stacks before using new slots. A set of items fits or is refused as a whole.

**Levels.** Experience and levels from a table of thresholds. A default table is provided and can be replaced.

**Overflow and mailbox.** Hidden rewards that don't fit go to a configurable overflow: the player's mailbox,
the ground (the game decides how), or nowhere.

## Requirements

- .NET 10 or later.
- C# 15 (`<LangVersion>15</LangVersion>`): results are returned as union types. On .NET 10 the support types for
  unions come from the `Polyfills` package, which Pilgrimage brings in automatically.

## Licence

MIT
