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

We want to program a game in the **Unity Engine** using assets from the Unity Asset Store. All assets we use are free with Unity licenses.

## Game Explanation

The game is a Unity game that is somewhat inspired by Schedule 1. The main difference is that the player doesn't grow normal plants, but rather grows weapons from seeds.

At the beginning, the player doesn't have easy access to good seeds. Low-tier seeds can be found in the world using a Seed Detector. Higher seed tiers can be bought later from a Dealer once you have collected enough ASP and unlocked new tiers.

Found or bought seeds can be planted in pots. After a certain growth period, a weapon emerges from it. This weapon already has one bullet in the chamber. However, magazines and additional ammunition must be purchased separately from the Dealer.

The harvested weapons can either be kept and used by the player or sold to a Dealer. By selling them, you get money and ASP, which you can use to afford better equipment, ammo, magazines, or new seeds. The magazine is already built into the weapon, but the bullets must be in your inventory, and you cannot sell them.

Besides money, there is also ASP (American Support Points), which works like an XP system. With enough ASP, the player can unlock better seed tiers at the Dealer. This allows you to get stronger weapons and earn more money.

The goal of the game is to collect as much money and ASP as possible, unlock better seeds, get stronger weapons, and continuously expand your possibilities.

<div style="page-break-after: always;"></div>

## Gameplay Flow

When you start the game, you should enter the Main Menu, where you can press Settings, Play, Saves, or Exit. In the Settings, you should be able to change keybinds and audio.

The background story of why the player chooses this lifestyle is that they were kicked out of the HTL (Higher Technical Institute) because of alcohol.

A player should get a popup or an intro quest to unlock the Seed Detector and use it to find low-tier seeds. When you find seeds, you can plant them and harvest weapons. You can keep the weapons or sell them to a Dealer.

When you have enough ASP, you unlock new seed tiers at the Dealer. The goal is to collect as much money and ASP as possible.    

<div style="page-break-after: always;"></div>

## Ideas

### Must have:
* 1 Character/Player/Bean
* 1 Map
* 6 Weapons and 3 Tiers
* Ammo/Magazine: 2 Types per Weapon
* Dealer (buying Seeds and selling Guns)
* 6 Seeds and 3 Tiers
* 2 Pot types
* 1 Seed Detector
* 1 Skateboard
* 3 Livable buildings
* Inventory
* 1 Hardware Store

### Nice to have:
* Normal human NPCs and Enemies like Cops
* 1 Dockyard (Gun selling place) to allow limited sales at the Dealer
* Sidequests 
* Skins
* Gambling
* Intro quest
* More Weapons and tiers
* More Shops

<div style="page-break-after: always;"></div>

## Task Distribution:
|            Manuel            |           Peter       |       Chat GPT       |     Both      |
|------------------------------|-----------------------|----------------------|---------------|
| Interactables class          | Skateboard            | Teaching us Unity    | Player        |
| Entity class                 | Player Movement       | Logo                 | Settings      |
| Merge Player Subclasses      | Logging/Debugging     |                      | Serialization |
| Weapon Mags and Ammo         | Pots and Plants       |                      | NPCs          |
| Weapon Attachments           | Store                 |                      | Dealer        |
| Inventory                    | Map                   |                      | Money system  |
| Seed Detector                | Livable Building      |                      | XP (American Support Points ASP) |
| Settings Backend             | Main Menu             |                      |               |
| Pause Menu Backend           | UI for all Menus      |                      |               |

<div style="page-break-after: always;"></div>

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