# 🧮 Maths Game — 10 calculs en console

![C#](https://img.shields.io/badge/C%23-512BD4?logo=csharp&logoColor=white) ![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white) ![Console](https://img.shields.io/badge/Interface-Console-333333)

[Français](#français) · [English](#english) · [Profil GitHub / GitHub profile](https://github.com/Owen-code-cityzen)

## Français

Ce jeu de calcul mental pose dix questions aléatoires en console. Il s’agit d’un exercice d’apprentissage de la programmation procédurale en C#.

### Fonctionnalités

- Génère deux nombres de 1 à 10 et choisit une addition, une soustraction ou une multiplication pour chaque question. Les questions peuvent se répéter.
- Redemande la saisie si elle ne représente pas un entier ; une réponse numérique incorrecte passe à la question suivante.
- Affiche le nombre de bonnes réponses sur 10 et des messages de fin selon le score.

### Technologies et prérequis

C# et .NET 8 ; aucune dépendance NuGet externe déclarée. Installer le [SDK .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0) et Git.

### Installation et exécution

```bash
git clone https://github.com/Owen-code-cityzen/Maths-Game-CSharp.git
cd "Maths-Game-CSharp/Jeu_De_math"
dotnet run --project "Jeu_De_math.csproj"
```



### Exemple en console

Extrait illustratif : les valeurs aléatoires et les saisies varient.

```text
Question 1 / 10
Combien font 3 + 4 ?

7
Bravo !
Question 2 / 10
Combien font 8 - 5 ?

2
Mauvaise réponse, essaie un autre.
...
```

### Structure du projet

```text
├── Jeu_De_math.sln
├── Jeu_De_math/
│   ├── Jeu_De_math.csproj
│   └── Program.cs
└── README.md
```

### Concepts mis en pratique

Boucles, conditions, méthodes, énumération `Operateur`, nombres aléatoires et gestion des exceptions de saisie.

### Perspectives d’amélioration

Ajouter des tests, un choix de difficulté et des messages de fin plus encourageants ; revoir le calcul de la « moyenne », actuellement une division entière du score par deux.

---

## English

This console mental-math game asks ten randomly generated questions. It is a C# procedural programming exercise.

### Features

- Draws two numbers from 1 to 10 and selects addition, subtraction, or multiplication for each question. Questions may repeat.
- Requests another input when the answer is not an integer; an incorrect integer moves on to the next question.
- Displays the number of correct answers out of 10 and end-of-game messages based on the score.

### Technologies and prerequisites

C# and .NET 8; no external NuGet package is declared. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and Git.

### Installation and execution

```bash
git clone https://github.com/Owen-code-cityzen/Maths-Game-CSharp.git
cd "Maths-Game-CSharp/Jeu_De_math"
dotnet run --project "Jeu_De_math.csproj"
```



### Console example

Illustrative excerpt: random values and inputs vary. The program's prompts are in French.

```text
Question 1 / 10
Combien font 3 + 4 ?

7
Bravo !
Question 2 / 10
Combien font 8 - 5 ?

2
Mauvaise réponse, essaie un autre.
...
```

### Project structure

```text
├── Jeu_De_math.sln
├── Jeu_De_math/
│   ├── Jeu_De_math.csproj
│   └── Program.cs
└── README.md
```

### Concepts practised

Loops, conditionals, methods, the `Operateur` enum, random numbers and input exception handling.

### Possible improvements

Add tests, difficulty selection and more encouraging end messages; revisit the “average”, currently calculated using integer division of the score by two.

---

Projet d’apprentissage par [Owen-code-cityzen](https://github.com/Owen-code-cityzen) · Learning project by [Owen-code-cityzen](https://github.com/Owen-code-cityzen)
