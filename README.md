# Connect the Dats

A mobile number-merge puzzle built in Unity. Drag across neighbouring dots of the same value to chain them;
release and the chain merges into a single dot whose value is the chain's total, rounded down to a power of
two. The board then drops and refills, and the run goes on until there are no legal moves left.

Inspired by the "connect and merge" genre of mobile puzzle games (2248, Connect the Pops).

## Features

- Drag-to-connect input with a live line, backtracking and a preview of the merge result
- Merge, gravity and refill, with input locked until the board has settled
- Legal-move detection; a shuffle button appears when the board is stuck, and a shuffle always leaves a move when one exists
- Board state saved between sessions (JSON in PlayerPrefs)
- Themes as ScriptableObjects (colours, optional sprites, background), switchable in game and remembered
- DOTween juice (pop in/out, landing squash, merge emphasis) and pitched sound effects
- Camera resizer for different phone aspect ratios

## Architecture

Unity 6 (6000.3) · C# · DOTween · Unity Test Framework

The game rules are plain C# with no Unity dependency. The scene layer reads the pointer, tells the rules
what the player did, and animates what changed.

```
Pointer ──▶ GridInputController ──▶ GameController ──▶ Board / LinePath   (rules, Core assembly)
                                          │
                                          └──▶ BoardView, LineView, LineIndicator, SoundManager, UIManager
```

| Path | Responsibility |
| --- | --- |
| `Scripts/Core/Board.cs` | The grid of values: merge, gravity, refill, shuffle, legal-move check, save data |
| `Scripts/Core/LinePath.cs` | The chain being drawn: same value, neighbours only, each dot once, backtracking |
| `Scripts/Core/MergeRules.cs` · `SpawnTable.cs` | Merge result, value tiers and labels; weighted spawning |
| `Scripts/Game/GridInputController.cs` | The only code that reads mouse/touch; turns it into press / drag-over / release on cells |
| `Scripts/Game/BoardLayout.cs` | Cell ⇄ position maths and hit testing |
| `Scripts/Game/GameController.cs` | Turn flow (Idle → Drawing → Resolving), save/load, wiring between input, rules and views |
| `Scripts/View/*` | Dots, line, merge preview; animation only, no rules |
| `Scripts/Theming/*` | `ThemeData` and `ThemeLibrary` assets, `ThemeService` for the active theme |
| `Scripts/UI/UIManager.cs` | Buttons and the reset prompt; raises events, holds no game logic |
| `Tests/EditMode/*` | Unit tests for everything in Core |

### Input

There are no colliders and no `OnMouse*` callbacks. `GridInputController` converts the pointer position into
board space and finds the nearest cell with arithmetic:

- **Fast swipes:** the pointer is sampled along the whole segment it moved since the last frame, so a quick
  drag cannot skip a cell and break the chain.
- **Diagonals:** dragging uses a round hit area about the size of the dot (`dragRadius`, 0.4 × spacing),
  so a diagonal move passes between the orthogonal neighbours instead of clipping them. The first press
  uses a more forgiving radius (`pressRadius`).
- **UI first:** a press that starts on a button or the reset prompt is ignored, and input is disabled
  while the prompt is open.
- **No input mid-turn:** the game controller ignores presses until a merge has fully resolved.

## Themes

A theme is a `ThemeData` asset (**Create → Connect The Dats → Theme**):

- **Value Colors:** one colour per value tier (2, 4, 8 …); they cycle when values outgrow the list.
- **Value Sprites:** optional, one per tier; leave empty to show numbers. Values past the last sprite reuse it.
- **Background Color:** applied to the camera.

Add the asset to `Assets/Themes/ThemeLibrary.asset` to make it selectable. The **Theme** button cycles
through the library, and the choice is saved.

## Run it

1. Clone the repo and open the folder with Unity **6000.3.10f1** (Unity Hub will offer to install it).
2. Open `Assets/Scenes/Gameplay.unity` and press Play. Drag across dots with the mouse.
3. Tests: **Window → General → Test Runner → EditMode → Run All**.

## Author

Yusuf Bektas · [Portfolio](https://agolho.github.io) · [LinkedIn](https://www.linkedin.com/in/yusufbektas/)
