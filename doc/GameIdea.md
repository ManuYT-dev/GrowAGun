# Name: GrowAGun

## Table of Contents

- [Name: GrowAGun](#name-growagun)
  - [Table of Contents](#table-of-contents)
  - [Introduction](#introduction)
  - [Software Requirements](#software-requirements)
  - [Game Explanation](#game-explanation)
  - [User Manual \& Controls](#user-manual--controls)
  - [Architecture \& Functional Blocks](#architecture--functional-blocks)
  - [Detailed Implementation Description](#detailed-implementation-description)
  - [Problems \& Solutions During Development](#problems--solutions-during-development)
  - [Testing Description (Quality Assurance)](#testing-description-quality-assurance)
  - [Gameplay Flow](#gameplay-flow)
  - [Ideas](#ideas)
    - [Must have:](#must-have)
    - [Nice to have:](#nice-to-have)
  - [Task Distribution:](#task-distribution)
  - [Project Tracking](#project-tracking)
  - [Sketches:](#sketches)

<br>

> *Document translated from German to English, and ClickUp project tracking links integrated by your AI assistant, Gemini.*

<div style="page-break-after: always;"></div>

## Introduction

We want to program a 3D game in the **Unity Engine** using assets from the Unity Asset Store. The assets we use are free with Unity licenses, alongside other third-party licenses which can be reviewed in detail within the project's `LICENSES` file. The game features a cohesive, stylized low-poly visual style. The audio design includes continuous background music—which remains static and does not dynamically change based on the active biome—paired with mechanical sound effects for gameplay actions.

## Software Requirements

The following technologies and software versions were used for the development and execution of the project:

* **Game Engine:** Unity Engine (Editor Version 6000.3.8f1)
* **Programming Language:** C#
* **Integrated Development Environment (IDE):** Visual Studio 2022 / JetBrains Rider
* **Version Control:** Unity Version Control (formerly Plastic SCM)
* **Important Unity Packages:**
  * Unity New Input System (for dynamic keybinding)
  * AI Navigation (NavMesh for NPC pathfinding)
  * TextMeshPro (for UI elements)
  * Newtonsoft (for saving the game)

<div style="page-break-after: always;"></div>

## Game Explanation

The game is a Unity game that is somewhat inspired by Schedule 1. The main difference is that the player doesn't grow normal plants, but rather grows weapons from seeds.

At the beginning, the player doesn't have easy access to good seeds. Low-tier seeds spawn dynamically on the ground and can be found hidden out in the world—specifically in forests and grassy areas—using a Seed Detector UI system. Higher seed tiers can be bought later from a Dealer once you have collected enough ASP and unlocked new tiers.

Found or bought seeds can be planted in pots, which must be purchased from the Hardware Store. The player can then take these pots to a free, run-down starter house located in the forest to set up their growing operation. After a certain growth period, a weapon emerges from the seed, visibly progressing through distinct growth tiers. This harvested weapon already has one bullet in the chamber. However, magazines, additional ammunition, and attachments like red dot or picture-in-picture scopes must be managed separately.

The harvested weapons can either be kept and used by the player or sold to the Buyer at the Dockyard. By selling them, you get money and ASP, which you can use to afford better equipment, ammo, magazines, or new seeds. The magazine is already built into the weapon, but the bullets must be in your inventory, and you cannot sell them.

Besides money, there is also ASP (American Support Points), which works like an XP system. With enough ASP, the player can unlock better seed tiers at the Dealer. This allows you to get stronger weapons and earn more money. The player must also carefully manage their operations without getting caught by the police, as hostile cops armed with MP5s and Glocks will track and shoot at the player if detected.

The goal of the game is to collect as much money and ASP as possible, unlock better seeds, get stronger weapons, and continuously expand your possibilities.

<div style="page-break-after: always;"></div>

## User Manual & Controls

The game supports mouse and keyboard by default. Keybinds can be adjusted in the Settings menu. Default controls:

| Action | Input |
| :--- | :--- |
| **Movement** | W, A, S, D |
| **Look around / Aim** | Mouse movement |
| **Open/Close Inventory** | TAB |
| **Interact (Pick up, Buy)** | E / Left Click |
| **Equip/Use Skateboard** | Left Click (when selected in Hotbar) |
| **Shoot** | Left Click |
| **Pause & Save** | ESC |

**Quick-Start Steps:**
1. Click "Play" in the Main Menu.
2. Aim the Seed Detector to find seeds and press interact to pick them up.
3. Open the inventory (TAB) and equip the seed (or later, weapons) in your hotbar.
4. Go to the Hardware Store, buy a pot, and place it in your starter house.
5. Sell harvested weapons at the Dockyard to the Buyer for money and ASP.

<div style="page-break-after: always;"></div>

## Architecture & Functional Blocks

The game's architecture is strongly object-oriented and utilizes inheritance to avoid redundant code. The most important functional blocks (see UML diagram) are:

* **Entity System:** The base class `Entity` manages fundamental properties such as health and holding items. Both the `Player` and `NPCs` (e.g., Cops) inherit from it.
* **Interactable System:** The base class `Interactable` controls UI prompts and interaction logic. Specific objects inherit from it, such as `WorldItem` (pickable weapons/pots), `Merchant` (buy menu), and `Door`.
* **Item & Inventory System:** Strictly separated into physical `WorldItems` (lying in the world) and logical `Items` (data structure for the inventory). `ScriptableObjects` (`WeaponScriptable`, `SeedScriptable`) define fixed base values to minimize memory usage.
* **Global Managers:** Classes like `GlobalVariables`, `InputHandler`, and `Serializer` exist independently (without MonoBehaviour) to manage data, saving processes, and inputs across the entire system.

## Detailed Implementation Description

* **Save System (Serializer):** Instead of relying on Unity's limited `PlayerPrefs`, a custom serialization system was written in C#. This persistently saves game data such as inventory contents, weapon attachments, the player's account balance, and the state of placed world objects (e.g., seed growth stages) into local JSON/binary files.
* **Weapon & Projectile System:** Shooting utilizes a hybrid approach. The `Bullet` class calculates hits via Raycasts (Linecasts) for immediate and precise hit detection, while visual projectiles are simultaneously instantiated from the muzzle point. A magazine system pre-checks whether a bullet is actually in the chamber before firing.
* **NPC AI & Pathfinding:** Hostile NPCs (Cops) use Unity's NavMesh system for pathfinding. Patrol routes are defined using waypoints (`Vector3` arrays). Line of sight to the player is checked using Linecasts to prevent NPCs from shooting through walls.
* **Movement Controller:** Instead of error-prone Rigidbody physics, the Unity `CharacterController` is used for the player. This allows for more precise collision detection and a clean implementation of the skateboard's momentum (acceleration and deceleration).

## Problems & Solutions During Development

During development, various technical challenges arose that were systematically resolved:

* **Problem 1: Player & Skateboard Physics (Rigidbody vs. CharacterController)**
  * *Description:* Initially, player movement and the skateboard utilized Rigidbody physics. This caused massive bugs, such as the player sticking to walls, glitching and phasing through walls at high speeds, and dimensions distorting when mounting the skateboard. 
  * *Solution:* Switched entirely to the Unity `CharacterController` for the player, which handled collision much more reliably. A custom momentum script was written for the skateboard to calculate acceleration while relying on the CharacterController to prevent wall-phasing.
* **Problem 2: UI Scaling, Crouching, and Hand Size**
  * *Description:* When the player crouched, it inadvertently rescaled the size of the player's hand. This caused held objects and hologram previews (like pots) to scale weirdly and break visually. General UI management across different menus (Hardware Store, Pause Menu) also caused overlap and scaling headaches.
  * *Solution:* Restructured the player hierarchy in the Unity Inspector so the camera and UI hand were separated from the physical collider. UI Canvases were standardized to scale correctly with screen size.
* **Problem 3: Camera Clipping (Looking Through Walls)**
  * *Description:* The player's camera frequently clipped into buildings and terrain, allowing the player to look completely through walls and break immersion.
  * *Solution:* Implemented camera collision logic and adjusted the near-clipping plane to pull the camera closer to the player when an obstruction is detected.
* **Problem 4: NPC AI & NavMesh Pathing**
  * *Description:* NPCs frequently bugged out, spawned underwater, walked off the designated NavMesh, or failed to track the player because their linecasts were misaligned.
  * *Solution:* Restricted walkable areas to specific layers (like streets) and added visual debuggers to fix the linecast calculations so cops could properly "see" and chase the player on the mesh.
* **Problem 5: Unity's Complexity & Quaternions**
  * *Description:* The sheer complexity of Unity's systems, especially understanding how to use Quaternions for 3D rotations, created a steep learning curve that slowed down early development.
  * *Solution:* Relied heavily on documentation, iterative testing, and using simpler Euler angle conversions where possible until the quaternion math was fully understood.
* **Problem 6: Asset Hunting & Blender Modifications**
  * *Description:* Finding high-quality, free assets that fit the game—especially buildings with accessible interiors—was incredibly difficult. Modifying or fixing imported assets in Blender also proved challenging.
  * *Solution:* Spent extensive time sourcing specific low-poly assets from the Asset Store and combining modular pieces (like walls and standalone doors) to create functional environments.
* **Problem 7: Event Memory Leaks (Ghost Triggers)**
  * *Description:* C# events and actions on objects did not get cleared properly because we initially didn't know we had to unsubscribe from them. This led to scripts triggering multiple times or throwing null reference exceptions when objects were deleted.
  * *Solution:* Implemented proper cleanup routines (using `OnDisable` or `OnDestroy` methods) to explicitly unsubscribe from events when objects were destroyed or deactivated.
* **Problem 8: Unity Inspector Limitations**
  * *Description:* The default Unity Inspector cannot serialize or display C# Dictionaries or standard Properties, making it difficult to tweak values or debug complex data structures in the editor.
  * *Solution:* Used standard `List<T>` structures or custom serialization workarounds to ensure data was visible, editable, and trackable in the Inspector.
* **Problem 9: Door Rotation Errors (Pivots)**
  * *Description:* Imported house assets had incorrectly placed pivot points, causing doors to rotate into walls when opened instead of swinging around the door frame.
  * *Solution:* Developed a custom "Hinge System" to mathematically pivot the door around an invisible, code-generated hinge point rather than relying on the flawed 3D model pivot.
* **Problem 10: Version Control Syncing (UVC & Git)**
  * *Description:* Syncing Unity Version Control (Plastic SCM) with Git caused severe headaches, merge conflicts, and workflow disruptions.
  * *Solution:* Established strict commit rules, utilized dedicated feature branches, and relied primarily on UVC's internal branching and merging tools to manage the repository safely.

## Testing Description (Quality Assurance)

The game was tested iteratively and methodically:

* **Automatic Logging:** A custom `FileLogger` class was implemented. This captures all errors (Exceptions, Warnings, Errors) from the Unity console at runtime and writes them to a local `.txt` file. This allowed errors to be tracked even in the compiled build (outside the Unity Editor).
* **Manual Playtesting (Edge Cases):** Specific edge cases were systematically tested. This included stress tests such as rapidly spamming the Escape key (which initially opened multiple pause menus), switching inventory slots while riding the skateboard, and saving/loading while a seed was growing.
* **Version Control & Bugfix Branches:** Errors discovered on the main branch (`main`) during playtesting were isolated and fixed in separate hotfix branches (`bugfix-...`) via Unity Version Control. They were only reintegrated via a merge after successful local testing.

<div style="page-break-after: always;"></div>

## Gameplay Flow

When you start the game, you enter the Main Menu, where you can press Play, Settings, Saves, or Exit. In the Settings, you can dynamically change keybinds and adjust audio volumes.

The background story of why the player chooses this lifestyle is that they were kicked out of the HTL (Higher Technical Institute) because of alcohol.

Upon clicking "New Game," the player spawns with a Seed Detector and receives a popup or an intro quest. The Seed Detector is used to locate low-tier seeds hidden throughout the two forests. To get higher tier seeds he needs to talk to the dealer, who spawns at 1 of 6 different locations and get a higher ASP stage. To plant them, the player must visit the Hardware Store to buy pots, navigate to their run-down free house in the forest, and place the pots using a dynamic layer-mask hologram preview.

Once the seeds are planted, they grow until a weapon spawns. The player can equip the weapon (utilizing a universal TAB-key inventory system) or head to the Seller at the jewelery store to sell their stock to the Buyer for money and ASP. If the player wants to buy a magazine or bullets he needs to go behind the gas station, where two sellers are waiting for him.

Throughout this loop, the player must evade hostile police forces patrolling the map. For crossing the map faster the player gets a skateboard at the start of the game. If the player gets hurt, he can buy heal at the hospital. If the player is killed, a death screen appears, and they will respawn at their designated bed. The player can save their game state—including their inventory, weapon attachments, and placed world objects—via the Pause Menu at any time.

<div style="page-break-after: always;"></div>

## Ideas

### Must have:
* 1 Character/Player/Bean
* 1 Map (including a Starter House, Forest, Dockyard, and Hardware Store)
* Weapons (e.g., MP5, Glock) and Tiers
* Weapon Attachments (Muzzles, Red Dot Scopes, Picture-in-Picture Scopes)
* Ammo/Magazine Mechanics (Chamber system and limited ammo limiters)
* Dealer/Buyer at the Dockyard (selling Guns)
* 6 Seeds and 3 Tiers (Dynamic ground spawning)
* Pot types and a dynamic Placables system (hologram previews)
* Storage Chests for item management
* 1 Seed Detector
* 1 Skateboard with momentum physics
* Livable buildings with respawn Beds
* Inventory System (Hotbar, main inventory, and TAB keybind)
* Player Stats UI (Health, Money, and XP bars)
* Hardware Store (buying Seeds and Pots)
* Hostile NPCs / Cops that track the player

### Nice to have:
* Sidequests
* Skins
* Gambling
* Intro quest
* More Weapons and tiers
* More Shops

<div style="page-break-after: always;"></div>

## Task Distribution:
| Manuel | Peter | Chat GPT | Both |
|------------------------------|-------------------------|----------------------|-------------------|
| Interactables class | Skateboard physics | Teaching us Unity | Player subclassing|
| Entity class & Hostile Logic | Player Movement | Logo | Settings |
| Weapon Attachments & Scopes | Map Building & Assets | | Serialization |
| Weapon Mags, Ammo & Visuals | Pots, Storage & Placables | | NPCs |
| Inventory Backend & Stacking | Store/Buyer UI & Logic | | Dealer |
| Seed Detector & Ground Seeds | UI for all Menus | | Money system |
| Settings & Pause Menu Backend | Livable Buildings & Beds | | XP (ASP) |
| Save System / Serialization | NPC Spawns & Paths | | |
| Audio Implementation | Door Hinges & Scaling | | |

## Project Tracking

To see what tasks are left and what we are currently working on, check out our live ClickUp boards:
* **[Timeline / Current Tasks (Zeitplan)](https://sharing.clickup.com/90121686659/c/h/2kxuqkm3-572/d9f5cb2e060f7f2)**
* **[Overall Progress (Gesamt)](https://sharing.clickup.com/90121686659/b/h/6-901217601738-2/300ba4dcfa5d32d)**

<div style="page-break-after: always;"></div>

## Sketches:

![alt text](Images/map.png)
![alt text](Images/Gameplay.png)
![alt text](Images/Pflanze.png)
![alt text](Images/SeedKaufen-1.png)
![alt text](Images/Settings-1.png)
![alt text](Images/MainMenu-1.png)
![alt text](Images/image.png)

