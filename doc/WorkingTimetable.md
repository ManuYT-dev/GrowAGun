# Development Timetable: Project Commit Log

> This timetable was created with the help of Gemini. 

## February 2026

### February 27, 2026
* **Peter:** Initialized the repository by adding Unity project settings and packages. Built the initial player movement using the Rigidbody component. 
Problems: Crouching was bugged, when speed was to high we phased through walls and also we sticked to the wall, also we didn`t know at all wtf a quanternion was and why we had to use it and how.

---

## March 2026

### March 27, 2026
* **Manuel:** Prepared the core classes by creating the `Entity` and `Bullet` classes, as well as the `Weapon` class to enable shooting mechanics.
Problems: weapons were way harder to add then we thought

### March 29, 2026
* **Manuel:** Tested the weapon shooting mechanics using a debug cube.
* **Peter:** Downloaded assets and started building the map. Built a prototype for player movement using Unity's `CharacterController` and synced branches.
Problems: Finding good Assets and making the Island was difficult without experience, but CharacterController was perfect to use for player because it fully fixed our collision bugs, but crouching wrongfully scaled the hand later on.

### March 30, 2026
* **Manuel:** Finished the `Bullet` class, integrating it with the weapons, and implemented the `Item` class to allow picking up weapons. Problems: We forgot to add Physics to the items.
* **Peter:** Limited the vertical angle on the player camera and added streets and grass textures to the map.
Problems: We didn`t know at all wtf a quanternion was and why we had to use it and how.
---

## April 2026

### April 1, 2026
* **Manuel:** Created an inventory system to equip and unequip items. Created the base `Interactable` class and implemented it.
Problems: Dropping items deleted them and sometimes the text of interactables became blocky.

### April 2, 2026
* **Manuel:** Fixed a bug causing weapons to despawn when dropped, added a shooting interval, and resolved a merge conflict.
* **Peter:** Placed buildings on the map and imported more Unity assets.
Problems: Buildings with inside was literaly impossible to find.

### April 5, 2026
* **Manuel:** Refactored the codebase to make it cleaner and more readable, while transferring and cleaning up files between devices.

### April 6, 2026
* **Manuel:** Fully cleaned up the `CharacterControlMovement` script and refactored the `InputHandler` to support multiple devices.
Problems: We used unity new ControlSystem which needed to add like input actions which caused alot of headaches later on.

### April 20, 2026
* **Manuel:** Transitioned the project files to Unity's new Input System and prepared files for a GitHub migration.

### April 22, 2026
* **Manuel:** Completed the Input System migration and created a Global System for handling project initialization.

### April 23, 2026
* **Manuel:** Began generalizing the `Interactables` class to work with more than just items.

### April 24, 2026
* **Manuel:** Fixed an error being thrown when the inventory wasn't found.
* **Peter:** Removed Raycasting from jump calculations in favor of `.isGrounded`, and merged vertical and horizontal movement logic. This was possible because CharacterController is my goat and it was bugged like rigidbody.

### April 25, 2026
* **Manuel:** Continued updating interactables and nearly finished fixing a distortion bug.

### April 26, 2026
* **Manuel:** Fixed several bugs related to the interactables.

### April 28, 2026
* **Manuel:** Fixed a visual bug where interactable text appeared blocky, and created the `Magazine` class.

### April 29, 2026
* **Manuel:** Completed the `Magazine` class and updated the TODO list.
* **Peter:** Heavily expanded the map by adding buildings, a starter home, a forest, bushes, factories with fences, and various colliders.
Problems: Map and assets took so much time away.

---

## May 2026

### May 1, 2026
* **Manuel:** Reworked the `Bullet` class to utilize raytracing, found and fixed a bug preventing it from doing damage. Merged scene and horizontal aiming updates.
* **Peter:** Added skateboard functionality, allowing players to equip it under them with a left-click.
Problems: Skateboard was put under player falsy rotated and you glitch it out so you could walk as fast as i you were using a skateboard.

### May 2, 2026
* **Manuel:** Created a `GlobalVariables` file to reduce redundancy. *(Overtime)*: Created and finished a unified `PlayerScript` to replace three separate scripts.

### May 3, 2026
* **Manuel:** Handled branch merging for the new player features.
* **Peter:** Upgraded the skateboard logic by adding base speeds, accelerating momentum, and directional tracking based on camera view.
Problems: Skateboard does not lose its speed on collision. This still exists. Also it had glitches like pressing a would just walk left insted of steering and when you used it and unused it, the dimesion would warp and bug out.

### May 4, 2026
* **Peter:** Fixed a bug causing the skateboard to warp dimensions when using and unusing it, and implemented an acceleration/deceleration momentum system.


