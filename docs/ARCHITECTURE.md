# BlockFall Architecture

## Responsibilities

| Component | Role |
| --- | --- |
| [BoardGrid](../Assets/Scripts/BoardGrid.cs) | Draws 11 vertical and 21 horizontal grid lines. |
| [Piece prefabs](../Assets/Prefabs/) | Seven active four-block tetrominoes and two preserved legacy pieces. |
| [PieceMovement](../Assets/Scripts/PieceMovement.cs) | Handles keyboard input and timed falling. Checks each block's destination before moving and exposes the locked state. |
| [GameManager](../Assets/Scripts/GameManager.cs) | Owns the board, game state, progression, and high score. Handles landings, spawns pieces, and refreshes the HUD. |
| [SevenBagRandomizer](../Assets/Scripts/SevenBagRandomizer.cs) | Shuffles and yields the seven prefab indices for one session using an injected `System.Random`. |
| [NextPiecePreview](../Assets/Scripts/NextPiecePreview.cs) | Draws the queued prefab as centered UI blocks and removes the previous preview. |
| [GhostPiecePreview](../Assets/Scripts/GhostPiecePreview.cs) | Reuses four world-space sprites to show the active piece's Hard Drop landing. |
| [SampleScene](../Assets/Scenes/SampleScene.unity) | Connects the manager to the seven active prefabs, TextMeshPro labels, preview panel, and lifecycle UI. The Canvas buttons call the manager's public actions. |

## Game Loop

