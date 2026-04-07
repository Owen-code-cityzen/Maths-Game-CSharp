# 🧮 Math Game (C# Console)

An interactive mental math game developed in C# that runs directly in the console. This project was built as an exercise to learn procedural programming and user input handling.

## 🚀 Features

* **Random Generation:** The program generates 10 unique math questions per game. The numbers drawn are between 1 and 10.
* **Varied Operations:** Uses an `enum` to randomly select the mathematical operator among:
  * Addition (`+`)
  * Subtraction (`-`)
  * Multiplication (`*`)
* **Robust Input Validation:** The game securely handles typing errors (letters, special characters) using `try...catch` blocks. The user is prompted to try again until a valid integer is entered.
* **Scoring System:** The program calculates the player's average and displays a customized end-game message based on the results (ranging from "Excellent!" to "Go back to primary school!").

## 🛠️ Technologies Used

* **Language:** C#
* **Environment:** .NET Console Application
* **Concepts Practiced:** Loops (`for`, `while`), Conditions (`if/else`), Enumerations (`enum`), Random number generation (`Random`), Exception handling (`try/catch`).

## 🎮 How to Play

1. Make sure you have the .NET SDK installed on your machine or use Visual Studio.
2. Clone this repository to your local machine:
   ```bash
   git clone [https://github.com/Owen-lab/Jeu_De_math.git](https://github.com/Owen-lab/Jeu_De_math.git)
