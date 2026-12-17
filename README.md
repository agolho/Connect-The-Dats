# Connect the Dats

A mobile number-merge puzzle built in Unity. Drag across neighbouring dots of the same
value to chain them; release and the chain merges into a single dot whose value is the chain's total,
rounded down to a power of two. The board then drops and refills, and the run goes on
until there are no legal moves left.

Inspired by the "connect and merge" genre of mobile puzzle games (2248, Connect the Pops).

## Features

- Drag-to-connect input with a live line, backtracking and a preview of the merge result
- Merge, gravity and refill: cells above an emptied slot fall into place and new dots spawn at the top
- Legal-move detection; a shuffle button appears when the board is stuck
- Board state saved between sessions (JSON in PlayerPrefs)
- Colour per value tier, DOTween juice (pop in/out, squash and stretch, emphasis), sound effects
- Camera resizer for different phone aspect ratios

## Code overview

Unity 2021.3 · C# · DOTween

| Path | Responsibility |
| --- | --- |
| `Assets/Scripts/Managers/GameManager.cs` | Game flow, save/load and reset |
| `Assets/Scripts/Managers/GridManager.cs` | Builds the grid, spawns new dots, counts legal moves, shuffles |
| `Assets/Scripts/Managers/LineManager.cs` | Tracks the dragged path, draws the line, calculates and performs the merge |
| `Assets/Scripts/Managers/UIManager.cs` | Buttons and prompts (reset, shuffle) |
| `Assets/Scripts/Components/GridCell.cs` | One board slot: input, neighbour checks, falling and animations |
| `Assets/Scripts/Components/Dat.cs` | The dot itself: value, colour, visuals |
| `Assets/Scripts/Tools/MonoSingleton.cs` | Generic singleton base for managers |

Managers talk to cells through events (for example `LineManager.MergeComplete`) so cells do not hold
references to the managers that drive them.

## Run it

1. Clone the repo and open the folder with Unity **2021.3.33f1** (Unity Hub will offer to install it).
2. Open `Assets/Scenes/Gameplay.unity` and press Play. Use the mouse to drag across dots.

## Author

Yusuf Bektas · [Portfolio](https://agolho.github.io) · [LinkedIn](https://www.linkedin.com/in/yusufbektas/)