### May 5, 2026
* **Peter:** Deleted the TODO file in favor of a Kanban board. Finished skateboard braking and steering functionality, fixed camera positioning while skating, and adjusted access modifiers for Unity Inspector compatibility.

### May 6, 2026
* **Peter:** Added missing skateboard variables (`Currentspeed`) and applied the correct materials to the Player and Skateboard.

### May 7, 2026
* **Manuel:** Completed the `Interactable-SphereCollider` feature with bug fixes and added a temporary muzzle flash.

### May 8, 2026
* **Manuel:** Finished the new `IDToObject` feature and restructured classes. Added a function to clear cached inventories.
* **Peter:** Implemented a camera logic system that forces Third-Person view while skateboarding and added a dedicated camera for gun scopes.

### May 9, 2026
* **Manuel:** Fixed errors caused by incorrect file save names in the input system, added missing tags, and fixed camera bugs.

### May 10, 2026
* **Manuel:** Restructured files and successfully completed the `WorldItem` rework, adding the `Item` class for future development. This was done because Prof. Bechtold said our structure is not good we should split items and worlditems.
* **Peter:** Fixed skateboard errors and merged interactable updates.

### May 11, 2026
* **Manuel:** Worked on successfully combining `WorldItem` and `Item` functionality. Problems: Multiple items could be picked up at the same time.

