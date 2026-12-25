# KitsuneUI

**Kitsunebi**, a night glass interface for 7 Days to Die V3.x: deep indigo glass panels, fox-fire cyan accents and gold titles, across every screen in the game.

**Get it:** [Nexus Mods](https://www.nexusmods.com/7daystodie/mods/13190) · [7 Days to Die Mods](https://7daystodiemods.com/mods/kitsuneui) · [GitHub releases](https://github.com/Kitsune-Den/KitsuneUI/releases/latest)  
**Modders:** [ui.kitsuneden.net](https://ui.kitsuneden.net), the guide to building on KitsuneUI

![Crafting, inventory, toolbelt and HUD](docs/screenshots/crafting.webp)

| | |
|---|---|
| ![Forge](docs/screenshots/forge.webp) | ![Skills](docs/screenshots/skills.webp) |
| ![Challenges](docs/screenshots/challenges.webp) | ![Loading screen: a Kitsunebi painting with the tip in a glass column (KitsuneUI_Loading)](docs/screenshots/loading.webp) |
| ![Trader jobs as picture tiles (KitsuneUI_JobPreview)](docs/screenshots/job-tiles.webp) | ![Job offer with the location's picture (KitsuneUI_JobPreview)](docs/screenshots/job-offer.webp) |
| ![The Settings window on its HUD page, with search and page reset (KitsuneUI_Settings)](docs/screenshots/settings-hud.webp) | ![The Unit frames page of the Settings window (KitsuneUI_Settings)](docs/screenshots/settings-unit-frames.webp) |
| ![The round minimap in the top right, with its Settings page open (KitsuneUI_Settings)](docs/screenshots/minimap.webp) | ![A nameplate with a health bar over a fox (KitsuneUI_Settings)](docs/screenshots/nameplate.webp) |

![Move HUD: every piece outlined, with its own size and hide controls (KitsuneUI_Settings)](docs/screenshots/move-hud.webp)

**About the screenshots:** they were taken with separate inventory and container mods installed (a bigger backpack, extra crafting queue and workstation slots, bigger stacks), to show the theme stretching to fit them. Those mods are **not** part of KitsuneUI. With KitsuneUI alone, your bags and workstations keep their vanilla sizes.

The theme is XML and images only. It changes how the game looks, never how it plays, and it runs with EAC on.

## What it covers

- **HUD:** health, stamina, food and water bars with an injury hatch, buff pop-outs lined up with the bars, compass, location box, quest and recipe trackers, party bars, enemy health bar.
- **Toolbelt:** a glass tray that grows to fit one or two bars, or one bar of up to 20 slots.
- **Inventory:** backpack, loot, vehicle and drone storage, with rounded slots that glow fox-fire when selected and gold on hover.
- **Crafting:** recipe list, recipe and item details, crafting queue, the creative menu, every workstation (workbench, forge, campfire, chemistry station, cement mixer, dew collector).
- **Trader and quests:** trader stock, services, job offer, quest journal, turn-in rewards.
- **Character:** character sheet, buffs, skills and perks (skills you can study bright, locked ones dim; with the Settings add-on, fully learned ones gold), challenges, cosmetics.
- **Map:** map, waypoints, shared waypoints and the right-click menus.
- **Menus:** the news screen (glass news cards and a Continue button), the main menu as a glass rail down the left edge (it fits 16:9 and ultrawide alike, and the background fills the screen), Play Game with your saves as cards (with KitsuneUI_Settings, each shows its world's map), the server browser and filters, the in-game Esc menu, every Options page, death message and respawn screen. With KitsuneUI_Settings the menus follow your glass colour and strength.
- **Loading screen:** the picture fills the screen and the tip sits in a glass column down the right edge, with the spawn buttons docked at its foot.
- **Everything else:** chat, the player list, power and trap windows, cameras, signs and the sign editor, keypads, tooltips, context menus, tips, message boxes, admin and debug panels.

## Install

1. Download the zips you want from the [Releases](https://github.com/Kitsune-Den/KitsuneUI/releases) page.
2. Unzip each one into your `Mods` folder, so you end up with `Mods/KitsuneUI/ModInfo.xml`. The `Mods` folder is in your game folder, or at `%APPDATA%\7DaysToDie\Mods`.

**Playing on a server:** install it on the **server and on every player's game**. The server sends its UI layout to everyone who joins, so a player without KitsuneUI sees blank spots where the theme's images go. Tell your players before you add it.

| Mod | What it does | EAC |
|---|---|---|
| `KitsuneUI` | The theme | Works with EAC on |
| `KitsuneUI_Toolbelt20` (optional) | Two toolbelt bars of 10, or one bar of up to 20 | Small DLL, needs EAC off |
| `KitsuneUI_JobPreview` (optional) | Trader jobs as picture tiles, and a job offer with the location's picture | Small DLL, needs EAC off, needs `KitsuneUI` |
| `KitsuneUI_Settings` (optional) | An in-game settings window (Esc menu > KitsuneUI), saved per player | Small DLL, needs EAC off, needs `KitsuneUI` |
| `KitsuneUI_Loading` (optional) | Six Kitsunebi night paintings for the loading screen | Works with EAC on |
| `KitsuneUI_Practice` (optional) | For Kitsune Shugyō: a Practice tab with every practice meter, and practice bars on the skills screen | Small DLL, needs EAC off, needs `KitsuneUI`; does nothing without Kitsune Shugyō |
| `KitsuneUI_ServerPolicy` (optional) | For server admins: turn off creature dots, coordinates and nameplates on your server, and set a starting look for new players | One XML file on the server; the server and players need `KitsuneUI_Settings` 1.23 or newer |
| `KitsuneUI_Sundown` (optional) | A second look: a late-night skin and a sparse HUD in charcoal indigo glass with hot pink and lavender, the map bottom left with thin vitals beside it, weapon and ammo top right, a magenta column on the main menu and loading screen, and six dusk loading pictures | Works with EAC on, needs `KitsuneUI`; the map needs `KitsuneUI_Settings`. On a server, install it on the server and every player's game |

### Languages

KitsuneUI follows the game's language setting. Most of what you see is the game's own text, already translated; KitsuneUI's own text (the settings window, move mode, the SHIFT tag and the loading screen's TIP tag) is translated into all 13 languages the game supports: English, German, Spanish, French, Italian, Japanese, Korean, Polish, Brazilian Portuguese, Russian, Turkish and Simplified and Traditional Chinese. The translations are ours, not native-reviewed: corrections are welcome (open an issue, or edit `Config/Localization.csv`).

### Works with mods that resize things

Windows that other mods resize are restyled in place. They keep their vanilla names, and their glass panels are anchored to the grids rather than sized with fixed numbers, so bigger bags, containers, toolbelts and workstation grids still fit. Tested with KitsuneBackpack, KitsuneStorage and KitsuneMoreSloots.

Other mods that rebuild the same windows from scratch (full UI overhauls) will clash with it. Use one UI theme at a time.

With **Packwisely** installed, the wardrobe button on the Character window steps aside on the second stats tab. Packwisely's extra tab moves the walk / run toggle to where that button is, and through glass both would show at once. The wardrobe button is on every other tab as before.

### Removing it

Delete the folders. The theme stores nothing in your save (the Settings add-on keeps one small file, `%APPDATA%\7DaysToDie\KitsuneUI\settings.txt`). For the toolbelt add-on, see [Removing it](#removing-it-1) below.

## KitsuneUI_JobPreview

(Screenshots in the gallery at the top.)

Talking to a trader shows the options as a strip of tiles under the trader, above the toolbelt. A job tile shows the job ("Clear Zombies") over the location's preview picture, with the place name across the bottom, a tier badge in the corner and the distance and direction in a badge. Other options (Let's trade, Nevermind) are text-only tiles. Buried supplies, which have no building, show a painted dig-site picture with the distance and the biome. The job offer window shows the location's picture with its name, tier, distance and biome, the description, every objective of the job (head to the rally point, clear the areas, talk to the trader...), and wide Accept / Decline buttons.

The pictures are the preview images the game already ships with every POI (`Data/Prefabs/POIs/<name>.jpg`; modded POIs use the image next to their prefab). Two small XUi controllers in the DLL read the job behind each dialog row and behind the offer window, and hand the window XML the picture path, name, tier, distance, direction, biome and objectives. Distance and direction use the game's own formatting.

With `KitsuneUI_Settings`, each player can switch the tiles off ("Trader jobs as picture tiles") and get the game's normal dialog list, in KitsuneUI's glass. The strip is its own window next to the game's list, and the choice is read each time a dialog opens. The job offer keeps its picture layout either way.

Needs `KitsuneUI`. Install on the **server and every client**, with EAC off.

## KitsuneUI_Loading

Six night paintings in the Kitsunebi colours replace the vanilla loading pictures: a hilltop den ringed by fox-fire, a ghost town with a spirit fox, a burnt forest with a lantern trail, a desert gas station, a frozen radio tower under an aurora, and horde night under a blood moon. Each one keeps its subject to the left, so the tip column never covers it. Four KitsuneUI tips (Move HUD, sharing profiles, the backpack search and the horde countdown) join the game's loading tips, in all 13 languages.

It is XML and images only (EAC on). The server sends its list of loading pictures to everyone who joins, so on a server install it on the **server and every client**; a player without it sees an empty background instead of a picture. To mix the paintings in with the vanilla ones rather than replace them, delete the `remove` line in `Config/loadingscreen.xml`.

With [Kitsune Lights Out](https://github.com/Kitsune-Den/KitsuneLightsOut) loaded, the paintings stay out: Lights Out brings its own pictures for a world where the sun never rises, and only the four tips join in.

The game picks a loading picture at random, but it seeds that pick from the frame count, so a launcher that starts the game and connects straight away lands on the same picture every time. With `KitsuneUI_Settings` installed, the pictures take turns instead, so you see every one before any repeats.

## KitsuneUI_Practice

For [Kitsune Shugyō](https://github.com/Kitsune-Den/KitsuneShugyo), where you get better at what you do. Its practice meters fill quietly in the background, and practice you can't see feels like nothing is happening, so this add-on puts them on screen.

- **Practice tab.** A flame tab in the top bar, after Players, opens a window with the five attributes and all 24 crafting skills. Each row has the rank or level, a bar towards the next one and its percentage. A tired attribute gets an amber bar and a **Tired** tag (practice counts at a quarter until it rests). A skill at its maximum says **Mastered**. Hover a row for "42% of the way to rank 5" and, with Shugyō 0.5.0 or later, where that practice came from: its top three sources as shares of everything recorded for it ("Kills 62% · Tool hits 30% · Magazines 8%"). Shugyō only records sources from 0.5.0 on, so practice from before then isn't counted, and with an older Shugyō the line is left out. The window keeps up while it's open, so a magazine a party member reads shows straight away.
- **Skills screen, attributes.** Ranks are earned, not bought, so the Buy cart and its "Buy: N skill points" tooltip are gone from the ranks you don't have yet (ranks you have keep their check mark). The next rank's row carries the practice bar along its bottom and the percentage where the cart was, the column says **Practice** instead of Buy, and hovering it says "Earned by practice, not bought." In the skill list on the left, an attribute's Cost column shows its practice percentage. If the server sets Shugyō's `buy_attributes="true"` (Shugyō 1.2.0 or later), ranks can be bought as well, so the cart, its price, the Buy header and the Cost column stay as in the game, and the next rank's row just adds the practice bar along its bottom.
- **Perks.** A perk's next rank says which attribute rank unlocks it while that rank is still to earn: "Unlocks at Perception Level 5".

Level-up, rank-up and fatigue messages come from Shugyō itself; this add-on only shows what's there.

It reads Shugyō's meters (`$shugyo_<skill>`, `$shugyo_<attribute>` and `$shugyo_fatigue_<attribute>`, see Shugyō's README), so it works with any Shugyō from 0.1.0: before 0.2.0 attributes are still bought, so the attribute screen stays as it is and the Practice tab shows just their ranks. Tired tags need 0.3.0.

**Without Kitsune Shugyō** it does nothing: no Practice tab, and the game's attribute rows, Buy button and skill list stay as they are. The same goes when Shugyō is installed but refuses to start (it does while a mod it replaces is still installed).

Needs `KitsuneUI`. Install on the **server and every client**, with EAC off, like Shugyō itself.

## KitsuneUI_Settings

Adds a **KitsuneUI** button to the Esc menu, under Options. It opens a settings window with eight pages on a rail down the left: **HUD**, **Toolbelt & bars**, **Map**, **Unit frames**, **Combat**, **Backpack & items**, **Traders & quests** and **Look**. Each page groups its options under headings, a strip at the bottom says what the option under the mouse does, and options that need another one (the minimap's, the unit frames') dim while it's off:

| Setting | Off means |
|---|---|
| Toolbelt slot numbers and SHIFT tag | No key numbers on the toolbelt |
| Enemy health bar always shown | The game's default: the bar only shows in god mode |
| Trader options | **List** is the game's dialog list. **100%**, **125%** or **150%** shows the options as picture tiles (needs `KitsuneUI_JobPreview`) at that size, centred under the trader; bigger tiles grow upward, clear of the toolbelt |
| Show the whole backpack | The bag scrolls as usual. On, the bag gets more columns of smaller slots so every slot fits without scrolling. It fits the slots your bag really has, and a button in the backpack header switches it on and off with the inventory open |
| Backpack width | Normal. **Wide** or **Extra wide** makes the bag window wider: bigger slots with the whole backpack showing, more slots per row when it scrolls. The inventory's other columns move out to make room |
| Fade the toolbelt and stat bars when idle | They stay solid. On, they fade after a few quiet seconds and come straight back when you switch or use an item, take damage, run, get hungry or thirsty, crouch or open a menu |
| Show the minimap | No minimap. On, a glass minimap sits in the top right, drawn from your own explored map, with the map's markers (quest targets, waypoints, bed, backpack, vehicles, party); markers out of view sit on its edge. **Zoom** shows 64, 128 or 256 blocks across; **View** is North up (the arrow turns) or Turn with me (the map turns, the N circles the edge), and both follow the vehicle you're driving; **Names** labels players and named waypoints; **Shape** is Square or Round. Two more switches put **your coordinates** and **the day and time** on a strip under the map |
| Creatures on the minimap and the map | No dots. **Animals** shows animals inside the map's view as dots (orange for ones that attack, green for ones that don't); **NPCs** adds people as slightly bigger dots, green for the ones that leave you alone (traders, survivors and companions from NPC mods) and red for bandits and NPCs whose faction is hostile to you; **All** adds zombies in red. Only what's inside the view, never pinned to the edge; an NPC with a map marker of its own keeps just that. The big map (M) shows the same dots, for creatures the game has loaded around you, and keeps them with the minimap switched off |
| Search box in the backpack | No search. On, a search field in the backpack header dims every slot whose item name doesn't match what you type. V3.3 only: V3.4 has its own category and text filters, so the setting isn't shown there |
| Time left beside buffs | Icon-only buffs show just the icon. On, buffs with an end show their time left (4:32) |
| Buff style | Bars: a row for each buff above the stat bars. Icons: small tiles, four to a row, with the time or value under each |
| Warn when a toolbelt item is nearly worn out | No warning. On, a toolbelt slot gets an amber ring under 20% durability and a red one under 5% |
| Action bar | Nothing extra. On, while you reload, eat, drink or use medicine (on yourself or someone in front of you), a glass bar above the toolbelt shows the item, what you're doing, the time left and a filling bar |
| Size | Needs `KitsuneUI_Toolbelt20`. **Stacked** is two bars of 10; **One bar** is a single bar of 10 to 20 slots (pick the length with the arrows), where slots past 10 are Shift + 1, 2, ... The size is the toolbelt inventory itself, so it isn't a per-player setting: it's saved into `KitsuneUI_Toolbelt20/Config/toolbelt.xml` and used from the next time a world loads. On a server the server's file wins; the window says what's in use now while it differs from what you saved. Two bars of 10 and one bar of 20 keep every item in place; a smaller belt moves the extra items to the backpack (or drops them if it's full) |
| Two bars shown as | Only shown while the toolbelt in use has two bars. **Stacked** puts one bar on top of the other, and while the backpack is open the windows with it (inventory, loot, crafting, trader) sit higher, so the top row doesn't cover the bag; skills, map and quests stay where they are. **Side by side** puts all 20 slots in one row: 1 to 0 on the left, Shift + 1 to 0 (gold numbers) on the right, same keys. It's about 1,500 wide, so it suits 16:9 and wider screens |
| Item slots ringed in their quality colour | No rings. On, every item with a quality gets a thin ring inside its slot in its quality colour (the colour of its durability bar), in the backpack, toolbelt, loot and workstations |
| Slot backing | **Glass**: the see-through dark well behind every item. **Dark** or **Solid** fills it in, so items stay easy to read over bright scenes and loot windows, in the backpack, toolbelt, loot and workstations |
| Compare with the item in your hand | Weapons and tools compare only with another item you've selected. On, hovering a weapon or tool also shows how its stats differ from the one in your hand, like armour compares with what you wear |
| Quest tracker: progress bars and a direction arrow | The game's tracker. On, objectives that count ("3/10") get a thin progress bar, and "go to" objectives get an arrow pointing the way from where you're facing |
| Trader jobs | **By tier** is the game's own pages, a tier at a time. **By distance** lists the jobs of every tier you've unlocked together, nearest first, with their tiers (7 at a time, with "Closer jobs" and "Farther jobs" rows to page through them). **No tiers** does the same without the tier tags: quest names lose their "Tier 1", the offer and quest log lose the tier progress line, and POIs lose their difficulty skulls in the location box and the "Entering" title (biome skulls stay), so you scout the danger yourself |
| Glass | 100%, 85%, 70% or 55% strength for the glass panels |
| Glass colour | Midnight (the Kitsunebi indigo), Charcoal, Obsidian, Forest, Plum, Ember or Ocean glass; the gold stays gold |
| Colours | Kitsunebi, Ember (amber), Moss (green) or Sakura (pink): swaps the fox-fire, gold, selection and outline colours; the game's own colours (rarity, health) stay. **Custom** offers 12 hue swatches that build a palette from any colour |
| Bar text | How the health, stamina, food and water bars write their value: 100/100, 100%, the value only, or no text |
| Unit frames by the crosshair | The game's bars. On, ElvUI-style frames sit either side of the crosshair: yours (name, level, health, stamina, food, water) with your buffs and debuffs as icons above it (each with the number the game's buff list shows under it: time left, your temperature when cold, how wet you are), and your target's (name, BOSS tag, health) with its harmful effects above it. The vanilla bars, buff list and enemy bar hide while it's on |
| Separate XP bar above the toolbelt | On by default: the XP bar as its own glass bar above the toolbelt, with your level and progress written on it. Off, it's the thin strip on the toolbelt's top edge |
| Bar style | 15 textures for every bar on the HUD (the stat, enemy, vehicle, party and block health bars, the unit frames, XP bar and crafting card): Kitsunebi, Flat, Smooth, Glossy, Glass, Bevel, Inset, Neon, Brushed, Striped, Scanline, Split, Fade, Outline and Minimal |
| Party frames under your frame | With unit frames on, the other members of your party stack under your frame: name, distance and health, greyed out while they're dead. On by default |
| Nameplates over enemies you're fighting | No plates. On, health bars with names float over enemies fighting you (ones you've hit lately, ones attacking you, your target), within 40 m, nearest 12; gold for a boss. Enemies that haven't noticed you get no plate |
| Floating combat text | No numbers. On, your hits rise off what you hit (headshots bigger and gold, crits with "!", kills white), damage you take rises red and heals rise green |
| Frame width, buff icons, buffs shown | Unit frame options: Narrow, Normal or Wide frames; Small, Normal or Large buff icons; 4, 6 or 8 buffs per frame |
| Food & water | Thin: a slim strip under stamina on your frame. Thick: full-height bars with their icon and value (the frame grows to fit). With the stat bars split apart in Move HUD they're always full bars |
| Debuffs in their own row, countdown sweep on buffs | One mixed row. On, your frame puts harmful effects (bleeding, infection, sprains) in their own red-edged row above your buffs, every icon gets a dark sweep that grows as it runs out, and the game's own buff list gets the sweep and a red ring on harmful effects |
| Portrait | No portraits. **Clean** or **Painted**: your frame gets a round portrait of your own character (a snapshot with your gear on, taken again when your gear changes) with your level, party members get theirs beside their rows, and the target frame shows a portrait of whatever you target, with a coloured ring for feral, radiated, charged or infernal and gold for a boss. Zombies, traders and bandits get a real picture of their own model (every vanilla one comes with the add-on; modded ones are photographed the first time they face you), animals a painted one. Painted brushes the snapshots to match. In the console (F1), `kp` retakes the picture of your current target, and `kp all` (single player or hosting) spawns every zombie, trader and bandit without a picture in front of you, one at a time, and photographs it; `kp all again` redoes them all |
| Horde night countdown | Nothing extra. On, a line under the compass's day and time counts down to the next blood moon ("Horde night in 3 days"), orange the day before and red on the night; it follows the server's blood moon settings |
| Trader hours under the compass | Nothing extra. On, a line under the horde countdown (or in its place) says when the traders close or next open, amber in their last hour. It follows the server's trader settings and hides if the server keeps them open |
| Warn when a toolbelt gun is low on ammo | Nothing extra. On, a toolbelt gun shows the rounds you have left, loaded and carried, once they won't fill its magazine (or under 5, for a bow): amber, then red at none |
| Crafting progress on the HUD | Nothing extra. On, while your own crafting queue is busy, a small glass card shows the item, how many are left, the time left and a bar for the one being made (crafting from your inventory, not workstations) |
| Workstation timers on the HUD | Nothing extra. On, stations you close with something crafting each show a small glass card: the item, how many, the station and the time left, amber if the fuel won't last, then Done or Out of fuel. Within about 192 blocks on a server it reads the live station; further away it's an estimate. Only stations you closed yourself are listed, and the list lasts until you quit |
| Text size | 90%, 100%, 115% or 130% for in-game text. Text in tight boxes shrinks back to fit, so it mostly grows descriptions, lists and chat |

**Move HUD** (a button in the same window) puts the HUD in move mode: a soft grid with a centre line covers the screen, every HUD piece shows a glass outline with its name and controls on a strip just outside it, and you drag them where you want them; pieces can't be lost off the edge of the screen. Pieces: stat bars, toolbelt, compass / time, location, the "Entering" title, quest and recipe trackers, chat, subtitles, ammo, looted items, vehicle bars, pop-ups, enemy health, party bars, the minimap, the crafting card, the workstation timers, the unit frames, the party frames, the XP bar and the action bar. Each outline also has a size readout with **-** and **+** buttons (60% to 160%) and an **eye** to hide the piece (a hidden piece shows with a red outline in move mode, so you can bring it back). **Snap to grid** (on by default) lines a piece's corner up with the grid; **Reset layout** puts every position, size and hidden piece back. Trackers and party bars can be moved while they're showing. The **stat bars** button (on the same bar) switches the stat bars between **together** (one piece), **in pairs** (Health & Stamina, Food & Water) and **apart** (a piece per bar, so health and stamina can sit on opposite sides). The buff pop-outs are always a piece of their own, moved and sized apart from the bars (hiding the bars while they're together hides the buffs too). With unit frames on, in pairs takes food and water out of the player frame onto their own strip, and apart makes food, water and stamina each a glass piece of their own, with full-height bars, icons and values.

**Search and reset.** The box on the rail finds any option by name or by what it does, in your language, and takes you to its page with the row lit up. **Reset page** puts just that page back to its defaults, and turns into **Undo** for a few seconds. HUD positions, the toolbelt size and profiles aren't touched.

**Profiles** save the whole layout (positions, sizes, hidden pieces, glass, toggles, colours) under a name, up to 8, to load or delete later. **Export** copies a layout to the clipboard as one line of text you can paste to other players; **Import** reads one back (only KitsuneUI's own settings are accepted). There are [layouts to try](https://ui.kitsuneden.net/layouts.html) on the site. **Presets** switch HUD pieces on and off in one click: **Minimal**, **Full** or **Streamer** (Full minus combat text, text at 115%, a round minimap with the clock, and no coordinates or player names on the map). Presets never move or recolour anything. The first time you play with Settings, a welcome card offers the three presets or keeping the HUD as it is; it shows once, and never to anyone who already has settings saved.

Changes apply straight away. They are saved per player in `%APPDATA%\7DaysToDie\KitsuneUI\settings.txt`, so on a server every player picks their own (a server can decide a few of them with [KitsuneUI_ServerPolicy](#kitsuneui_serverpolicy)). The defaults match KitsuneUI without the add-on, so nothing changes until someone flips a switch.

Reporting a bug? Type `kui report` in the console (F1). It prints the game's version, your loaded mods, your screen size, any patch that didn't apply and the server's policy, and copies it all to the clipboard to paste into your report. It has no file paths or player names in it. The game sends console commands to the server first, so on a server this needs `KitsuneUI_Settings` 1.22 or newer there too; otherwise you get "Unknown command".

Needs `KitsuneUI`. Install on the **server and every client**, with EAC off (the server sends the window's layout; the DLL does the work on each player's game).

## KitsuneUI_ServerPolicy

For server admins. It turns off the parts of `KitsuneUI_Settings` that don't suit a hardcore or PvP server, for everyone on that server, and can give new players a starting look. It's one XML file, with no DLL.

Install it on the **server only**: the game sends the file to everyone who joins. The server and every player need `KitsuneUI_Settings` 1.23 or newer: each player's copy does the reading, and the server's copy sends the Settings window with the "set by this server" notes. With an older copy on the server, players' rows don't show the note. If you host from your own game, or want it in single player, install it in your own game. A copy in your own game has no effect on other people's servers.

Edit `Config/ui_display.xml`. As it comes, it turns off creature dots, coordinates and nameplates:

```xml
<kitsune_policy>
	<force key="mapCreatures" value="off" />
	<force key="mapCoords" value="false" />
	<force key="nameplates" value="false" />
</kitsune_policy>
```

**`force`** holds a setting at a value. The setting's row in the Settings window shows the value and "set by this server" in place of its buttons. Players keep their own choice, and get it back on other servers. Five settings can be forced: `minimap`, `mapNames`, `mapCoords` and `nameplates` (`true` or `false`) and `mapCreatures` (`off`, `animals`, `npcs` or `all`; `npcs` needs `KitsuneUI_Settings` 1.28 or newer on the server and the players). `mapCreatures` covers the dots on the big map too, and forcing `minimap` to `false` also turns those off.

**`default`** is what a player gets until they change it. Anything a player has already set stays as they set it. Use one setting, or a whole look: arrange it in game, press **Export** in the Profiles window, and paste the text in:

```xml
<default key="palette" value="ember" />
<default profile="KitsuneUI-layout:..." />
```

Move HUD positions are saved as distances from where each piece normally sits, so a layout can land differently on another screen shape. Trader job settings can't be defaults, since `KitsuneUI_JobPreview` reads them on its own.

To check your file, join the server and look at your own game's log: `KitsuneUI_Settings` does the reading, so that's where it says what it read and warns about anything it couldn't use. `kui report` shows the policy a player is under.

This keeps a game fair for players who play along. It isn't anti-cheat: `KitsuneUI_Settings` runs on each player's game with EAC off, so someone who changes their own mods can get around it.

## KitsuneUI_Sundown

A second look for KitsuneUI. The same screens, in charcoal indigo glass with hot pink and lavender, and a HUD cut down to what you need while you play:

- **HUD:** the map sits bottom left with thin health, stamina, food and water lines beside it, and your weapon and ammo sit top right. Buffs and crafting show as small dark cards with a ring round the icon.
- **Menus:** the main menu and the loading screen get a magenta column down the left, and Play Game, the options and the in-game windows follow the same colours.
- **Loading pictures:** six dusk scenes (a motel, a highway, a town, a forest, snow and a blood moon) replace the other loading pictures, `KitsuneUI_Loading`'s included. [Kitsune Lights Out](https://github.com/Kitsune-Den/KitsuneLightsOut) keeps its own pictures, and a Kitsune Loads picture pack can still show its own.
- **Long tips:** a popup tip too long for one line wraps and grows upward, where the game lets it run off both sides of the screen.

It is XML and images only (EAC on) and it needs `KitsuneUI`. The map, the crafting card and moving the HUD pieces come from `KitsuneUI_Settings`, so install that too for the whole look. With Settings, Sundown starts you with the minimap on and turning with you, no numbers on the bars and a HUD that fades when idle. Those are starting values only: anything you have already set stays, and every one can be changed in the Settings window.

On a server, install it on the **server and every player's game**, like the theme itself.

It was made on game V3.4. Its patches also apply on V3.3 and V3.5.

To go back to the Kitsunebi look, delete the `KitsuneUI_Sundown` folder.

## KitsuneUI_Toolbelt20

Two toolbelt bars of 10 slots. Number keys use the bottom bar, shift + number uses the top bar (marked with a SHIFT tag, and its slot numbers are gold). Or one bar of 11 to 20 slots, see [Changing the size](#changing-the-size).

V3.3 already supports up to 2 bars of 10 and up to 10 pages, and the vanilla toolbelt window already draws them. The setting lives in `Data/Config/toolbelt.xml`, but the game only reads its `<editorconfig>` section (the prefab editor). The DLL makes it read a `<gameconfig>` section too, and `Config/toolbelt.xml` adds one with 2 bars of 10.

Install on the **server and every client**, with EAC off. It works with or without KitsuneUI.

It also makes room for the extra slots when you die. With drop-on-death set to everything, the bag, the toolbelt and your equipment go into one dropped bag, and anything that doesn't fit is lost. The game and every backpack mod size that bag for a 10-slot belt, so the DLL adds whole rows for the belt slots past 10. It works from whatever size the bag has, so it doesn't matter which backpack mod you use or where it loads:

| Death bag from | With a 20-slot belt |
|---|---|
| the game | 8x15 to 8x17 |
| KitsuneBackpack | 8x20 to 8x22 |
| KitsuneBackpack200 | 8x28 to 8x30 |
| a 17-wide bag mod's 17x15 | 17x16 |

A dropped death bag opens in the bag window, the one vehicles use. That window can only show as many slots as its grid was built with, 150 in the game, so this builds 320 (unless another mod already built more) and hides the ones a bag doesn't have.

### Removing it

Safe for items: when the game loads a 20-slot belt into a 10-slot one, the extra items go into your backpack, and anything that doesn't fit drops at your feet.

### Changing the size

Pick it in KitsuneUI Settings (**Toolbelt & bars > Size**), which saves it into `KitsuneUI_Toolbelt20/Config/toolbelt.xml`, or edit that file yourself. It applies from the next time a world loads. On a server, the server's file decides and it sends the size to every player:

- **Two bars of 10** (the default): `slot_per_bar="10" bar_per_page="2"`.
- **One bar of 11 to 20**: say `slot_per_bar="15" bar_per_page="1"`. 1 to 0 pick slots 1-10, Shift + 1, 2, ... pick slot 11, 12, ... The bar stays centred, and with KitsuneUI slots 11 and up get gold numbers and a SHIFT tag at the end. A wide bar meets the bottom corners of the HUD on 16:9 screens, like the one-row layout.

Two bars of 10 and one bar of 20 keep every item where it is, so you can switch between them. Going smaller moves the extra items into the backpack. For 10 or fewer, the game clamps `slot_per_bar` to 1-10, `bar_per_page` to 1-2 and `page_count` to 1-10, and more than one page shows the vanilla page arrows. The death bag follows the belt: a 15-slot belt adds room for 5.

### Turning off the Shift keys

If Shift is also your sprint key, Shift + number can pick a slot past 10 when you meant 1 to 0. To stop that, set `<shift_keys enabled="false" />` in the same file's `<gameconfig>`. Then 1 to 0 always pick slots 1-10, whether Shift is held or not, and the other slots are reached with the mouse wheel. The belt keeps its size. Like the size, the server's file decides for everyone, and it applies from the next time a world loads.

Don't combine it with another mod that changes the toolbelt size (a 15-slot toolbelt mod, say): both change how the game reads it.

## For modders

### Building on KitsuneUI

Your mod's windows can wear the Kitsunebi glass, follow each player's look settings, and join Move HUD, while staying vanilla for players without KitsuneUI. See **[ui.kitsuneden.net](https://ui.kitsuneden.net)** (or [Building on KitsuneUI](docs/framework.md) here in the repo): the colours, sprites and templates you can use, the one rule (wrap them in `mod_loaded('KitsuneUI')`), and the one-line Move HUD handle. KitsuneRadio is the first mod built this way.

### Ground rules

- **The theme has no dependencies.** No DLL, no Harmony, no custom XPath ops, no other mods. Only XML (XUi) and UIAtlas sprites, so it runs with EAC on.
- **The theme is UI only.** No gameplay changes. Bag sizes belong in KitsuneBackpack, container sizes in KitsuneStorage.
- **Never size around a grid with fixed numbers.** Anchor to the grid (`anchor_bottom="grid,0,-6"`) so other mods can resize it.
- **Our own art and code.** Terminal UI was the reference for what to cover, not a source to copy.

### How it's built

- **Palette.** The Kitsunebi colours are `ku*` style entries in `Config/XUi_Common/styles.xml`. `kuAccent` drives every selection, glow and active state. The vanilla greys and selection colours are moved onto the palette too, so windows from other mods fit in.
- **Vanilla red.** `tools/gen_menu_recolor.py` finds every vanilla red (228,18,21 and friends) and writes a GENERATED block at the top of each patch file that recolours it. Hand-written patches come after it, so they win.
- **Rows coloured by game code.** Recipe rows, waypoint rows and several buttons are coloured by code that swaps their sprite between `menu_empty` and `ui_game_select_row`. Those sprites point at a separate atlas, `KitsuneRows`, holding our own versions of both names, so nothing else in the game changes.
- **Art.** Every sprite is drawn by `tools/gen_sprites.py` (Python 3 + Pillow), which writes the PNGs and their 9-slice borders (`settings.xml`) into `KitsuneUI/UIAtlases/`, and a preview sheet to `docs/sprites.png`. Change the script, not the PNGs.

```
python tools/gen_sprites.py
```

### Checking patches

`tools/check_patches.py` (Python 3 + lxml) applies every patch to the vanilla XUi files in load order and lists any XPath that matches nothing. A dedicated server never loads the menu XUi or the atlases, so this is the only check that covers everything:

```
python tools/check_patches.py "<game>/Data/Config" KitsuneUI/Config KitsuneUI_JobPreview/Config KitsuneUI_Practice/Config KitsuneUI_ServerPolicy/Config KitsuneUI_Settings/Config KitsuneUI_Toolbelt20/Config KitsuneUI_Loading/Config --loaded KitsuneShugyo
```

A `<conditional>` takes its first branch whose `mod_loaded()` passes, counting the folders given and the `--loaded` names as installed. Leave `--loaded KitsuneShugyo` off to check the Practice add-on without Shugyō (nothing of it applies).

### Building the DLLs

The projects reference the game's DLLs from `7dtd-binaries/` (not committed). Copy these into it from your game install: `Assembly-CSharp.dll`, `LogLibrary.dll`, `NGUI.dll`, `UnityEngine.CoreModule.dll` and `UnityEngine.IMGUIModule.dll` from `7DaysToDie_Data/Managed`, and `0Harmony.dll` from `Mods/0_TFP_Harmony`. Then:

```
dotnet build src/KitsuneUI.Toolbelt20 -c Release
dotnet build src/KitsuneUI.JobPreview -c Release
dotnet build src/KitsuneUI.Settings -c Release
dotnet build src/KitsuneUI.Practice -c Release
```

`src/Shared/KitsuneSettingsFile.cs` (the settings file) is compiled into both JobPreview and Settings, so neither DLL needs the other.

Each DLL is copied into its mod folder.

### Before a release

```
python tools/check_release.py --game 1.3.40.10 "<V3.4>/Data/Config" --game 1.3.30.17 "<V3.3>/Data/Config"
```

runs the checks a release needs and fails if any of them fails or couldn't run: the public names, the patches on both game versions, DLLs older than their source, and anything uncommitted in a mod folder or `src`. It needs both game versions' files. Pull requests run the public names check on their own, since that one doesn't need the game.

### Release zips

```
python tools/package.py
```

writes `dist/<Folder>-<Version>.zip` for each mod, with the mod folder at the zip's root. The version comes from each `ModInfo.xml`. Mods that aren't out yet (`UNRELEASED` in the script) are left out; `--unreleased` zips them too, for testing.

### Loading pictures

`tools/gen_loading_art.py` regenerates the KitsuneUI_Loading paintings (Gemini image generation, 21:9). It reads the API key from `GEMINI_API_KEY`, keeps the raw PNGs in `build/` and writes the game's JPEGs into `KitsuneUI_Loading/Textures/`.

`tools/gen_sundown_loading.py` does the same for KitsuneUI_Sundown's six dusk pictures, on a local ComfyUI with the Qwen-Image model, and `tools/gen_sundown.py` writes Sundown's sprites and its recolour blocks.

### Design

The mocks behind the Kitsunebi direction (night indigo glass, fox-fire cyan accent, gold hairlines), including the gameplay HUD, job tiles and job offer layouts, are in `docs/mocks/`.

## Credits

Inspired by [Terminal UI](https://www.nexusmods.com/7daystodie/mods/12967) by SkyLett. All art and code here is our own.

## License

[CC BY-NC-SA 4.0](LICENSE), with an extra permission for servers that make money: see [NOTICE.md](NOTICE.md). In short: play it, change it and share it, with credit, not for sale, and with changed versions under the same license.
