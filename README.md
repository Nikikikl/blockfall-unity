# BlockFall

A playable falling-block game built with C# and Unity 6.6. Rotate and stack seven standard tetrominoes on a 10×20 board, clear rows to raise the difficulty, and try to beat your local high score.

[Gameplay](#gameplay-screenshots) · [Available pieces](#available-pieces) · [Play locally](#getting-started) · [Architecture](docs/ARCHITECTURE.md) · [Testing](docs/TESTING.md)

## Gameplay Screenshots

| Landing preview | Uneven stack | Paused | Game Over | Restart |
| --- | --- | --- | --- | --- |
| <img src="docs/images/gameplay/ghost-138-first-projection.png" alt="Purple T and its translucent landing preview beside a placed orange L" width="144"> | <img src="docs/images/gameplay/ghost-138-uneven-stack.png" alt="Rotated green S projects onto the uneven stack below" width="144"> | <img src="docs/images/gameplay/ghost-138-paused.png" alt="Pause overlay with the green Ghost visible over the stack and NEXT retained" width="144"> | <img src="docs/images/gameplay/ghost-138-game-over.png" alt="Finished board remains visible with Ghost and NEXT cleared" width="144"> | <img src="docs/images/gameplay/ghost-138-restart.png" alt="Fresh run shows a red Z and its Ghost, score and lines zero, and high score 1800" width="144"> |

Cropped from the developer's Unity Play Mode captures. See the [technical screenshot gallery](docs/TESTING.md#technical-screenshot-gallery) for Console excerpts and earlier milestones.

## Available Pieces

| Type | Prefab | Color |
| --- | --- | --- |
| O | [SquarePiece](Assets/Prefabs/SquarePiece.prefab) | Turquoise |
| I | [LinePiece](Assets/Prefabs/LinePiece.prefab) | Golden-orange |
| T | [TPiece](Assets/Prefabs/TPiece.prefab) | Purple |
| S | [SPiece](Assets/Prefabs/SPiece.prefab) | Green |
| Z | [ZPiece](Assets/Prefabs/ZPiece.prefab) | Red |
| J | [JPiece](Assets/Prefabs/JPiece.prefab) | Blue |
| L | [LPiece](Assets/Prefabs/LPiece.prefab) | Orange |

These seven four-block pieces make up the active pool. The three-cell CornerPiece and five-cell StairPiece remain in the project as inactive legacy assets. See the [prefab footprints](docs/ARCHITECTURE.md#prefab-footprints) for exact geometry.

## Current Status

Stack the seven pieces on a 10×20 board. Each complete seven-piece bag contains every tetromino exactly once. Shuffling a fresh bag limits the gap between copies of any shape to 12 intervening pieces. Consecutive pieces can still match where two bags meet. A piece locks when it can no longer fall. **NEXT** shows the queued piece, which spawns if its starting cells are clear. A blocked spawn clears the preview and shows **GAME OVER** over the finished board. You can restart from that overlay or from **PAUSED**.

Full rows disappear and the blocks above them shift down. **Lines** counts every cleared row. Each 10 lines raises **Level** by one and speeds up automatic falling until the interval reaches 0.10 seconds. The portrait HUD shows Score and High Score above the board, with NEXT, Level, Lines, and Pause to the right. Restart resets the run and keeps the local High Score.

| Rows cleared in one landing | Points added |
| --- | ---: |
| 1 | 100 |
| 2 | 300 |
| 3 | 500 |
| 4 | 800 |

## Controls

The translucent **Ghost Piece** shows where **Hard Drop** would land the active piece. It follows movement and rotation, and disappears when the active piece reaches its landing position.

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

One of the seven tetrominoes appears near the top of the board. A new run starts at **Score 0**, **Level 1**, and **Lines 0**. High Score shows the saved local record, or zero on a first run. Click inside the **Game** view and press **Space**. The piece should lock at the lowest reachable position, the Console should show `Piece landed!`, and the piece shown in NEXT should spawn. Use **Pause** or **Escape** to open the pause overlay.

Click **Play** again to stop. To open the Console, choose **Window > General > Console**.

## How It Works

`BoardGrid` draws a one-unit grid spanning X = −5 to 5 and Y = −10 to 10. Board indices start at the lower-left cell `(0, 0)`. `PieceMovement` moves the active piece in whole-cell steps after checking each block's destination against the board edges and occupied cells.

When a piece locks, `GameManager` records occupancy in `occupiedCells` and stores individual block transforms in `placedBlocks`. It moves those blocks into the `PlacedBlocks` scene container and destroys the empty piece parent. The manager clears full rows, shifts the remaining blocks and both arrays together, then updates the score once for the landing. It checks the selected prefab’s starting cells before creating the next piece. See the [architecture notes](docs/ARCHITECTURE.md) for the coordinate conversion and the full sequence.

## Project Structure

| Path | Purpose |
| --- | --- |
| [Assets/Scenes/SampleScene.unity](Assets/Scenes/SampleScene.unity) | Main scene with the board, game manager, HUD, and lifecycle overlay. |
| [Assets/Prefabs/](Assets/Prefabs/) | Seven active tetrominoes and two inactive legacy pieces. |
| [Assets/Scripts/](Assets/Scripts/) | Grid drawing, piece movement, the game loop, and the next-piece preview. |
| [Assets/TextMesh Pro/](Assets/TextMesh%20Pro/) | Bundled TMP resources, including the Liberation Sans font and license. |
| [Assets/Settings/](Assets/Settings/) | Rendering and input assets. |
| [Packages/](Packages/) and [ProjectSettings/](ProjectSettings/) | Package versions, Unity version, and project configuration. |
| [docs/](docs/) | Architecture, testing, and milestone screenshots. |

## Verification and Known Limitations

The developer's seven-piece run reached 500 points and four cleared lines, including a mixed-piece double clear worth 300 points. The developer also confirmed kicks at both walls and a retained high score after Restart. Sixteen automated Play Mode tests passed in an isolated copy. See the [complete piece set test record](docs/TESTING.md#complete-piece-set-steps-124128).

The [seven-bag test record](docs/TESTING.md#seven-bag-randomizer-steps-129133) verifies ten complete bags in one developer run. Narrower portrait layouts, visual checks with very large numbers, normal-play triple and four-row clears, standalone persistence, and browser play remain open. See the [remaining checks](docs/TESTING.md#remaining-checks).

## Development Roadmap

**Steps 1–138 complete.** The Ghost Piece passed automated and [developer Play Mode validation](docs/TESTING.md#ghost-piece-steps-134138).

- [x] Draw the board and add square movement, gravity, Soft Drop, and Hard Drop.
- [x] Lock pieces, detect collisions, spawn the next piece, and stop on a blocked spawn.
- [x] Clear full rows and shift blocks, including consecutive rows.
- [x] Score each landing and display the total.
- [x] Add a horizontal line and randomly select between the two prefabs.
- [x] Add clockwise and counterclockwise rotation, horizontal wall kicks, and a configurable pivot.
- [x] Add CornerPiece and StairPiece, center spawns from prefab geometry, and verify mixed-piece play.
- [x] Show the queued piece in a responsive HUD and clear the preview on Game Over.
- [x] Add Playing, Paused, and Game Over states, a final-score overlay, and restart.
- [x] Verify the lifecycle with developer Play Mode evidence and automated regression tests.
- [x] Raise the level every ten lines and save the local high score.
- [x] Add T, S, Z, J, and L and activate the complete standard set.
- [x] Generate pieces in shuffled seven-piece bags and verify bag boundaries.
- [x] Add the Ghost Piece and verify its projection against Hard Drop.
- [ ] Steps 139–143 · Minimal main menu, control instructions, and responsive layout corrections.
- [ ] Steps 144–148 · Web build and final end-to-end validation.
- [ ] Step 149 · First public BlockFall v0.1.0 release.

The release plan prioritizes a stable, playable build. Nonessential features and full mobile optimization are deferred.