### May 12, 2026
* **Manuel:** Completely finished the `ItemClass` feature with no remaining bugs.
* **Peter:** Implemented a new `Logger` class that automatically logs debug information to a text file. Created a `Door` object feature.
Problems: Doors is a Problem that i don`t want to talk about, because it caused me so much headache. First i added a hinge to do the rotation but that was bad, because the interraction was with the hinge and not with the door. So i scraped that and reworked it so the door rotates it self. But with assets for the houses and their doors my calculations didn't work. So now i need to get the hinge back and force the text onto the door.

### May 13, 2026
* **Manuel:** Finished the foundational updates for weapons, including picking up world items.
* **Peter:** Merged the door feature branch into main.

### May 14, 2026
* **Manuel:** Completed the massive rework converting all old world items to the unified `Item` class.

### May 15, 2026
* **Manuel:** Built and finished the multiple-item pickup feature utilizing raycasts.
* **Peter:** Added the skateboard to the resource directory for accessibility.

### May 16, 2026
* **Manuel:** Finished a major inventory update, giving the player a hotbar, a main inventory, and integrated it with the new Input System.
* **Peter:** Fixed skateboard vertical skating bugs and cleaned up accidental class merges.

### May 17, 2026
* **Manuel:** Started creating the Main UI for the inventory.

### May 18, 2026
* **Manuel:** Finished the inventory UI feature, allowing items to be actively dragged between slots.

### May 19, 2026
* **Manuel:** Built and finished the Main Menu scene. Completed the `WeaponScriptable` feature, including two demo variants.
* **Peter:** Started building the `Merchant` class to allow buying items from shops.
Problems: At the time we hadn't given the player money so yeah it did not.

### May 20, 2026
* **Manuel:** Finished the `groundSeedClass` feature, refactored global variables, and successfully completed a sweep to add detailed logging and comments to non-MonoBehaviour classes.
* **Peter:** Built the interactive Merchant UI with buttons and prefabs. Removed hinges from doors to fix their rotation, created a `Seed` class, tweaked skateboard scales, and renamed directories.
Problems: I Peter had no idea how to create this and added a seedclass that didn't do anything really because pots were missing and i wasn't sure how to make this work.

### May 21, 2026
* **Manuel:** Created the `SeedFlag` class, enabled seed respawning, fixed skateboard/item bugs, and built the backend to serialize/save Global Variables.

### May 22, 2026
* **Manuel:** Implemented serialization to successfully save and load hardcoded Entity objects and items.
Problems: At the time Manuel didn't really think about what we needed to save so the itemclasses were not saved which made the serializeation useless for anything else then positions of items.

### May 23, 2026
* **Manuel:** Got inventory serialization working (tested with guns and skateboards) as well as World Object serialization. *(Overtime)*: Fixed bugs with serialized guns not manifesting as world objects.
* **Peter:** Created `SeedScriptables` and imported required gun assets. This gave me Peter an Idea what to do for the seeds and pots so this was a step in the right direction.
Problems: If you spammed escape it would open multiple pause menus.

### May 24, 2026
* **Manuel:** Completely finished the Serialization feature by fixing scriptable saving bugs.
* **Peter:** Created the UI for the Hardware Store. Problems: If you add this UI to the Scene you have to rewire the functions so it works with the merchant on the ground.

### May 25, 2026
* **Manuel:** Created a `SeedDetector` system capable of finding the nearest ground seeds.
* **Peter:** Built a robust `Placables` class allowing pots to be placed dynamically using layer masks and a hologram preview.
Problems: This is when the rescaling of children, because of the hand, came back to bite.

### May 26, 2026
* **Manuel:** Finished the `SeedDetector` feature and started working on reading dynamically set keybinds.
* **Peter:** Finished `Placables` serialization and mapped placement spots in the starter house. Enhanced the debug logs for ID translation classes.
Problems: But it had a similar bug to the skateboard which warped it and the hologram sometimes hittet the hand or the pot.

### May 27, 2026
* **Manuel:** Completed the majority of the UI and backend for the Settings menu, and fixed bugs involving saving to hard drives.
* **Peter:** Added a world border and made water teleport the player back if they fall in.
Problems: At the time we didn't have a system to handle dying.

### May 28, 2026
* **Manuel:** Fixed a bug where fullscreen modes improperly darkened the screen and locked resolution. Created scripts for upcoming AI mechanics.
* **Peter:** Restructured the project by grouping scripts into organized directories and fixed input bugs on Placables.

### May 29, 2026
* **Manuel:** Added a NavMesh to the map and got an early `Entity` (AI) walking successfully.
Problems: This had its bugs on the main map later.

* **Peter:** Started building the Pause Scene.

### May 30, 2026
* **Manuel:** Mostly finished the NPC logic branch. *(Overtime)*: Realized hostile NPCs were missing and began implementing them.
* **Peter:** Finished the Pause Menu, enabling the player to save games and change settings mid-session.
Problems: If you spammed escape it would open multiple pause menus.
---

## June 2026

### June 2, 2026
* **Manuel:** Finished making enemy NPCs shoot (though they couldn't hit the player yet). Restructured the codebase following a code review.
* **Peter:** Fully finished the Hardware Store buying loop. Fixed UI scaling issues on the pause menu and resolved an insufficient funds bug.

### June 3, 2026
* **Manuel:** Repaired the game-loading pipeline and applied final code review updates. So you couldn't merge into main without somebody taking a look at it. Its like a pull request.

### June 4, 2026
* **Manuel:** Completely finished the Audio system, while fixing bugs related to DPI scaling, FOV settings, and pause menu offsets. *(Overtime)*: Fixed a bug preventing the gun from rotating properly to shoot.
* **Peter:** Added more assets and improved the buy menu visuals. *(Overtime)*: Added a Death Screen and enabled jumping to trigger respawns.

### June 5, 2026
* **Manuel:** Began tracking spawnpoint bugs and managed to make items visually transfer from inventory to weapons in the UI. *(Overtime)*: Finished getting weapon attachments (like muzzles) displaying in UI.
* **Peter:** Began building a functional Bed system. Downscaled the map, added a new house, pulled the water closer, and populated all buildings with spawnpoints. *(Overtime)*: Made it possible to plant seeds into pots with visible growing tiers.
Problems: The seed placement always got destroyed because of a heritage problem.

### June 6, 2026
* **Manuel:** Built a working Picture-in-Picture (PiP) demo for sniper scopes. *(Overtime)*: Got red dot sights properly functioning. Problems: Crounching also bugged this out plus the handscaling made it useless.
* **Peter:** Finished the seed planting loop, allowing mature seeds to yield weapons, and fixed pot scaling/hologram bugs. *(Overtime)*: Built out the Dealer logic so seeds could be actively bought.

### June 7, 2026
* **Manuel:** Implemented crosshair disabling when zooming with attachments, and hunted down item swapping bugs.

### June 8, 2026
* **Manuel:** Cleaned up merge conflicts, finalized menu UI offsets, and successfully gave guns a "chamber" system instead of defaulting directly to magazines.
* **Peter:** Restored map building assets that were accidentally lost in a merge.

### June 9, 2026
* **Manuel:** Got magazine statistics working and finished the `MagazineToAttachment` feature for swapping parts. *(Overtime)*: Fixed an NPC spawning/pathing bug.
* **Peter:** Generated spawnpoints and NavMesh paths for the AI NPCs. 
Problems: The NPCs at first through errors because they weren't perfectly on the nav mesh and also when i Peter fixed that they sometimes spawned under water. But i added street as only walkable layer, but sometimes they just crossed the street as they want to.

### June 10, 2026
* **Manuel:** Fixed errors related to weapon scoping, added required scriptables.
* **Peter:** Fixed severe scaling glitches caused by crouching by restructuring the player completely which brought its bugs, like Npc didn't shoot its linecast well so the Player was never chased and shot at, also he doesn't take any damage from the cops.

### June 11, 2026
* **Manuel:** Completed the `BulletToScriptable` system rework.
* **Peter:** Distributed physics and gravity systems globally to pots and all `WorldItems`, while fixing camera clipping bugs.

### June 12, 2026
- **Manuel:** Built dynamic UI components that change color based on ammunition levels, and finalized the Weapon UI updating logic. Added extensive documentation and map assets, including modifying the map floor and adding a small island. Finished the `EnemysToMap` feature, successfully getting enemies to function.
- **Peter:** Armed the map's Hostile NPCs with MP5s and fixed their tracking logic so they could target the player (though they still don't do damage). Finished the Glock prefab for the cops and added assets for special ops. Started building UIs, created a PlayerPrefs Enum, created a UML diagram, and updated the timetable with ongoing problems.

### June 13, 2026
- **Manuel:** Completed the base functionality for the `VisualShoots` feature, making bullets visually exit the muzzle. Deleted recurring redundant files.

### June 14, 2026
- **Manuel:** Fully finished the `VisualShoots` feature and implemented initial scoping features.
- **Peter:** Built out the Player Stats UI, including Health, Money, and an XP progress bar. Added a system for XP popups (e.g., using the skateboard grants 4 XP). Fixed UI scaling bugs and removed PlayerPrefs from getters and setters to prepare for future saving implementations.

### June 15, 2026
- **Manuel:** Implemented item stacking, though pots currently still need to be placed one at a time.
- **Peter:** Merged the finished `UIPlayer` stats feature into the main branch.

### June 16, 2026
- **Manuel:** Enabled the placement of multiple world objects and fixed frontend UI scaling and interactions.
- **Peter:** Re-added the hinge system to doors to prevent pivot issues from breaking them. Implemented Mouselock via GlobalVariables and improved NPC pathing, specifically splitting paths in the skyscraper area.

### June 17, 2026
- **Manuel:** Successfully implemented saving logic for the player and their inventory. Fixed a bug allowing pots to be properly placed without randomly disappearing. Merged features including `InventoryStacks` and `MouseLock_BetterNPCPaths`.

### June 18, 2026
- **Manuel:** Got inventory and weapon serialization functioning, meaning WorldItems and weapon data now save properly. Implemented mechanics to place pots, preparing for seed stage tracking.
- **Peter:** Swapped the inventory button for a TAB keybind and created a universal item switch system that works across different inventories. Fixed bugs where skateboard slots could be switched while skating, made items unequip upon respawn, and froze time upon death. Resolved a bug where a seed's text incorrectly stayed active instead of the pot's.
- **Problems:** Peter noted extreme frustration with Manuel hardcoding the ground seed to one specific position instead of writing a dynamic area spawn script, effectively rendering the feature useless without a rework.

### June 19, 2026
- **Manuel:** Made seed stages save and function, fixing a growth bug that skipped stages and an issue preventing pots from spawning in a loaded inventory. Replaced PlayerPrefs with standard serialization for player values (like cash) and added a flag prefab.
- **Peter:** Commits to PC.

### June 20, 2026
- **Manuel:** Completed the `SaveSystem` rework. Fixed attachment saving (though a minor double-shoot reload bug remains). Resolved pot interaction bugs, including wrong parenting, pickup issues, and the player hitting themselves.
- **Peter:** Created the Buyer NPC and associated UI, enabling weapons to be sold. Added debugging and fixed interaction bugs so closing the UI re-enables interaction. Cleaned up scripts by organizing them with regions.
- **Problems:** A logic bug in the Buyer system deletes the buyer's money while still granting it to the player when selling items.

### June 21, 2026
- **Manuel:** Improved scopes by adding an FOV property and a scoping sensitivity toggle that correctly ignores `deltaTime`. Implemented a strict ammunition limit so the player no longer has infinite ammo. Integrated new, functioning weapons with improved audio design.
- **Peter:** Finished Groundseeds, making them spawn dynamically on the ground, detect properly, and drop Glocks instead of AKs while preventing them from spawning inside trees or bushes. Built the UI and classes for Storage, making it placeable (though currently using the wrong hologram).

### June 22, 2026
- **Manuel:** Finalized functionality for new weapons and magazines. Fixed sprinting, adjusted skateboard speeds, and resolved GroundSeed bugs. Prevented item/attachment clipping through walls and optimized Weapon UI visibility to only show when equipped.
- **Peter:** Made the Storage prefab fully functional (allowing items to be put in and taken out) and enabled opening chests. Storage correctly saves in the current session, though not yet in the main game save. Fixed healthbar visuals, adjusted item slot sizes, and fixed Pause Menu button redness. Added extensive sprites and mesh colliders, finished the `Medic` feature, and fixed the HardwareStore.

### June 23, 2026
- **Manuel:** Finished the `GeneralFixesAndReworks` branch. Fixed entities so they correctly spawn with functioning weapons, resolved the menu bullet bug, and cleared scope layering issues.
- **Peter:** Finished the `Bullet Seller` feature. Added all remaining sprites, leaving only bug fixes to be done.