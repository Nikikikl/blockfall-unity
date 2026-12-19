# BlockFall

A playable falling-block game built with C# and Unity 6.6. Rotate and stack four colorful shapes on a 10×20 board, clear rows to raise the difficulty, and try to beat your local high score.

[Gameplay](#gameplay-screenshots) · [Available pieces](#available-pieces) · [Play locally](#getting-started) · [Architecture](docs/ARCHITECTURE.md) · [Testing](docs/TESTING.md)

## Gameplay Screenshots

| Fresh run | Paused | Row cleared | Game Over | Fresh run after Game Over |
| --- | --- | --- | --- | --- |
| <img src="docs/images/gameplay/lifecycle-118-line-next.png" alt="Pink stair in play and a golden-orange line queued in NEXT" width="144"> | <img src="docs/images/gameplay/lifecycle-118-paused.png" alt="Paused overlay with Resume and Restart buttons while the line stays in NEXT" width="144"> | <img src="docs/images/gameplay/lifecycle-118-score-100.png" alt="Score 100 with a purple corner queued above the mixed stack" width="144"> | <img src="docs/images/gameplay/lifecycle-118-game-over.png" alt="Game Over overlay shows final score 100 over the finished stack, with an empty NEXT panel" width="144"> | <img src="docs/images/gameplay/lifecycle-118-restarted.png" alt="Score zero and a turquoise square falling over an empty settled board, with a pink stair in NEXT" width="144"> |

Cropped from the developer's Unity Play Mode captures. See the [technical screenshot gallery](docs/TESTING.md#technical-screenshot-gallery) for Console excerpts and earlier milestones.

## Available Pieces

Unity Project thumbnails at their original 90 × 90 px size. The editor preview colors are darker than the colors in play. The [prefab schematics](docs/ARCHITECTURE.md#prefab-footprints) show individual block positions.

| SquarePiece | LinePiece | CornerPiece | StairPiece |
| --- | --- | --- | --- |
| <img src="docs/images/pieces/square.png" alt="Unity prefab thumbnail of a turquoise two-by-two square" width="90" height="90"> | <img src="docs/images/pieces/line.png" alt="Unity prefab thumbnail of a golden-orange horizontal line" width="90" height="90"> | <img src="docs/images/pieces/corner.png" alt="Unity prefab thumbnail of a purple corner" width="90" height="90"> | <img src="docs/images/pieces/stair.png" alt="Unity prefab thumbnail of a pink stair rising to the right" width="90" height="90"> |
| 4 blocks · pivot `(1, 1, 0)` | 4 blocks · pivot `(1, 0, 0)` | 3 blocks · pivot `(1, 1, 0)` | 5 blocks · pivot `(1.5, 1.5, 0)` |

## Current Status

Place turquoise squares, golden-orange lines, purple corners, and pink stairs on a 10×20 board. A piece locks when it can no longer fall. **NEXT** shows the queued piece, which spawns if its starting cells are clear. A blocked spawn clears the preview and shows **GAME OVER** over the finished board. You can restart from that overlay or from **PAUSED**.

Full rows disappear and the blocks above them shift down. **Lines** counts every cleared row. Each 10 lines raises **Level** by one and speeds up automatic falling until the interval reaches 0.10 seconds. The portrait HUD shows Score and High Score above the board, with NEXT, Level, Lines, and Pause to the right. Restart resets the run and keeps the local High Score.

| Rows cleared in one landing | Points added |
| --- | ---: |
| 1 | 100 |
| 2 | 300 |
| 3 | 500 |
| 4 | 800 |

## Controls

Click inside the Game view in Play Mode to give it keyboard focus.

| Input | Action |
| --- | --- |
| Left Arrow / Right Arrow | Move one cell per press if the destination is clear. |
| Hold Down Arrow | Soft Drop at a fixed interval of 0.10 seconds. |
| X / Z | Rotate 90° clockwise / counterclockwise. The game tries horizontal shifts if needed. |
| Space | Hard Drop. Move to the lowest reachable row in one frame and lock the piece. |
| Escape | Pause or resume the current run. |
| Pause / Resume buttons | Freeze or continue the current run. |
| Restart button | Start a new run from the Pause or Game Over overlay. |

## Getting Started

### 1. Install Unity

1. Download and install [Unity Hub](https://unity.com/download). It manages Unity Editor installations and projects.
2. Open the Hub and follow its account and license setup prompts.
3. Open **Installs > Install Editor** and install **Unity 6.6, version `6000.6.9f1`**. Use this exact version to match [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt). If it is not listed, find it in the [Unity download archive](https://unity.com/releases/editor/archive) and choose its Hub installation option. See [Unity's installation instructions](https://docs.unity.com/en-us/hub/add-editor) for help.

You do not need a code editor or browser build tools to run the current scene in Play Mode.

### 2. Download the project

1. Open [Nikikikl/blockfall-unity](https://github.com/Nikikikl/blockfall-unity) on GitHub.
2. Select **Code > Download ZIP** and extract the archive.
3. Find the extracted project folder containing `Assets`, `Packages`, and `ProjectSettings`.

If you already use Git, you can clone the repository instead of downloading a ZIP:

```sh
git clone https://github.com/Nikikikl/blockfall-unity.git
```

### 3. Open the project

1. In Unity Hub, open **Projects > Add > Add project from disk**. These are the steps in [Unity's project management guide](https://docs.unity.com/en-us/hub/project-manage).
2. Select the project root folder from the previous step, not the `Assets` folder inside it.
3. Open the project with `6000.6.9f1`.
4. Wait for Unity to import the assets, download the project's packages, and compile the scripts. Keep an internet connection available for the first import.

Select the extracted project in the Hub to open it.

### 4. Run the scene

1. In the Unity Editor's **Project** window, the file browser for the project, open **Assets > Scenes**.
2. Double-click [SampleScene.unity](Assets/Scenes/SampleScene.unity). A scene is a saved arrangement of objects, including the camera and the board.
3. Open the **Game** tab. If it is hidden, choose **Window > General > Game**.
4. Open the Game view's aspect ratio dropdown and choose **Portrait 9:16**, the format used to check the full board. This sets the preview's width-to-height ratio.
5. If that option is missing, choose **Add** (the **+** button) in the dropdown. Set **Type: Aspect Ratio**, **Width: 9**, and **Height: 16**. Enter **Portrait 9:16** as the label, confirm with **OK**, and select the new entry.
6. Click the **Play** button at the top of the Editor.

This is an Editor preview setting. A custom aspect ratio added on one computer may be missing on another; add it there using the same steps if needed.

One of the four shapes appears near the top of the board. A new run starts at **Score 0**, **Level 1**, and **Lines 0**. High Score shows the saved local record, or zero on a first run. Click inside the **Game** view and press **Space**. The piece should lock at the lowest reachable position, the Console should show `Piece landed!`, and the piece shown in NEXT should spawn. Use **Pause** or **Escape** to open the pause overlay.

Click **Play** again to stop. To open the Console, choose **Window > General > Console**.

## How It Works

`BoardGrid` draws a one-unit grid spanning X = −5 to 5 and Y = −10 to 10. Board indices start at the lower-left cell `(0, 0)`. `PieceMovement` moves the active piece in whole-cell steps after checking each block's destination against the board edges and occupied cells.

When a piece locks, `GameManager` records occupancy in `occupiedCells` and stores individual block transforms in `placedBlocks`. It moves those blocks into the `PlacedBlocks` scene container and destroys the empty piece parent. The manager clears full rows, shifts the remaining blocks and both arrays together, then updates the score once for the landing. It checks the selected prefab’s starting cells before creating the next piece. See the [architecture notes](docs/ARCHITECTURE.md) for the coordinate conversion and the full sequence.

## Project Structure

| Path | Purpose |
| --- | --- |
| [Assets/Scenes/SampleScene.unity](Assets/Scenes/SampleScene.unity) | Main scene with the board, game manager, HUD, and lifecycle overlay. |
| [Assets/Prefabs/SquarePiece.prefab](Assets/Prefabs/SquarePiece.prefab) | Reusable four-block square. |
| [Assets/Prefabs/LinePiece.prefab](Assets/Prefabs/LinePiece.prefab) | Horizontal four-block piece. |
| [Assets/Prefabs/CornerPiece.prefab](Assets/Prefabs/CornerPiece.prefab) | Purple three-block corner. |
| [Assets/Prefabs/StairPiece.prefab](Assets/Prefabs/StairPiece.prefab) | Pink five-block staircase. |
| [Assets/Scripts/](Assets/Scripts/) | Grid drawing, piece movement, the game loop, and the next-piece preview. |
| [Assets/TextMesh Pro/](Assets/TextMesh%20Pro/) | Bundled TMP resources, including the Liberation Sans font and license. |
| [Assets/Settings/](Assets/Settings/) | Rendering and input assets. |
| [Packages/](Packages/) and [ProjectSettings/](ProjectSettings/) | Package versions, Unity version, and project configuration. |
| [docs/](docs/) | Architecture, testing, and milestone screenshots. |

## Verification and Known Limitations

Manual Unity checks covered stacking, blocked spawn, row removal and shifting, consecutive clears, and score updates for two rows. The developer observed 300, 600, and 900 in the Console after successive double clears, and an on-screen score of 600 after two double clears. In a later mixed-piece run, the developer cleared two rows in separate events and observed the score advance from 0 to 100 to 200. Three- and four-row scoring still have no reported Play Mode verification. See the [test record and remaining checks](docs/TESTING.md).

The [lifecycle test record](docs/TESTING.md#game-lifecycle-steps-114118) covers the developer's portrait 9:16 session and three automated Play Mode tests. The HUD scales by height against a 360 × 640 reference resolution. High scores, other aspect ratios, and browser behavior still need checks. Unity may warn about the version of the bundled Liberation Sans font importer on first import. The observed import succeeded.

## Development Roadmap

**Steps 1–123 complete.** The latest milestone adds line counting, level-based falling speed, a persistent local high score, and the expanded portrait HUD.

- [x] Draw the board and add square movement, gravity, Soft Drop, and Hard Drop.
- [x] Lock pieces, detect collisions, spawn the next piece, and stop on a blocked spawn.
- [x] Clear full rows and shift blocks, including consecutive rows.
- [x] Score each landing and display the total.
- [x] Add a horizontal line and randomly select between the two prefabs.
- [x] Add clockwise and counterclockwise rotation, horizontal wall kicks, and a configurable pivot.
- [x] Add CornerPiece and StairPiece, center spawns from prefab geometry, and verify mixed-piece play.
- [ ] Add more shapes.
- [x] Show the queued piece in a responsive HUD and clear the preview on Game Over.
- [x] Add Playing, Paused, and Game Over states, a final-score overlay, and restart.
- [x] Verify the lifecycle with developer Play Mode evidence and automated regression tests.
- [x] Raise the level every ten lines and save the local high score.
- [ ] Add menus and audio.
- [ ] Build and test a browser version for itch.io.
