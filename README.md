# Turn-Based Card Combat (Unity)

<p align="center">
  <img src="Media/cards.gif" alt="Gameplay Demo" width="800"/>
</p>

> A Unity project showcasing a **turn-based card combat system** built with a flexible architecture using **Scriptable Objects** and smooth animations powered by **DOTween**.

---

## Overview

This project is a template/example of a turn-based combat system where players battle using cards.

The main objective is to demonstrate how to build a modular card system that allows new cards to be created without modifying the game's core logic.

For demonstration purposes, the project includes several cards inspired by the **Tarot Major Arcana**.

---

## Features

- Turn-based combat system.
- Card-based gameplay.
- Modular card architecture using **Scriptable Objects**.
- Smooth UI and gameplay animations using **DOTween**.
- Simple AI opponent that automatically plays a card each turn.
- Easily extendable card system.
- Example Tarot cards included.

---

## Card System

Each card is defined as a **Scriptable Object**, allowing every card to have its own:

- Name
- Description
- Artwork
- Mana/Energy cost
- Effects
- Animations
- Gameplay behavior

This architecture makes it possible to create entirely new cards directly from the Unity Editor without changing existing game logic.

---

## Enemy AI

The project includes a basic AI opponent that:

- Waits for its turn.
- Selects a card.
- Plays the selected card.
- Ends its turn automatically.

This serves as an example for implementing enemy turns in a turn-based card game.

---

## Animations

Animations are implemented using **DOTween**, providing smooth transitions for:

- Card movement
- Card selection
- Playing cards
- UI feedback
- Turn transitions

---

## Project Structure

```
Assets/
├── Animation/
├── Fonts/
├── Plugins/
├── Prefabs/
├── Resources/
├── Scenes/
├── Scripts/
│   └── Gameplay/
│       └── CardsBattle/
│           ├── Cards/
│           ├── CandleController.cs
│           ├── CardBehaviour.cs
│           ├── CardinputHandler.cs
│           ├── CombatTurnManager.cs
│           ├── EnemyHandManager.cs
│           ├── HandManager.cs
│           ├── PlayerHandManager.cs
│           ├── TarotCard.cs
│           └── ThrowCardController.cs
├── Settings/
├── Sprites/
├── TextMesh Pro/
├── Tilemap/
└── UI/
```

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/Pocoloco115/cards-battle-template.git
```

### 2. Open with Unity

Open the project using **Unity Hub** with the recommended Unity version:

> **Unity 6000.3.14f1**

This is the version used during development and is recommended to avoid compatibility issues.

---

## Dependencies

- Unity **6000.3.14f1**
- DOTween

If DOTween is not already configured, open:

```
Tools → DOTween Utility Panel
```

Then click:

```
Setup DOTween...
```

---

## Purpose

This repository is intended as a learning resource and template demonstrating:

- Turn-based combat architecture
- Scriptable Object workflows
- Card system design
- DOTween integration
- Basic enemy AI implementation

Feel free to expand the project with:

- More card types
- Status effects
- Deck building
- Multiple enemies
- Boss fights
- Visual effects
- Sound effects
- Multiplayer

---

## License

This project is provided for educational purposes. Feel free to modify and expand it for your own projects.