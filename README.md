# 1v1 Fighting Game (Rock–Paper–Scissors Combo System)

A **1 vs 1 fighting game** developed with **Unity (C#)**, based on an extended  
**Rock–Paper–Scissors** combat system with **combo attacks**, **data structures**, and **JSON-driven gameplay logic**.

This project was created as a **study assignment**, focusing on **game logic**, **algorithms**, and **data structure usage**, while also implementing a clear and playable UI.

---

## 🎮 Gameplay Overview

- Player selects a character
- Player and computer fight using:
  - 🪨 Rock
  - 📄 Paper
  - ✂️ Scissors
- Attacks follow classic RPS rules:
  - Rock beats Scissors
  - Scissors beats Paper
  - Paper beats Rock
- If a sequence of attacks matches a predefined **combo**, an **additional attack** is triggered
- Each character has **unique combo combinations**

---

## 🧩 Key Features

### 🧍 Character System
- Multiple selectable characters
- Each character has:
  - Unique combo attack combinations
  - Individual attack logic
- Character data is loaded from **JSON files**

### ⚔️ Combat Mechanics
- Three base attack types (Rock / Paper / Scissors)
- Combo system inspired by fighting games (e.g. Mortal Kombat, Street Fighter)
- At least **3 combo combinations per character**
- Combo is interrupted if the player takes damage

### 🔁 UNDO System
- Player can use **UNDO once per fight**
- Reverts the battle state **1–3 steps back**
- Implemented using a **stack (LIFO)** data structure

### 🧠 Computer AI
- Computer selects attacks automatically
- Can use:
  - Random selection
  - More advanced logic (depending on configuration)

### ❤️ Health System
- Player and AI have health points
- Health decreases based on attack effectiveness and combos
- Game ends when one player reaches 0 HP

---

## 🗂️ Data Structures Used

This project **explicitly uses required data structures** via libraries:

- **Queue**
  - Used to store player attack inputs for combo detection
- **Stack**
  - Used for UNDO functionality (battle state history)
- **Singly Linked List**
  - Stores characters and their combo combinations loaded from JSON
- **Doubly Linked List**
  - Stores match history (who played vs whom and who won)

---

## 📁 Data Storage (JSON)

- **Characters & Combos**
  - Stored in `.json` files
  - Loaded at runtime
- **Fight History**
  - Stored in a separate `.json` file
  - Saved after each match

---

## 🧾 Game Menu Structure

### ▶️ Play
- Select a character
- Choose attacks
- Exit fight and return to main menu

### ⚙️ Settings
- At least **3 configurable options**

### 📜 Fight History
- Displays past matches
- Shows:
  - Player vs Computer
  - Winner
- Data stored in a doubly linked list

### ❌ Exit
- Closes the game

---

## 🖥️ User Interface

- Player controls and health are **always visible**
- Clear feedback during combat:
  - Selected attacks
  - Combo execution
  - Damage dealt
  - Winning attack per round
- Designed for clarity and readability

---

## 🛠️ Technologies Used

- **Unity**
- **C#**
- **JSON**
- Built-in and custom **data structure libraries**

---
https://github.com/user-attachments/assets/e0d28f4f-6ad8-4ed3-967b-9c52dd5a7c67
