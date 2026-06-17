# 🗡️ C# Platformer Game

A 2D side-scrolling action platformer built with C# and WinForms as a university project.

## 📖 About

A full-featured 2D game with a hero character, multiple enemy types, levels, ladders, a health system, collectible bonuses, and boss encounters — all built using GDI+ rendering in Windows Forms.

## 🛠️ Tech Stack

- **Language:** C#
- **Framework:** .NET (WinForms)
- **Rendering:** GDI+ double-buffering
- **IDE:** Visual Studio

## ✨ Features

- Smooth double-buffered rendering
- Hero movement, jumping, and combat
- Multiple enemy types: lizard, medusa, wolf, dragon, boss
- Health system with lives and collectible bonuses
- Damage & HP bonus pickups + key collectibles
- Elevator/ladder mechanics
- Animated game-over and win sequences
- Intro screen and title screen
- Multi-level progression with a Final Boss

## 🚀 Getting Started

### Prerequisites
- Windows OS
- Visual Studio with .NET Framework 4.7.2+

### Build & Run
1. Clone the repository
   ```bash
   git clone https://github.com/MB1382005/csharp-platformer-game.git
   ```
2. Open the project in Visual Studio
3. Make sure asset images are in the correct `bin/Debug/` subfolders (see **Assets** below)
4. Press **F5** to build and run

## 📁 Project Structure

```
csharp-platformer-game/
├── Form1.cs                  # Main game logic
├── Form1.Designer.cs         # WinForms designer layout
├── Program.cs                # Entry point
├── App.config                # App configuration
└── assets/
    ├── backgrounds/          # Background images
    ├── sprites/              # Character and object sprites
    ├── bonuses/              # Bonus item images
    └── gameover/             # Animated game-over frames
```

## 🎓 Course

University C# Programming Course Project
