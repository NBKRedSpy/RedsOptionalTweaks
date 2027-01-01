![thumbnail icon](media/thumbnail.png)

This is a collection of modifications.  Each change is individually enabled and by default all items are disabled.

# Recent Additions

* Show Capsule Amount
* Show Mercenary Class Out of Date

# Modifications Overview
Below is a list of functionality in mod.  

By default, each individual piece of functionality has to be enabled by the user in the Mods -> Red's Optional Tweaks screen.
This allows the user to choose only the changes they want.

| Type | Name | Description |
| :--- | :--- | :--- |
| Balance | Ship Speed Boost | Increase the speed of ship travel. |
| QoL | Faster Elevator | Speed up changing levels by increasing the animation speed.|
| QoL | Hold Reload|Can hold the reload key to keep reloading when waiting and moving.  Useful for single load weapons|
| QoL | Mouse Quick Toss Rebind | Change the key bind for what the game calls "Fast Toss". By default the game uses the Control key to move items between storage panes. |
| QoL | Only ESC Key opens ESC menu | Only the ESC key will open the escape menu. Both Back bindings still close windows. |
| QoL | QMeter Visual| When in a raid, changes the QMorphos state name to yellow when above 800. This matches the music intensity change in the game at this level.|
| QoL | Recycle and Fridge Hotkey | Hold R when hovering over an item to quick move it to the recycler.  Hold F to move to the refrigerator.|
| QoL | Repeat Production Order | Quickly repeat the previous order in the production queue by right clicking or holding shift and clicking. See the [Repeat Production Order](#repeat-production-order) section.|
| QoL | Show Capsule Amount | During a raid, shows the amount of Capsules are currently available on the "Call Capsule" button.|
| QoL | Show Durability Delta | Changes the breakable items tooltip to include the missing durability and the missing max durability from previous repairs.|
| QoL | Show Experience Maxed | Adds an asterisk to the Experience Item gain tooltip if the merc has the perk, but is already at the max level
| Qol | Show Mercenary Class Out Of Date | Highlights mercs that have a class which does not match the latest perks for that class. Ex: Changed a perk and the mercenary still has the old version.|
| QoL | Split Stacks Hotkeys | Adds hotkeys for amount presets and adds "increase" and "decrease" hotkeys. |
| QoL | Stack Total Inventory Count| When holding the alt key, the count on stacks will show the total amount of that item owned. This is identical to the number that is shown in the item's tooltip|

 🧪 More items in the future...

For details on each modification, see the related section below.

## Maximum Compatibility
Each modification works like its own mini-mod. Disable one, and it's as if it was never there.  This is useful for working around bugs or handling conflicts with other mods.

See the [Compatibility - Technical](#compatibility---technical) section for details.

# Modifications

## Only ESC Key opens ESC menu
Only the ESC key will open the escape menu. Both Back bindings still close windows.
Set the game's "back" secondary key binding to only close windows.  The game does not allow the primary bind of "ESC" to be changed.

Prior to 1.1, the game had a binding for a back button that would close screens, but not open the   escape menu.  This allows another key to be mapped to close (ex: Mouse3) while still allowing ESC to open the menu.  

## Show Capsule Amount
Shows the number of available capsule drops on the Call Capsule button.
Useful when trying to determine if a capsule should be used or not.

![Capsule Count](./media/Capsule%20Count.png)

## Q-Meter Visual
![Q-Meter](./media/QmorphosVisual.webp)

Changes the color of the Q-Meter text to yellow once the level gets over 800.
If the user is playing with the background music off, they do not have the music change as an indicator of a high Q-Meter.

## Ship Speed Boost
Changes the ship's speed to decrease travel times.  By default this sets the ship to 2x the speed.

## Mouse Quick Toss Rebind
Allows the user to bind the "quick toss" key.  This is where the user can hold the ctrl key down while the mouse is over an item to move the item to the other inventory.
By default it is remapped to middle mouse button (AKA Mouse2).

## Show Mercenary Class Out Of Date
Highlights mercs that have a class which does not match the latest perks for that class. Ex: Changed a perk and the mercenary still has the old version.

![Out of Date Highlight](./media/OutdatedMerc.png)

## Hold Reload
When moving or waiting a turn, holding the Reload key will continue to reload. 

If you are looking for an automated version of the reload, check out Traveler's "Walk and Auto Reload" mod found [here](https://steamcommunity.com/sharedfiles/filedetails/?id=3601126533)

## Faster Elevator
![Faster Elevator](./media/FasterElevator.gif)

Speed up changing levels by increasing the animation speed.  
Note that there is still a black fade, but that is based on how long the game takes to load the level.

## Repeat Production Order
When creating a new production order, right click, or hold shift while clicking the plus icon to auto-open the amount dialog for the last recipe queued on the same production line.
Use the Context Menu Hotkeys mod to quickly queue the order without needing to click the "Accept" button.

![Repeat Order example](./media/RepeatOrder.gif)

## Show Durability Delta
![Durability tooltip example](./media/DurabilityDelta.png)

Adds a second negative number to durability to show how much durability is missing from the current max durability, as well
as the amount of maximum durability is missing due to previous repairs.


## Show Experience Maxed
![Max Exp Tooltip](./media/MaxExp.webp)

## Split Stacks Hotkeys
When a stack of items is being split, the split dialog is shown.  This modification adds the following:

Adds increase and decrease hotkeys to change the value by one.  By default it is A and D. 

Adds up to five preset amounts.  For example, the user can press 1 and the dialog will change the "keep" amount (the number on the right) to 10.
By default, 1 is set to 10, and 2 is set to 5.

## Recycle and Fridge Hotkey
Hold R when hovering over an item to quick move it to the recycler.  Hold F to move to the refrigerator.|

## Stack Total Inventory Count
When in a screen that shows item stacks, holding alt will show the total amount of each item type that are owned.  This is the same count as found in the tooltip when hovering an item.

**Normal count showing how many items are in the stack:**  
![Normal count](./media/ShowTotalAmountBefore.png)

**Holding alt shows the amount currently owned.**  
![Total count when holding the alt key](./media/ShowTotalAmountAfter.png)  
This allows the user to quickly determine if they want to pickup item X or item Y depending on how much of each they already have back in the ship.  
The green color indicates that the user owns 20 or less of that item.  The value can be completely turned off by setting the threshold value to zero.

This number is identical to what is shown on the tooltip, so items that are dropped off in the shuttle or drop pod are not included in the count.

# Compatibility - Technical
For modders, here are the technical details.

Each modification contains their own patches and uses the enabled flag in the Harmony Prepare function to enable the modification.  Non Harmony patches are gated by the same  enable flag.

# Configuration
The configuration can be changed with either the Mod Configuration Menu's "Mods" button on the main menu, or directly in the config file.  The "Mods" button is the preferred route.

The config file is found at is found at `%AppData%\..\LocalLow\Magnum Scriptum Ltd\Quasimorph_ModConfigs\RedsOptionalTweaks\config.json` and will be created the first time the game is run.  Changes will be applied when the game is restarted.

For any key binding items, see the [Key List](#key-list) section below.

# Enjoying the Mods?
If you enjoy my mods and want to buy me a coffee, check out my [Ko-Fi](https://ko-fi.com/nbkredspy71915) page.
Thanks!

# Source Code
Source code is available on GitHub at https://github.com/NBKRedSpy/RedsOptionalTweaks

# Changes
See the https://github.com/NBKRedSpy/RedsOptionalTweaks/blob/main/CHANGELOG.md for the list of changes.

# Search Tags
Highlight loot, recycle hotkey, ctrl move, quick move, quick toss, queue, faster ship speed, shorter travel time, binding, ROMP.

# Credits
* Special thanks to Crynano for his excellent Mod Configuration Menu.
* The TF2 RedSpy icon is from the reddit user [iwilding](https://www.reddit.com/user/iwilding/) from the post found [here](https://www.reddit.com/r/tf2/comments/2384j5/i_drew_a_red_spy/)
* The Ship Speed Boost is based on Steam user [critic](https://steamcommunity.com/id/cybercritic)'s mod [Ship Speed Boost](https://steamcommunity.com/sharedfiles/filedetails/?id=3548633074).  The functionality is replicated with permission.
* TF2 Font is from [fontriver](https://www.fontriver.com/font/tf2_build/)
* Animated gif conversion via https://ezgif.com/video-to-gif
