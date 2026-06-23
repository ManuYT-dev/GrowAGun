# Name: GrowAGun

## Table of Contents

- [Name: GrowAGun](#name-growagun)
  - [Table of Contents](#table-of-contents)
  - [Introduction](#introduction)
  - [Game Explanation](#game-explanation)
  - [Gameplay Flow](#gameplay-flow)
  - [Ideas](#ideas)
    - [Must have:](#must-have)
    - [Nice to have:](#nice-to-have)
  - [Task Distribution](#task-distribution)
  - [Project Tracking](#project-tracking)
  - [Sketches](#sketches)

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

* **Problem 1: Skateboard Collision and Glitches**
  * *Description:* The original skateboard movement utilized Rigidbody physics. This caused the player to glitch through walls at high speeds, and dimensions would distort when mounting or dismounting.
  * *Solution:* Switched to the Unity `CharacterController`. A custom momentum script was written to calculate acceleration and braking distances, while the engine cleanly handles physical collisions.
* **Problem 2: Door Rotation Errors (Pivots)**
  * *Description:* The imported house assets sometimes had incorrectly placed pivot points, causing doors to rotate into walls when opened instead of swinging around the door frame.
  * *Solution:* Developed a custom "Hinge System". Instead of rotating the 3D model directly, an invisible hinge point is generated via code, around which the model is mathematically correctly pivoted.
* **Problem 3: UI Scaling and Crouching**
  * *Description:* When the player crouched, the scaling of the items in their hand and the hologram preview for placing pots unintentionally changed.
  * *Solution:* Restructured the player hierarchy in the Unity Inspector. The first-person camera and UI hand were separated from the physical collider, ensuring that scaling the hitbox no longer affects visual elements.

## Testing Description (Quality Assurance)

The game was tested iteratively and methodically:

* **Automatic Logging:** A custom `FileLogger` class was implemented. This captures all errors (Exceptions, Warnings, Errors) from the Unity console at runtime and writes them to a local `.txt` file. This allowed errors to be tracked even in the compiled build (outside the Unity Editor).
* **Manual Playtesting (Edge Cases):** Specific edge cases were systematically tested. This included stress tests such as rapidly spamming the Escape key (which initially opened multiple pause menus), switching inventory slots while riding the skateboard, and saving/loading while a seed was growing.
* **Version Control & Bugfix Branches:** Errors discovered on the main branch (`main`) during playtesting were isolated and fixed in separate hotfix branches (`bugfix-...`) via Unity Version Control. They were only reintegrated via a merge after successful local testing.

<div style="page-break-after: always;"></div>

## Gameplay Flow

When you start the game, you enter the Main Menu, where you can press Play, Settings, Saves, or Exit. In the Settings, you can dynamically change keybinds and adjust audio volumes.

The background story of why the player chooses this lifestyle is that they were kicked out of the HTL (Higher Technical Institute) because of alcohol.

Upon clicking "New Game," the player spawns with a Seed Detector and receives a popup or an intro quest. The Seed Detector is used to locate low-tier seeds hidden throughout the environment. To plant them, the player must visit the Hardware Store to buy pots, navigate to their run-down free house in the forest, and place the pots using a dynamic layer-mask hologram preview.

Once the seeds are planted, they grow until a weapon is ready to harvest. The player can equip the weapon (utilizing a universal TAB-key inventory system) or head to the Dockyard to sell their stock to the Buyer for money and ASP.

Throughout this loop, the player must evade hostile police forces patrolling the map. If the player is killed, a death screen appears, and they will respawn at their designated bed. The player can save their game state—including their inventory, weapon attachments, and placed world objects—via the Pause Menu at any time.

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

<div style="page-break-after: always;"></div>

## UML:

@startuml
'--- Layout Settings for A4 ---'
page 1x1
skinparam pageMargin 10
left to right direction

skinparam classAttributeIconSize 0
skinparam backgroundColor white

' Set scaling to ensure it fits A4 height
skinparam nodesep 30
skinparam ranksep 80

class NoParent <<(U,#FF0000)>> {
  Classes with no Parent
}

class ScriptableObject <<(U,#00FFFF)>> {
  Baseclass from Unity
}

class MonoBehaviour <<(U,#00FFFF)>> {
  Baseclass from Unity
}


'<!-- MonoBehaviour -->'

class Entity {
  # Health: float
  - itemSocket: Transform
  + currentItem: Item {get; private set}
  + TakeDamage(): void
  + HoldItem(): void
  + DropItem(): void
}

class Interactable {
  + holdDuration: float
  # textHeightOffset: float
  # InteractionText: string {get; set;}
  - canvasObj: GameObject
  - progressBar: Image
  - Timer: float {get; set;}
  - playerInRange: bool
  - ToggleInteraction: bool
  - player: Entity
  + ShowText(): void
  + HideText(): void
  # Interact(interactionEntity: Entity): void {abstract}
  - UpdateUIOrientaion(): void
  - HandleInput(): void
  - CreateUIPrompt(): void
}

class Inventory {
  - Hotbar: Item[]
  - ItemLocation: Transform
  - entity: Entity
  - current_idx: int
  + Start(): void
  + Update(): void
  + Instantiate(HotbarSlots: int, CreateInventoryLocation: bool): void
  + AddItem(newItem: Item): void
  + EquipItem(idx: int): void
  + KeyHandler(): void
}

class CharacterControlMovement {
  - FPCamera: Camera
  - fallspeed: float
  - cur_speed: float
  - xRotation: float
  - moveInput: Vector2
  - CharacterController: CharacterController
  - Start(): void
  - Update(): void
  + Instantiate(camera: Camera, CreateCharacterController: bool): void
  - Movement(): void
  + Lookaround(lookInput: Vector2): void
  - AddKeybinds(): void
  - Look(context: InputAction.CallbackContext): void
  - Movement(context: InputAction.CallbackContext): void
  - Jump(context: InputAction.CallbackContext): void
  - Sprint(context: InputAction.CallbackContext): void
  - Crouch(context: InputAction.CallbackContext): void
}

class Player {
  - FPCamera: Camera
  - inventory: Inventory
  - characterControlMovement: CharacterControlMovement
  - Awake(): void
}

class MainMenu {
  - gameSceneName: string
  + Play(): void
  + Continue(filepath: string): void
  + Settings(): void
  + Quit(): void
}

class PauseMenu {
  + pauseMenuUI: GameObject
  - isPaused: bool
  + Resume(): void
  + Pause(): void
  + Save(): void
  + QuitGame(): void
}

class NPC {
  - walkingSpeed: float
  - walkingPath: Vector3[]
  - shootAt: bool
  - currentIdx: int
  - reachedEnd: bool
  - Start(): void
  - Update(): void
  + TakeDamage(): void
  + Instantiate(Speed: float, Path: Vector3[]): void
  - Walk(): void
  - Wait(time: float): void
  - gettingShot(): Task<>
  - Despawn(): void
}

class WorldItem {
  + IsOnGround: bool {get; set;}
  + IsEquipped: bool
  + Item: Item

  + EventInteract: Action<Entity>
  + EventEquip: Action<Transform>
  + EventUnEquip: Action
  + EventPickup: Action
  + EventDrop: Action
  + EventUpdate: Action<Gameobject>
  + Equip(Hand: Transform): void
  + UnEquip(): void
  + Pickup(): void
  + Drop(): void
  + Hide(): void
  + Show(): void
  # Interact(interactionEntity: Entity): void
}

class GroundSeed {
  + FlagUp: bool
  - position: Vector3
  - playerInRange: bool
  - putFlagUp(): void
  - changePosition(): void 
}

class Flag {
  + FlagUp: bool
  - position: Vector3
  # Interact(interactionEntity:Entity): void
  + Hide(): void
  + Show(): void
}

class Merchant {
  # buyables: List<Item>
  # UIPage: GameObject
  + TryBuyItem(out item: Item): bool
  - ShowUI(): void
  - HideUI(): void
}

class Door {
  - opened: bool = false
  # Interact(interactionEntity: Entity): void
  - UpdateDoorState(): void
}


'<!-- Items -->'

class Item {
  + itemID: string
  + itemName: string
  + itemIcon: Sprite

  + amount: int
  + maxStackSize: int
  + price: int
  + canBeDropped: bool
  + isStackable: bool
  + itemObject: WorldItem?
  + itemPrefab: GameObject?
  + CreateWorldItem(): void
  # OnUpdate(owner: GameObject): void {virtual}
}

class Weapon {
  + WeaponSettings: WeaponScriptable
  - fpcamera: Camera
  - magazine: Magazine
  - bullet_spawn: Transform
  - lastShoot: float
  - isShooting: boo
  # OnUpdate(owner: GameObject): void {override}
  - InitiateInputs(): void
  - Shoot(): void
}

class Skateboard {
  - default_acceleration: float = 6f
  - max_speed: float = 25f
  - player: Entity
  - foot: Transform
  - hand: Transform
  - moving: bool
  - vector2: Vector2

  + Skateboard(): void
  # OnUpdate(owner: GameObject): void {override}
  - Movement(): void
  + PlayerInputsUseCases(): void
  + Use(): void
}

class Samendetektor {
  + SeedsInGround: List<GroundSeed>
  - CurrentLocation: Vector3
  # OnUpdate(): void
  - updateIndicator(): void
}

class Seed {
  + planted: bool
  + stage: float
  + planttime: float
  + TryPlant(): bool
  + Grow(): void
  + Harvest(): Item
  
}

class Pots {
  + HasSeed: bool
  + Placed: bool
  + Placable: bool
  - placeableareas: layerMask
  - potHologramObject: GameObject
  - redMaterial: Material
  - greenMaterial: Material
  # onUpdate(): void
  + HologramPreview(): void
  + Place(): void
}


'<!-- Scriptable Objects -->'

class MerchantScriptable {
  + shopItems: List<Item>
  + currentPosition: Vector3 {get; private set;}
  + UIPage: GameObject
  - positions: Vector3[]
  + newPosition(): void
}

class SeedScriptable {
  + growthTime: float
  + returnItem: Item
  + prefab: GameObject
}

class WeaponScriptable {
  + shootInterval: float
  + fullAuto: bool
  + hitLayers: LayerMask
  + BulletType: Bullet
}


'<!-- No Parent -->'


class Magazine {
  + MaxAmmo: int {get; private set}
  + AmmoLeft: int {get; private set}
  + AnyAmmoLeft: bool {get}
  + MagazineFull: bool {get}
  + AmmoType: Bullet {get; private set}
  + Magazine(maxAmmo: int, startAmmo: int, ammoType: Bullet)
  + TakeBullet(): Bullet?
  + TryTakeBullet(out value: Bullet): bool
  + Refill(ammoAmount: int, ammoType: Bullet): int
}

class Bullet {
  + Damage: float {get; private set}
  + MaxDistance: float {get; private set}
  + Bullet(damage: float, maxDistance: float)
  + Shoot(origin: Vector3, direction: Vector3, mask: int, query: QueryTriggerInteraction): void
}

class FileLogger {
  - logFilePath: string
  - HandleLog(logString: string, stackTrace: string, type: LogType): void
}

class IDToObject <<(S,#FF7700)>> {
  {static} + GetObject(itemID: string): WorldItem?
  {static} + TryGetObject(itemID: string, out WoldItem? item): bool
  - IDExists(itemId: string): bool
}

class GlobalVariables <<(S,#FF7700)>> {
  {static} + Gravity: float = 9.81
  {static} + DefaultSpeed: float = 5
  {static} + Jumpheight: float = 3
  {static} + DPI: float = 15
  {static} + SeedsplacementsInGround: List<Vector3>
}

class GlobalSystem <<(S,#FF7700)>> {
  {static} - Initialize(): void
}

class InputHandler <<(S,#FF7700)>> {
  {static} + Controls: InputSystem_Actions
  {static} + Player: InputSystem_Actions.PlayerActions
  {static} + UIActions: InputSystem_Actions.UIActions
  {static} + init(): void
  {static} + Enable(): void
  {static} + Disable(): void
}

class Serializer <<(S,#FF7700)>> {
  {static} + filePath: string
  {static} + savingGroundItems: List<Item>
  {static} + savingInventory: Inventory
  {static} + savingPlayer: Player
  {static} + init(file: string)
  {static} + Load()
  {static} + Save()
}


'<!-- Arrows -->'


MonoBehaviour <|-- Interactable
MonoBehaviour <|-- Entity
MonoBehaviour <|-- Inventory
MonoBehaviour <|-- CharacterControlMovement
MonoBehaviour <|-- MainMenu
MonoBehaviour <|-- PauseMenu
MonoBehaviour <|-- GroundSeed

Entity <|-- Player
Entity <|-- NPC

Interactable <|-- WorldItem
Interactable <|-- Merchant
Interactable <|-- Flag
Interactable <|-- Door

Item <|-- Weapon
Item <|-- Skateboard
Item <|-- Samendetektor
Item <|-- Seed
Item <|-- Pots

ScriptableObject <|-- MerchantScriptable
ScriptableObject <|-- SeedScriptable
ScriptableObject <|-- WeaponScriptable

NoParent -- Item
NoParent -- Magazine
NoParent -- Bullet
NoParent -- InputHandler
NoParent -- GlobalVariables
NoParent -- GlobalSystem
NoParent -- FileLogger
NoParent -- Serializer
NoParent -- IDToObject

@enduml