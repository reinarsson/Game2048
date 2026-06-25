# 2048

The game 2048, implemented in C#.

## Rules

- **Win** — reach a tile value of 2048.
- **Lose** — no more moves are possible.
- You can move in 4 directions: up, down, left, right.

## Move

A move consists of a **slide** and a **merge**:

1. Numbers slide in the selected direction, starting from the beginning, across empty cells until they reach another number.
2. Equal numbers are then merged, starting from the destination and working back towards the beginning. Each tile can only merge once per move.

### Example

A move up slides all numbers up, starting from the bottom (the beginning), as long as the cell above is empty. Equal numbers are then merged starting from the top (the destination).

## Spawn

- **Initial board** — each row independently has a 50% chance of getting two `2`s at random columns, otherwise it stays empty, with at least one row always guaranteed to get two `2`s. Total count ranges from 2 (one row) to 8 (all four rows).
- **Each move** — a `2` (75% chance) or `4` (25% chance) is spawned at a random empty cell on the board.

## Playing in the console

Run the console front-end from the repo root:

```bash
dotnet run --project src/GameConsole
```

Controls:

| Key(s)              | Action            |
|----------------------|--------------------|
| Arrow keys / WASD     | Move               |
| `H`                   | Show a hint        |
| `Q` / `Escape`        | Quit               |

The board redraws after every move. Pressing `H` prints a suggested direction (see below) without playing it for you, you still choose whether to take it. The game ends with a win/lose message once a tile reaches 2048 or no more moves are possible.

## Assumptions

The initial board's `2` count is random per row: each row independently has a 50% chance of getting two `2`s at random columns, otherwise it stays empty. At least one row is always populated and two `2`s in every row is the maximum case.

The game has no score; win/lose is purely about reaching 2048 versus running out of moves. The highest tile on the board is the player's progress indicator. `Advisor` still tracks score gain internally, but only as a tiebreak between otherwise-equal moves (see below).

## Architecture

The engine is UI agnostic: game logic lives in `Engine`, a pure library with no UI or console dependencies, with `GameConsole` as a separate, swappable front-end that depends on it.

The hint feature follows the same pattern. Consumers depend on the `IMoveAdvisor` interface, not `ExpectimaxMoveAdvisor` directly; `GameConsole.Program` has a single line that names the concrete class. Porting in a different advisor (for example a Monte Carlo search) means writing a class that implements `IMoveAdvisor` and changing that one line, and nothing else in the codebase needs to know.

## How the move advisor works

The hint feature is powered by `Advisor`, which searches a few moves ahead using **[Expectimax](https://en.wikipedia.org/wiki/Expectiminimax)**, an algorithm for game trees where outcomes involve chance, alternating between turns you control and random turns you don't. That fits 2048 well: each round alternates between a decision you control (which direction to move) and a random event you don't (a tile spawning with real 75%/25% odds).

`ExpectimaxMoveAdvisor.SuggestMove(board)` tries each of the 4 directions where it's actually possible to move, then recursively looks ahead by alternating two kinds of turns:

- **Your turn** (maximize) — among the legal moves, take the one with the highest score.
- **Spawn turn** (expected value) — average over every possible tile spawn (which empty cell, 2 or 4), weighted by its real probability, rather than assuming the best or worst case.

This alternation continues for a fixed number of plies, called the search **depth** (3 by default). Each ply is one decision point: either you choose a move and take the best score, or chance picks a spawn and averages the scores by probability. This continues until depth runs out, at which point a heuristic score is computed directly instead, since searching all the way to an actual game-over isn't feasible. The very first direction choice is evaluated directly, outside this recursion, rather than counted against the depth budget.

The heuristic score doesn't evaluate moves directly — it evaluates how good a *board* looks. Since every candidate move leads to a different board, scoring the resulting board is what lets the search compare moves: the move whose board scores highest, after looking ahead through the chance/your-turn alternation, is the one suggested. It adds the following (each multiplied by a pre-determined weight):

+ `Board.EmptyCells().Count`: how many cells are still empty (more room to maneuver),
- `MonotonicityPenalty`: how "ordered" each row/column is toward one direction, increasing or decreasing (easier to merge later),
- `SmoothnessPenalty`: how close in value neighboring tiles are (smoother boards merge more easily),
+ `log2(maxTileValue)`: a small bonus for the highest tile currently on the board.

If two top-level directions end up exactly tied on that search, a **score-gain tiebreak** kicks in: it prefers the move that merges more points this turn (the sum of the values produced by each merge, the same way classic 2048 scoring works) — used only to break ties between moves the search otherwise rates as equally good. The game itself doesn't track a running score; win/lose is purely about reaching 2048 versus running out of moves (see Rules above).

The default search depth (3) is tuned for real-time hints — it returns in well under 50ms. Searching deeper makes the advisor meaningfully stronger (an internal test plays full games at depth 4 and expects it to win at least one in ten) at a real cost: each extra ply multiplies the work, so depth 5 takes on the order of a minute per game rather than milliseconds. Everything runs locally against the existing game engine, with no external AI service.
