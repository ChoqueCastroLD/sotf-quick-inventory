# Quick Inventory

A fast 2D inventory for Sons of the Forest. Press the inventory key (**I** by default) and your items show up instantly: your bag on the left, a crafting cloth on the right, like the 3D backpack mat laid flat.

![Inventory and crafting cloth](screenshots/1-inventory.png)

## Crafting on the cloth
Crafting works like the 3D mat, only in 2D. Put items on the cloth and the game's recipe that fits them appears on the result plate.

- **Drag** an item onto the cloth, or **right click** it. Right click puts one, **Shift + right click** puts exactly what the recipe needs, **Ctrl + right click** puts all of it.
- Missing ingredients show as faded outlines on the cloth with the amount still needed. The outline turns red when you don't carry enough. Click an outline to put that item on.
- When everything is there, the cog on the plate starts turning. **Click the plate** (or press **Enter**) to craft. **Shift + click** (or Shift + Enter) crafts as many as you can.
- The new item flies into your bag. If you can't carry more, the plate turns red and won't craft.
- Piles on the cloth: **click** takes one back, **Shift + click** or **right click** takes all back, the **mouse wheel** adds or removes one, or **drag** a pile off the cloth.
- The **×** in the corner (or **Delete**) clears the cloth. Closing the inventory puts everything back.
- Below the plate is the recipe book: every recipe, the ones you can make right now first. It narrows down to the recipes that fit what's on the cloth. Hovering an item in your bag highlights the recipes that use it. **Click** a recipe to lay out its ingredients, **Shift + click** to craft it right away.
- Items on the cloth are still in your inventory until you craft. Nothing is lost if you close it.
- It uses the game's own recipes, so recipes added by other mods show up too. Weapon attachments and arrow upgrades are still done on the 3D mat (backpack button).

![Dragging rope onto the cloth](screenshots/2-crafting.png)

## Your bag
- **Painted icons**: every vanilla item has a hand-painted icon, made from the item's real in-game model so shapes and colors match what you hold. Seeds show the plant they grow in a corner badge.
- **Filters**: one icon per category (a pistol for weapons, an axe for tools, clothing, food, ammo, materials, notes). Click one to show only that category, click it again to show everything. Showing everything groups items under small category headers.
- **Subcategories**: each category is split into sections, for example melee, ranged, throwables and attachments in weapons.
- **Dual-use items**: tools that are also weapons (chainsaw, machete, axes, pickaxe, shovel, GardenBeds hoes) show under both weapons and tools.
- **Search**: just start typing. It matches item names, category names in your language (`food`, `seeds`) and the recipe book. Backspace deletes a letter, Ctrl + Backspace or Delete clears it.
- **Carry limits**: a thin bar under each stack shows how full it is and lights up at the limit. The same limits as the 3D inventory.
- Items you didn't have the last time you looked get a small dot until you point at them. Equipped items have a light frame. Notes and printouts that look the same show which one they are (`Golf A`, `Mr Puffy Will`).
- **Tooltips**: hover anything for its name, amount, description and what each mouse button does.
- **Left click**: the item's normal action (equip, eat, drink, wear, read, use). **Right click**: put it on the cloth, or its secondary action for items no recipe uses. **Middle click**: drop one.
- **Backpack button**: opens the regular 3D mat.
- The inventory key or **Esc** closes it. Rebinding the inventory key in the game settings works too.

![Tools filter and a recipe on the plate](screenshots/3-tools.png)

## Feel
Colors and textures follow the game's own survival look: dark panels, a stitched tarp cloth and warm leather tones. Items fly between the bag and the cloth, the plate pops when you craft, and every action uses the game's own UI sounds. No pop-up messages.

## Languages
The window follows the game's language: English, Spanish, German, French, Italian, Portuguese (Brazil), Russian, Polish, Japanese, Korean, Chinese (Simplified and Traditional), Turkish, Czech, Swedish and Finnish. Item names and descriptions come from the game's own translations. Search reads the letters you type directly, so typing through an IME (Japanese, Chinese or Korean input) may not work. The category filters work in every language.

## Compatibility
Items from GoneFishing, GardenBeds and BringThePrinter have painted icons too. Items added by other mods show up automatically with their own icons.

## Performance
Nothing runs while the inventory is closed. The icon atlas loads once, the window is built once, slots and piles are pooled, and it refreshes only when it opens, your items change or the search changes.

## Multiplayer
Client-side only. Each player can use it on their own, host or client. Crafting only changes your own inventory, the same as crafting on the 3D mat.

## Install

1. Install [RedLoader](https://github.com/ToniMacaroni/RedLoader) 0.8.6.
2. Get the mod from [sotf-mods.com](https://sotf-mods.com/), or build it from this repository.
3. Extract `QuickInventory.zip` into the game folder, so `QuickInventory.dll` and the `QuickInventory` folder (with `manifest.json`) end up in `Mods`.

## Building

Requires the .NET 6 SDK and the game with RedLoader installed, since the project references the game's assemblies.

```
dotnet build -c Release
```

The project expects the game in the default Steam folder. If yours is elsewhere, pass it with `-p:GameDir="<path to Sons Of The Forest>"` or set `GameDir` in a `QuickInventory.csproj.user` file. Every build also copies the mod into the game's `Mods` folder; add `-p:DisableCopyToGame=True` to skip that. A Release build also writes a ready-to-install zip to `ReleaseBuild/`.

## License

MIT. See [LICENSE](LICENSE).
