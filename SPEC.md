# Project: Word Search Puzzle (C# Windows Forms, .NET)

Build a complete, working, polished Word Search game for a class arcade showcase.
Define the form and all controls in code (no reliance on the Designer) so the project
is self-contained and compiles cleanly. Keep code modular and readable.

## Gameplay
- A grid of letters (e.g. 10x10) containing several hidden words placed horizontally,
  vertically, and/or diagonally; remaining cells filled with random letters.
- A visible list of the words the player must find.
- Player selects a run of cells (click first cell, click last cell) to guess a word.
- Correct words get marked as found (highlight + cross off the list). Win when all found.

## HARD REQUIREMENTS — every one must be satisfied
1. At least TWO custom classes:
   - A `Player` class (e.g. name, score, words found).
   - One more class that fits the game (e.g. `WordSearchGrid` or `Puzzle`).
2. ALL non-static fields must be `private`.
3. Properties for outside access, and they must include:
   - at least ONE auto-implemented property, AND
   - at least ONE full property with a backing field and VALIDATION logic in the setter
     (e.g. score can't go negative; name can't be empty).
4. At least TWO constructors in ONE of the classes (e.g. a default and a parameterized one).
5. Use at least TWO string methods taught in an intro course, EXCLUDING Concat
   (e.g. ToUpper, Substring, Contains, IndexOf, Replace, Split, Trim). Comment where each is used.
6. The form must contain at least FIVE controls (e.g. Label, Button, TextBox, ListBox,
   a Panel/TableLayoutPanel holding the letter grid).
7. Use one or more MessageBoxes to show: how to play + a short note on why I like this game.
   (Leave the "why I like it" text clearly marked as a TODO for me to fill in myself.)
8. At least TWO event handlers (e.g. a "New Game" button click, a grid-cell click).

## Style
- Clean, commented, modular code. A pleasant, readable UI laid out with care.