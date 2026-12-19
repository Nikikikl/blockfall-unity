# BlockFall

A playable falling-block game built with C# and Unity 6.6. Rotate and stack four colorful shapes on a 10×20 board, clear rows, and build your score before the spawn area fills.

[Gameplay](#gameplay-screenshots) · [Available pieces](#available-pieces) · [Play locally](#getting-started) · [Architecture](docs/ARCHITECTURE.md) · [Testing](docs/TESTING.md)

## Gameplay Screenshots

| Step 113 · CornerPiece in NEXT | Step 113 · Game Over | Step 112 · SquarePiece in NEXT | Step 112 · StairPiece in NEXT |
| --- | --- | --- | --- |
| <img src="docs/images/gameplay/next-113-corner.png" alt="Purple corner in NEXT with a turquoise square active on the thicker grid" width="172"> | <img src="docs/images/gameplay/next-113-game-over-score-100.png" alt="Score 100, a blocked spawn area, and an empty NEXT panel at Game Over" width="172"> | <img src="docs/images/gameplay/next-112-square.png" alt="Turquoise square in NEXT and a golden-orange line on the earlier thin grid" width="172"> | <img src="docs/images/gameplay/next-112-stair.png" alt="Pink stair in NEXT above a mixed stack on the earlier thin grid" width="172"> |
| Final HUD and improved grid. | Final board after a blocked spawn. | Earlier build with a thin grid and pre-final diagnostics. | Earlier build with a thin grid and pre-final diagnostics. |

These captures predate the Pause and Game Over overlays. See the [technical screenshot gallery](docs/TESTING.md#technical-screenshot-gallery) for Console evidence and earlier milestones.

## Available Pieces

Unity Project thumbnails at their original 90 × 90 px size. The editor preview colors are darker than the colors in play. The [prefab schematics](docs/ARCHITECTURE.md#prefab-footprints) show individual block positions.

| SquarePiece | LinePiece | CornerPiece | StairPiece |
| --- | --- | --- | --- |
| <img src="docs/images/pieces/square.png" alt="Unity prefab thumbnail of a turquoise two-by-two square" width="90" height="90"> | <img src="docs/images/pieces/line.png" alt="Unity prefab thumbnail of a golden-orange horizontal line" width="90" height="90"> | <img src="docs/images/pieces/corner.png" alt="Unity prefab thumbnail of a purple corner" width="90" height="90"> | <img src="docs/images/pieces/stair.png" alt="Unity prefab thumbnail of a pink stair rising to the right" width="90" height="90"> |
| 4 blocks · pivot `(1, 1, 0)` | 4 blocks · pivot `(1, 0, 0)` | 3 blocks · pivot `(1, 1, 0)` | 5 blocks · pivot `(1.5, 1.5, 0)` |

## Current Status

Place turquoise squares, golden-orange lines, purple corners, and pink stairs on a 10×20 board. The four shapes contain three, four, or five blocks. A piece locks when it can no longer fall. The top-right **NEXT** panel shows the queued piece. When the current piece locks, the queued piece spawns if its starting cells are clear. A blocked spawn clears the preview and shows **GAME OVER** with the final score over the finished board. You can restart from that overlay or from the **PAUSED** overlay.

Completing a row removes its blocks and shifts the rows above it down. If another full row shifts into that position, the game clears it in the same landing cycle. The TextMeshPro label above the board starts at **Score: 0** and updates after each scoring clear.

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
| Hold Down Arrow | Soft Drop. The fall interval drops from one second to 0.1 seconds. |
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

One of the four shapes appears near the top center. **Score: 0** and **Pause** sit at the upper left, and **NEXT** previews the upcoming piece at the upper right. Click inside the **Game** view and press **Space**. The piece should lock at the lowest reachable position and a new one should spawn. The **Console** should show `Piece landed!`. Use **Pause** or **Escape** to open the pause overlay, then choose **Resume** or **Restart**.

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

The prototype has four shapes. The square rotates around its center and keeps the same footprint. The HUD scales by height against a 360 × 640 reference resolution. The new Pause, Game Over, and Restart UI awaits [manual Play Mode verification](docs/TESTING.md). Layout at other aspect ratios also needs visual checks. Unity may warn about the version of the bundled Liberation Sans font importer on first import. The observed import succeeded.

## Development Roadmap

**Steps 1–113 complete.** Steps 114–117 add game state, a Game Over screen, restart, and pause. Step 118 tracks integration verification.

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
- [ ] Verify the game lifecycle in Unity Play Mode.
- [ ] Introduce difficulty progression, menus, and audio.
- [ ] Build and test a browser version for itch.io.
