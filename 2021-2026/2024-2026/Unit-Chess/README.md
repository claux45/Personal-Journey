# ♟️ Scacchi - C# WinForms Game

A complete Chess game developed in C# using Windows Forms, featuring multiple game modes, full chess rules, and a basic AI opponent.

---

## 🎮 Game Modes

The game includes two main modes:

### ⚔️ Match Mode
- Classic chess game
- Player vs Player or Player vs Bot
- Full rule enforcement

### 🏆 Finals Mode
- Special game mode with final-stage logic
- Designed for endgame scenarios or structured matches

---

## 🚀 Features

- Full chess rules implementation
  - Castling
  - En Passant
  - Pawn Promotion
  - Check / Checkmate detection
- Basic AI opponent (bot)
- Graphical board interface (WinForms)
- Piece movement validation
- Custom UI screens (menus, match, finals, promotion)
- Organized game state management

---

## 🧠 Project Structure

- PieceClasses/ → chess logic (King, Queen, Pawn, etc.)
- FormGameChess → main gameplay UI
- FormMatch → match mode selection/game logic
- FinalsForm / GameFinalsForm → finals mode system
- PromotionForm → pawn promotion system
- GameState.cs → game rules and state control
- Resources/ → images and assets

---

## 🛠️ Technologies

- C#
- .NET Framework
- Windows Forms (WinForms)
- Object-Oriented Programming (OOP)

---

## ▶️ How to Run

1. Clone repository:
```bash
git clone https://github.com/claux45/Scacchi.git
Open:
Scacchi.sln
Run project in Visual Studio
👨‍💻 Author

Claudio

📌 Notes

This project was created to practice:

OOP design
game logic
UI development in WinForms
structured software architecture
