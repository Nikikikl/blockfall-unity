# BlockFall

BlockFall is a playable falling-block prototype and a first project for learning Unity and C#. It uses Unity 6.6 and the Universal 2D renderer (URP). Development advances in small steps so each change can be reviewed and tested on its own.

## Current Status

Place cyan 2×2 squares on a 10×20 board. A square locks when it can no longer fall, and the next one spawns if the starting cells are clear. A blocked spawn ends the run and logs `Game Over!` in the Unity Console.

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
| Space | Hard Drop. Move to the lowest reachable row in one frame and lock the piece. |

## Gameplay Screenshots

### Stacking and continuous spawning

Landed squares stay on the board as the next square falls.

<img src="docs/images/multiple-placed-pieces.png" alt="Unity Game view with several cyan squares filling the bottom two rows and another square falling above them" width="760">

### Row detection, clearing, and shifting

**Earlier development milestone.** The Console reports four full rows while those rows are still visible. This capture comes from the row detection stage before automatic clearing.

<img src="docs/images/completed-rows-before-clear.png" alt="Unity Game view with four complete bottom rows and Console entries for Full row 0 through Full row 3" width="760">

After two consecutive rows clear, the blocks above them shift down and the next square falls into view.

<img src="docs/images/row-clearing-and-shift.png" alt="Post-clear board with cyan blocks near the bottom, a new square near the top, and two Full row 2 entries in the Console" width="760">

### Game Over

A stack reaches the spawn area. The Console reports `Game Over!` when the next square cannot spawn.

<img src="docs/images/game-over.png" alt="Cyan stack reaching the top of the board and a Game Over message in the Unity Console" width="760">

### Dynamic scoring

After two double clears, the TextMeshPro label shows **Score: 600**, matching the Console.

<img src="docs/images/dynamic-score-ui.png" alt="Score 600 above the board, with Console totals of 300 and 600 after two double clears" width="760">

### Early playfield and controls

These Unity screenshots show earlier milestones, from the empty board to the first piece landing.

| Playfield setup | Square piece spawn |
| --- | --- |
| <img src="docs/images/board-grid.png" alt="Empty 10-by-20 grid in the Unity Game view" width="240"> | <img src="docs/images/square-piece.png" alt="Cyan 2-by-2 square at the top center of the grid" width="240"> |

| Left movement | Right movement |
| --- | --- |
| <img src="docs/images/movement.png" alt="Cyan square at the left edge of the board" width="240"> | <img src="docs/images/movement-right.png" alt="Cyan square at the right edge of the board" width="240"> |

**Landing**. The square locks at the bottom, and the Unity Console shows one `Piece landed!` message.

<img src="docs/images/piece-landed.png" alt="Square at the bottom of the board with one Piece landed message in the Unity Console" width="520">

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

A cyan square appears at the top of the board, and **Score: 0** appears above it. Click inside the **Game** view and press **Space**. The square should lock at the lowest reachable position and a new one should spawn. The **Console** should show `Piece landed!`.

Click **Play** again to stop. To open the Console, choose **Window > General > Console**.

## How It Works

`BoardGrid` draws a one-unit grid spanning X = −5 to 5 and Y = −10 to 10. Board indices start at the lower-left cell `(0, 0)`. `PieceMovement` translates the square in whole-cell steps after checking each block's destination against the board edges and occupied cells.

When a piece locks, `GameManager` records occupancy in `occupiedCells` and stores individual block transforms in `placedBlocks`. It moves those blocks into the `PlacedBlocks` scene container and destroys the empty square parent. The manager clears full rows, shifts the remaining blocks and both arrays together, then updates the score once for the landing. It checks the spawn cells before creating the next square. See the [architecture notes](docs/ARCHITECTURE.md) for the coordinate conversion and the full sequence.

## Project Structure

| Path | Purpose |
| --- | --- |
| [Assets/Scenes/SampleScene.unity](Assets/Scenes/SampleScene.unity) | Main scene with the board, game manager, and score canvas. |
| [Assets/Prefabs/SquarePiece.prefab](Assets/Prefabs/SquarePiece.prefab) | Reusable four-block square. |
| [Assets/Scripts/](Assets/Scripts/) | Grid drawing, piece movement, and the game loop. |
| [Assets/TextMesh Pro/](Assets/TextMesh%20Pro/) | Bundled TMP resources, including the Liberation Sans font and license. |
| [Assets/Settings/](Assets/Settings/) | Rendering and input assets. |
| [Packages/](Packages/) and [ProjectSettings/](ProjectSettings/) | Package versions, Unity version, and project configuration. |
| [docs/](docs/) | Architecture, testing, and milestone screenshots. |

## Verification and Known Limitations

Manual Unity checks covered stacking, blocked spawn, row removal and shifting, consecutive clears, and score updates for two rows. The developer observed 300, 600, and 900 in the Console after successive double clears, and an on-screen score of 600 after two double clears. The one-, three-, and four-row score values were reviewed in code. See the [test record and remaining checks](docs/TESTING.md).

The prototype uses one square shape. Game Over has a Console message, and restarting requires restarting Play Mode. The score uses a fixed-size canvas label, so its size relative to the board can vary across resolutions. Unity may warn about the version of the bundled Liberation Sans font importer on first import. The observed import succeeded. The [testing notes](docs/TESTING.md) explain the package preservation policy.

## Development Roadmap

- [x] Draw the board and add square movement, gravity, Soft Drop, and Hard Drop.
- [x] Lock pieces, detect collisions, spawn the next piece, and stop on a blocked spawn.
- [x] Clear full rows and shift blocks, including consecutive rows.
- [x] Score each landing and display the total.
- [ ] Add more shapes, rotation, and random piece selection.
- [ ] Add levels, restart, pause, a next-piece preview, menus, and audio.
- [ ] Build and test a browser version for itch.io.
