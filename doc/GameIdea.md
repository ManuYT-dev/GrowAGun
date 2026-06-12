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
