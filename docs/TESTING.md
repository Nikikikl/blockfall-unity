# BlockFall Testing

Open [SampleScene](../Assets/Scenes/SampleScene.unity) in Unity `6000.6.9f1`, set the Game view to Portrait 9:16, and enter Play Mode. Click the Game view for keyboard input and open **Window > General > Console**. Follow the [setup instructions](../README.md#getting-started) if needed.

## Reported Manual Play Mode Checks

The developer ran these checks during the numbered development steps. The maintenance review used source inspection and standalone compilation.

| Scenario | Expected and observed result |
| --- | --- |
| Land several squares, including directly above a locked square | Landed blocks stay on the board, the pieces do not overlap, and a new square spawns after each landing while the spawn area is clear. |
| Stack squares until the spawn area is blocked | The Console reports `Game Over!` and spawning stops. |
| Fill two consecutive bottom rows, then repeat above the bottom in a separate run | Both rows clear in one landing cycle, and blocks above them shift down. |
| Land pieces and inspect the Hierarchy | The `PlacedBlocks` container holds locked blocks, and empty square parents stop accumulating. |
| Complete three double clears | The Console score advances to 300, 600, and 900. |
| Complete two double clears with the score UI connected | The label starts at `Score: 0` and reaches `Score: 600`, matching the Console. |

The developer reported zero errors and warnings in the final scoring Play Mode check.

For steps 94–96, the developer verified that both prefabs spawn and move, and that landing, stacking, collisions, and Game Over still work.

For step 97, the developer checked that an empty prefab array reports `No piece prefabs assigned!` and a missing entry reports `Piece prefab is missing!`. The developer restored both prefab assignments after testing.

For step 98, the developer confirmed both piece colors remain visible after landing.

## Remaining Checks

- Confirm row clearing and score updates with a mix of squares and lines. Earlier manual scoring checks used squares.
- The switch values for one, three, and four rows were checked in source. Those cases have no reported Play Mode verification.
- Try several Game view sizes and aspect ratios. The score is a top-center 18 px label on a constant-pixel-size canvas, so the scale and spacing relative to the board can vary.
- Verify a Web build and browser behavior before release.

## Rotation and Spawn Checks

These Unity checks still need confirmation. Standalone compilation and coordinate checks do not constitute a Play Mode pass.

| Scenario | Expected result |
| --- | --- |
| Start Play Mode until both shapes spawn | Both appear centered with their highest blocks in row 19. |
| Press X, Z, and Up Arrow on a falling line | X turns clockwise, Z turns counterclockwise, and Up Arrow has no effect. |
| Turn a vertical line back to horizontal near each wall | A valid horizontal offset lets the turn succeed without crossing the board edge. |
| Attempt a turn where all offsets hit a boundary or placed blocks | The turn leaves the piece orientation and position unchanged. |
| Turn a square in open space | Its footprint may move around its corner pivot while staying aligned to the grid. |
| Clear rows using a mix of squares and lines | Completed rows disappear, blocks above shift down, and the score matches the number cleared. |

## Import and Repository Notes

- Unity logged a warning because the bundled Liberation Sans `.meta` uses TrueTypeFontImporter version 2 and Unity expects at least version 4. The log shows a successful import. The original metadata stays intact.
- TextMeshPro Essentials files match the installed uGUI package archive byte for byte, including its [font license](../Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt). Whitespace shipped in those files is an exception for the original import. Check whitespace normally for project-authored files and verify the imported files against the archive when reviewing the exception.
- The package's default sprite asset GUID did not resolve in the project or installed package cache. The score uses its assigned font and material and does not use inline sprites. The audit also flagged pre-existing unresolved references in the 2D scene template and renderer probe-debug settings. These are separate from the score scene's references.

## Technical Screenshot Gallery

These original Unity captures preserve the Game view and any visible editor panels or Console output.

### Stacking and continuous spawning

Landed squares stay on the board as the next square falls.

<img src="images/multiple-placed-pieces.png" alt="Unity Game view with several cyan squares filling the bottom two rows and another square falling above them" width="760">

### Row detection, clearing, and shifting

**Earlier development milestone.** The Console reports four full rows while those rows are still visible. This capture comes from the row detection stage before automatic clearing.

<img src="images/completed-rows-before-clear.png" alt="Unity Game view with four complete bottom rows and Console entries for Full row 0 through Full row 3" width="760">

After two consecutive rows clear, the blocks above them shift down and the next square falls into view.

<img src="images/row-clearing-and-shift.png" alt="Post-clear board with cyan blocks near the bottom, a new square near the top, and two Full row 2 entries in the Console" width="760">

### Game Over

A stack reaches the spawn area. The Console reports `Game Over!` when the next square cannot spawn.

<img src="images/game-over.png" alt="Cyan stack reaching the top of the board and a Game Over message in the Unity Console" width="760">

### Dynamic scoring

After two double clears, the TextMeshPro label shows **Score: 600**, matching the Console.

<img src="images/dynamic-score-ui.png" alt="Score 600 above the board, with Console totals of 300 and 600 after two double clears" width="760">

### Early playfield and controls

These Unity screenshots show earlier milestones, from the empty board to the first piece landing.

| Playfield setup | Square piece spawn |
| --- | --- |
| <img src="images/board-grid.png" alt="Empty 10-by-20 grid in the Unity Game view" width="240"> | <img src="images/square-piece.png" alt="Cyan 2-by-2 square at the top center of the grid" width="240"> |

| Left movement | Right movement |
| --- | --- |
| <img src="images/movement.png" alt="Cyan square at the left edge of the board" width="240"> | <img src="images/movement-right.png" alt="Cyan square at the right edge of the board" width="240"> |

**Landing**. The square locks at the bottom, and the Unity Console shows one `Piece landed!` message.

<img src="images/piece-landed.png" alt="Square at the bottom of the board with one Piece landed message in the Unity Console" width="520">