```mermaid
flowchart TD
    A["Read queued prefab and compute spawn cells"] --> B{"All spawn cells free?"}
    B -->|Yes| C["Spawn piece and refresh preview"]
    B -->|No| D["Game Over and clear preview"]
    C --> E["Validate movement and rotation"]
    E --> F["Lock piece and register blocks"]
    F --> G["Clear full rows and shift blocks down"]
    G --> H["Update lines, score, high score, and HUD"]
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

`GameManager.State` exposes the current state for reading. While paused, both gameplay updates return before changing the board or the piece's fall timer. The manager reads Escape before piece input, and both updates skip gameplay on the frame that resumes a run. The HUD values and NEXT preview stay in place during pause.

Blocked spawning enters Game Over once, preserves the board, score, and progression, clears the preview, and displays the final score. Escape has no action in this state. Pause and Game Over share a Canvas overlay that switches its heading and shows either Resume or the final score.

Restart reloads the enabled [SampleScene entry](../ProjectSettings/EditorBuildSettings.asset) through Unity's runtime scene manager. The old manager, board, HUD, and input objects are replaced by the scene's originals. A fresh manager starts in Playing, creates one placed-block container, spawns one active piece, and fills the next-piece preview. Pause leaves global time unchanged.

## Board Coordinates

The grid spans X = −5 to 5 and Y = −10 to 10 in world space. A block in the bottom-left cell has its center at `(-4.5, -9.5)`. The conversion `(FloorToInt(x + 5), FloorToInt(y + 10))` maps that center to index `(0, 0)`. Valid indices are X = 0–9 and Y = 0–19.

Both board arrays use `[x, y]`. `occupiedCells` answers whether a cell contains a locked block. `placedBlocks` stores the corresponding `Transform`, which lets the manager move or destroy each block. The active piece stays outside these arrays until it locks.

## Landing and Spawn Sequence

Before choosing a prefab, `SpawnPiece()` requires exactly seven distinct assigned prefab references. Invalid configuration logs an error and returns before drawing a piece or updating NEXT.

1. At startup, the manager creates the `PlacedBlocks` container and draws the first spawn candidate after validating the prefab list. Spawn X is `Floor(-(minX + maxX) / 2)`, where the bounds are the child-block local X values. Spawn Y stays `9.5 - highestBlockY`, and Z is 0. Flooring the horizontal offset keeps block centers on the cell lattice. The manager computes each starting cell from the prefab block offsets and checks it against the board before spawning.
2. `PieceMovement.CanMove()` checks each proposed block position with `IsCellFree()`. The piece locks once downward movement is blocked, or when Hard Drop finishes.
3. `RegisterPiece()` stores each block reference and marks their cells occupied. It moves the blocks under `PlacedBlocks` while keeping their world positions, then destroys the empty piece parent.
4. `CheckFullRows()` scans from bottom to top. `ClearRow()` destroys each block in a full row and clears both arrays there. `MoveRowsDown()` moves blocks above it down one cell and updates their source and destination entries. The scan rechecks the same row because another full row may have shifted into it.
5. The manager adds the rows cleared in this landing to `TotalLinesCleared`. `AddScore()` awards 100, 300, 500, or 800 points for one through four rows, logs the score, updates the record if needed, and refreshes the HUD.
6. The manager clears its active-piece reference and attempts to spawn the queued prefab. A blocked spawn logs `Game Over!` and clears the preview. Each successful spawn draws exactly one replacement for NEXT.

## Shared Landing Distance and Ghost Piece

`PieceMovement.GetDropDistance()` checks successive downward offsets through `CanMove()` and `GameManager.IsCellFree()`. The search is bounded by the board height and stops at the first blocked offset, including a block with free space underneath. It reads the piece and board without moving either. Hard Drop applies that distance once and locks the piece.

`GameManager` owns one runtime GhostPiece root with four reusable SpriteRenderers. The root is a child of the manager. This keeps the visual blocks outside the active piece's hierarchy, whose direct children become real board blocks when it lands. The preview copies each block's world rotation, scale, sprite, RGB tint, and shared material. It offsets the block downward by the drop distance, uses 30% of the source opacity, and draws one sorting order below the source on the same sorting layer.

The manager's `Update()` runs before `PieceMovement.Update()`. Ghost synchronization runs in `LateUpdate()` so it uses the final movement and rotation for that frame, including a wall kick. It hides when the piece is locked, grounded, absent, or invalid. After a landing and row clear, the same renderers show the next piece against the updated board.

Pause holds the piece and board still, so the projection remains stationary. Resume preserves the existing input guard. Game Over and a disabled manager hide the Ghost. Scene reload and manager destruction remove the old preview through its parent, and a fresh session creates one new root. Projection leaves scoring, gravity, and the bag and NEXT queue untouched.

## Seven-Bag Generation

`SevenBagRandomizer` is a sealed C# class with no Unity dependency. It reuses one array of indices 0–6. Fisher–Yates walks backward through the array, swapping each index with a uniformly chosen index at or before it. The constructor takes a `System.Random` instance, so tests can supply fixed seeds without adding Unity dependencies. Each draw advances one position. The eighth draw shuffles a fresh permutation and consumes its first item.

`GameManager` maps each index to its serialized `piecePrefabs` array. The scene order is O, I, T, S, Z, J, L. The first successful spawn consumes two draws, one for the active piece and one for NEXT. On later spawns the queued piece becomes active and one new draw replaces it. The preview renders the queued prefab without drawing from the bag.

Pause and Resume preserve the bag position and queue. If the queued piece cannot spawn, Game Over clears NEXT without consuming a replacement. Restart reloads the scene, creating a new manager with its own randomizer and a fresh bag. Every complete aligned bag contains one of each shape. Repeats between adjacent bags are valid, and at most 12 other pieces can occur between two copies of a shape.

## Difficulty and High Score

`GameManager` derives Level from the run's cleared rows using `1 + TotalLinesCleared / 10` with integer division. This applies the full count even when several rows clear in one landing. Level changes gravity while scoring keeps the same points per clear.

`PieceMovement` reads `GameManager.FallInterval` in its existing update loop. The formula is `max(0.10, 1.0 × 0.85^(Level − 1))` seconds. Soft Drop uses its fixed 0.10-second interval, and Hard Drop locks the piece immediately. Level can keep increasing once the minimum interval is reached at Level 16.

| Level | Automatic fall interval |
| ---: | ---: |
| 1 | 1.00000 s |
| 2 | 0.85000 s |
| 3 | 0.72250 s |
| 5 | 0.52201 s |
| 10 | 0.23162 s |
| 15 | 0.10277 s |
| 16 | 0.10000 s |
| 20 | 0.10000 s |

At startup the manager reads Unity PlayerPrefs key `BlockFall.HighScore`, treating missing or negative values as zero. When Score passes the record, the manager updates High Score in memory and marks it for saving. Game Over, Restart, application pause, and application quit flush a changed record with `PlayerPrefs.Save()`. Reloading the scene resets Score and Lines to zero and Level to one, then loads the saved record.

## HUD and Next-Piece Preview

`RefreshHud()` updates the four serialized TextMeshPro labels at startup and after a row clear. Score and High Score sit above the board. NEXT, Level, Lines, and Pause sit to its right.

`NextPiecePreview.Show()` centers the child-block footprint in the panel using the midpoint of the local X/Y bounds. It copies each child sprite and tint into a UI Image that ignores raycasts. Each refresh deactivates and destroys the old preview root. During Game Over, the panel and title stay visible while the preview blocks disappear.

The scene uses a 360 × 640 Canvas Scaler reference matched to height. The camera shifted to X = 2 and keeps Y = 2 and orthographic size 13.5. This leaves room for the right-side HUD at Portrait 9:16. The board remains at its original world coordinates.

## Rotation

A quarter-turn is applied only after every rotated block passes the same board bounds and occupancy checks used for movement.

When a turn would overlap a wall or a placed block, the rotation tries horizontal offsets in this order: `0, -1, 1, -2, 2, -3, 3`. It applies the first valid offset with the turn and leaves the piece in place if all attempts fail.

`rotationPivot` is a prefab-local point. `TransformPoint()` converts it to world space for both the candidate positions and `RotateAround()`. Block centers sit on half-unit coordinates. Quarter turns around pivots with two integer coordinates or two half-unit coordinates return centers to the same grid. The new pieces pivot around the center of the middle block in their bottom row. The square keeps the same occupied cells when it turns in place.


## Prefab Footprints

The table gives normalized grid coordinates with the bottom-left of each footprint at `(0, 0)`. These are cell indices. The prefab transforms place each block at a half-unit center.

| Type | Prefab | Normalized cells | Local rotation pivot | Tint |
| --- | --- | --- | --- | --- |
| O | SquarePiece | `(0,0) (1,0) (0,1) (1,1)` | `(1,1,0)` | Turquoise |
| I | LinePiece | `(0,0) (1,0) (2,0) (3,0)` | `(1,0,0)` | Golden-orange |
| T | TPiece | `(0,0) (1,0) (2,0) (1,1)` | `(1.5,0.5,0)` | Purple `#A84DF2` |
| S | SPiece | `(0,0) (1,0) (1,1) (2,1)` | `(1.5,0.5,0)` | Green `#40DB6B` |
| Z | ZPiece | `(0,1) (1,1) (1,0) (2,0)` | `(1.5,0.5,0)` | Red `#F13751` |
| J | JPiece | `(0,0) (1,0) (2,0) (0,1)` | `(1.5,0.5,0)` | Blue `#3688FF` |
| L | LPiece | `(0,0) (1,0) (2,0) (2,1)` | `(1.5,0.5,0)` | Orange `#F46B20` |

Step 124 found three connected cells in CornerPiece and five in StairPiece. Both prefabs and their metadata were preserved as inactive assets for possible experiments. The scene lists only the seven standards, so the two legacy shapes are outside both active selection and NEXT. The five additions reuse the existing `PieceMovement`, square sprite, and URP `Sprite-Lit-Default` material. Spawn validation, movement, and NEXT already read child positions and sprite data from the prefab, so the scene references and new assets completed the change without runtime code changes.

### Historical footprints

These schematics show the original four-piece pool, including the two legacy assets.

| Square | Line | Corner | Stair |
| --- | --- | --- | --- |
| ![Turquoise two-by-two square](images/pieces/square.svg) | ![Golden-orange four-cell line](images/pieces/line.svg) | ![Purple three-cell corner](images/pieces/corner.svg) | ![Pink five-cell stair](images/pieces/stair.svg) |
