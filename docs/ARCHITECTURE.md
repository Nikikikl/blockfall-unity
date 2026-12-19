# BlockFall Architecture

## Responsibilities

| Component | Role |
| --- | --- |
| [BoardGrid](../Assets/Scripts/BoardGrid.cs) | Draws 11 vertical and 21 horizontal grid lines. |
| [Piece prefabs](../Assets/Prefabs/) | Square and Line have four blocks. Corner has three, and Stair has five. |
| [PieceMovement](../Assets/Scripts/PieceMovement.cs) | Handles keyboard input and timed falling. Checks each block's destination before moving and exposes the locked state. |
| [GameManager](../Assets/Scripts/GameManager.cs) | Owns the board and game state, handles landings and scoring, spawns pieces, and updates the lifecycle overlay. |
| [NextPiecePreview](../Assets/Scripts/NextPiecePreview.cs) | Draws the queued prefab as centered UI blocks and removes the previous preview. |
| [SampleScene](../Assets/Scenes/SampleScene.unity) | Connects the manager to the four prefabs, score label, preview panel, and lifecycle UI. The Canvas buttons call the manager's public actions. |

## Game Loop

```mermaid
flowchart TD
    A["Read queued prefab and compute spawn cells"] --> B{"All spawn cells free?"}
    B -->|Yes| C["Spawn piece and refresh preview"]
    B -->|No| D["Game Over and clear preview"]
    C --> E["Validate movement and rotation"]
    E --> F["Lock piece and register blocks"]
    F --> G["Clear full rows and shift blocks down"]
    G --> H["Update score and label"]
    H --> A
```

## Game State and Restart

```mermaid
stateDiagram-v2
    [*] --> Playing
    Playing --> Paused: Escape or Pause
    Paused --> Playing: Escape or Resume
    Playing --> GameOver: Spawn cells blocked
    Paused --> Playing: Restart reloads SampleScene
    GameOver --> Playing: Restart reloads SampleScene
```

`GameManager.State` exposes the current state for reading. While paused, both gameplay updates return before changing the board or the piece's fall timer. The manager reads Escape before piece input, and both updates skip gameplay on the frame that resumes a run. The score and NEXT panel stay in place during pause.

Blocked spawning enters Game Over once, preserves the board and score, clears the preview, and displays the final score. Escape has no action in this state. Pause and Game Over share a Canvas overlay that switches its heading and shows either Resume or the final score.

Restart reloads the enabled [SampleScene entry](../ProjectSettings/EditorBuildSettings.asset) through Unity's runtime scene manager. The old manager, board, HUD, and input objects are replaced by the scene's originals. A fresh manager starts in Playing, creates one placed-block container, spawns one active piece, and fills the next-piece preview. Pause leaves global time unchanged.

## Board Coordinates

The grid spans X = −5 to 5 and Y = −10 to 10 in world space. A block in the bottom-left cell has its center at `(-4.5, -9.5)`. The conversion `(FloorToInt(x + 5), FloorToInt(y + 10))` maps that center to index `(0, 0)`. Valid indices are X = 0–9 and Y = 0–19.

Both board arrays use `[x, y]`. `occupiedCells` answers whether a cell contains a locked block. `placedBlocks` stores the corresponding `Transform`, which lets the manager move or destroy each block. The active piece stays outside these arrays until it locks.

## Landing and Spawn Sequence

Before choosing a prefab, `SpawnPiece()` checks that the array exists, has at least one entry, and contains no missing references. Invalid configuration stops spawning and reports an error in the Console.

1. At startup, the manager creates the `PlacedBlocks` container and initializes the queue on the first spawn attempt. Spawn X is `Floor(-(minX + maxX) / 2)`, where the bounds are the child-block local X values. Spawn Y stays `9.5 - highestBlockY`, and Z is 0. Flooring the horizontal offset keeps block centers on the cell lattice. The odd-width stair sits half a cell left of the board center. The manager computes each starting cell from the prefab block offsets and checks it against the board before spawning.
2. `PieceMovement.CanMove()` checks each proposed block position with `IsCellFree()`. The piece locks once downward movement is blocked, or when Hard Drop finishes.
3. `RegisterPiece()` stores each block reference and marks their cells occupied. It moves the blocks under `PlacedBlocks` while keeping their world positions, then destroys the empty piece parent.
4. `CheckFullRows()` scans from bottom to top. `ClearRow()` destroys each block in a full row and clears both arrays there. `MoveRowsDown()` moves blocks above it down one cell and updates their source and destination entries. The scan rechecks the same row because another full row may have shifted into it.
5. The manager counts the rows cleared in this landing. `AddScore()` awards 100, 300, 500, or 800 points for one through four rows, logs the total, and writes it to the serialized `TMP_Text` reference.
6. The manager clears its active-piece reference and attempts to spawn the queued prefab. A blocked spawn logs `Game Over!` and clears the preview. After a successful spawn, the manager selects one new queued prefab with `Random.Range()` and refreshes the preview.

## Next-Piece HUD

`NextPiecePreview.Show()` centers the child-block footprint in the panel using the midpoint of the local X/Y bounds. It copies each child sprite and tint into a UI Image that ignores raycasts. Each refresh deactivates and destroys the old preview root. During Game Over, the panel and title stay visible while the preview blocks disappear.

The scene uses a 360 × 640 Canvas Scaler reference matched to height. The orthographic camera centers at Y = 2 with size 13.5 to leave room for the HUD. The board remains at its original world coordinates.

## Rotation

A quarter-turn is applied only after every rotated block passes the same board bounds and occupancy checks used for movement.

When a turn would overlap a wall or a placed block, the rotation tries horizontal offsets in this order: `0, -1, 1, -2, 2, -3, 3`. It applies the first valid offset with the turn and leaves the piece in place if all attempts fail.

`rotationPivot` is a prefab-local point. `TransformPoint()` converts it to world space for both the candidate positions and `RotateAround()`. SquarePiece and CornerPiece use `(1, 1, 0)`. LinePiece uses `(1, 0, 0)` and StairPiece uses `(1.5, 1.5, 0)`. The square keeps the same occupied cells when it turns in place.


## Prefab Footprints

These schematics show the spawn orientation and the individual cells in each prefab.

| Square | Line | Corner | Stair |
| --- | --- | --- | --- |
| ![Turquoise two-by-two square](images/pieces/square.svg) | ![Golden-orange four-cell line](images/pieces/line.svg) | ![Purple three-cell corner](images/pieces/corner.svg) | ![Pink five-cell stair](images/pieces/stair.svg) |
