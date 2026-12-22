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

## Mixed-Piece Integration (Step 108)

The developer reported all four shapes appearing, support for three-, four-, and five-block pieces, and working rotation, movement, landing, and stacking. Piece colors remained visible. Two rows cleared in separate events, taking the score from 0 to 100 to 200. The Console showed zero errors and warnings.

The [piece schematics](ARCHITECTURE.md#prefab-footprints) document prefab geometry. See the [game loop](ARCHITECTURE.md#game-loop) for the order of spawn validation, rotation, locking, row clearing, and scoring.

## Next-Piece Preview (Steps 109–113)

The developer ran the final step 113 build in Unity Play Mode. A fresh count of the supplied Console export found 25 current entries, 25 upcoming entries, and 25 landings. Every one of the 24 successful transitions matched the preceding NEXT piece. The earlier review counted seven transitions in a separate, shorter local Editor log.

| Final-run evidence | Observed result |
| --- | --- |
| Spawned and landed pieces | 25 total. Square 6, Line 5, Corner 8, Stair 6. |
| Row clear and score | Row 11 completed and cleared. The Console and final HUD show 100 points. |
| Blocked spawn | The final queued StairPiece did not spawn. The last Console message is `Game Over!`. |
| End-of-run screenshot | 79 informational messages, zero warnings, and zero errors. The NEXT panel is empty, with no active piece or `PreviewShape` visible in the Hierarchy. |
| Visible preview states | Step 113 shows CornerPiece in NEXT while SquarePiece is active. Earlier step 112 captures show SquarePiece and StairPiece in NEXT on the thin grid, before the final diagnostic fixes. |

The full export establishes the queue sequence. The screenshots establish the pictured HUD and Hierarchy states. Earlier duplicate diagnostic messages belong to step 112.

## Game Lifecycle (Steps 114–118)

### Developer Play Mode evidence

The supplied Console export contains six scene initializations, 23 current-piece entries, 23 next-piece entries, and 18 landings. The 17 successful NEXT-to-current transitions all matched within their own scene session. Sixteen occurred in the completed game and one occurred in the following session.

| Evidence | Observed result |
| --- | --- |
| Completed game | All 17 spawned pieces landed. The run included five squares, six lines, two corners, and four stairs. Row index 1 cleared and the score reached 100. The final queued StairPiece was blocked and the Console logged `Game Over!` once. |
| Pause capture | The portrait Game view shows **PAUSED**, **Resume**, and **Restart**, with the golden-orange LinePiece still visible in NEXT. A later capture shows a fresh run after the paused state. |
| Game Over capture | The HUD and overlay both show 100. The finished stack remains visible, NEXT is empty, and no active piece or preview object is shown in the Hierarchy. The Console shows 57 informational messages, zero warnings, and zero errors. |
| Fresh run after Game Over | The stack is empty, the score is zero, a square is active, and a stair is in NEXT. The Console shows 59 informational messages, zero warnings, and zero errors. The full export continues after this capture. |

The developer separately confirmed that Escape and Resume work and that gameplay keys are blocked during pause. The captures and logs establish the scene states and sequence. The exact restart click sequence, pause duration, and Escape during Game Over were outside the developer's reported checks.

### Automated Play Mode tests

Three tests passed in Unity 6000.6.9f1 on both the original run and the milestone rerun in a temporary project copy. They covered pause and input suppression, normal falling and Soft Drop, movement and both rotations, Hard Drop and queue transitions, a scored row clear, terminal Game Over with preview cleanup, and repeated restarts without duplicate scene objects. The tests used synthetic keyboard input and invoked the scene's button events directly. The harness and result files were retained locally for the rerun and live outside this repository.

### Manual regression checklist

To repeat the checks, open **Assets > Scenes > SampleScene**, choose **Portrait 9:16** in the **Game** tab, open **Window > General > Console**, and press **Play**.

| Action | Expected result |
| --- | --- |
| Start Play Mode and watch the first piece. | One active piece spawns and falls, **Score: 0** appears, **NEXT** shows one upcoming piece, and the Pause button is visible. |
| Click **Pause**, wait longer than a second, then press Left, Right, X, Z, and Space and hold Down. | **PAUSED** offers Resume and Restart. The piece stays in place and the stack, score, and NEXT preview remain unchanged. |
| Click **Resume**, then pause and resume with Escape. | The overlay closes each time you resume. Falling continues from its saved progress, with no accumulated drop after the pause. A gameplay key pressed in the same frame as Escape to resume does not move the piece. |
| Move, rotate, soft-drop, and hard-drop pieces, then complete a row. | Valid movement and rotation still work, the next piece matches the prior preview, the row clears, blocks above shift down, and a single-row clear adds 100 points. |
| After scoring, hard-drop pieces into a central stack until the spawn area is blocked. | **GAME OVER** shows the same score as the HUD. The final stack remains behind the overlay, the NEXT panel has no preview blocks, and the Console reports `Game Over!` once for that run. Escape and gameplay keys leave the result unchanged. |
| Click **Restart** on Game Over. Stack a few blocks, then open Pause and click **Restart**. Repeat the pause restart twice. | Each reload starts with an empty stack, **Score: 0**, one active piece, one upcoming preview, and the overlay hidden. In the Hierarchy, check for one GameManager, one PlacedBlocks container, one Canvas, and one EventSystem. Each button click triggers one action. |
| Inspect both overlays and the HUD at 9:16, then check the Console. | Headings, score, and buttons stay readable and clickable. The board remains visible around the overlay. No new errors or warnings appear during the run. |

## Difficulty Progression and High Score (Steps 119–123)

### Developer Play Mode evidence

The Console export contains 50 current-piece records, 50 NEXT records, 49 landings, and two scene initializations. The first session had one spawn and no landings. The second had 49 spawns and 49 landings, with all 48 within-session NEXT transitions matching. Across the export, 15 stairs, 14 lines, 11 corners, and 10 squares spawned.

The completed run logged ten single-row clears, and Score rose from 100 to 1,000 in 100-point increments. The final queued StairPiece was blocked and the Console logged one Game Over event. The progression screenshots show the full 10×20 board at Portrait 9:16, Level 2 at ten lines, and Score and High Score both at 1,000. The Game Over capture preserves those values and shows 180 informational messages, zero warnings, and zero errors. A later run is pictured after its first clear, with Score 100, Level 1, Lines 1, and High Score still 1,000. The exported log ends at Game Over and does not include that later run.

The developer reported that Level 2 felt faster, that Escape and the UI buttons both pause and resume, and that Restart works from both overlays. Restart from Pause reset the run and kept the record. The developer also confirmed that Escape leaves Game Over in place and that High Score 1,000 survived fully closing and reopening Unity Editor. The fall-speed observation was qualitative. The action sequence and the Editor relaunch are developer confirmations separate from the captured screens and exported log.

### Automated Play Mode tests

The implementation report recorded nine passing tests, and all nine passed again during publication in Unity 6000.6.9f1. Seven covered the board-clearing path, cumulative and multi-row counts, levels, gravity, movement, both rotations, drops, pause, Game Over, restart, the NEXT queue, and HUD geometry. The geometry checks passed at 9:16, 5:8, and 3:4, and the TextMeshPro bounds tests covered ten-digit values.

The other two tests saved High Score 1,200 in one Editor process and loaded it from disk in a separate Editor process. The temporary test project's application identity isolated its PlayerPrefs from the developer's profile. The tests used synthetic keyboard input and direct button events. The harness and result files stayed outside the repository.

## Complete Piece Set (Steps 124–128)

### Geometry audit

The original SquarePiece and LinePiece matched O and I. CornerPiece and StairPiece had three and five connected cells respectively. The developer approved retaining both as inactive legacy assets and adding the five missing tetrominoes. The [prefab audit](ARCHITECTURE.md#prefab-footprints) lists the exact footprints and pivots. The seven active shapes each contain four distinct, orthogonally connected cells, and their normalized rotations preserve the S/Z and J/L mirror distinctions.

### Developer Play Mode evidence

The Console export contains 33 current-piece records, 33 NEXT records, 32 landings, two scene starts, and one Game Over. All 31 within-session NEXT transitions matched. The first run accounts for 32 spawns and all 32 landings. The second begins with SquarePiece active and JPiece queued. The final NEXT from the first run was excluded from cross-session comparison. Neither legacy piece appeared in either role.

| Active prefab | Recorded selections |
| --- | ---: |
| TPiece | 6 |
| LPiece | 6 |
| LinePiece | 5 |
| SquarePiece | 5 |
| ZPiece | 5 |
| SPiece | 4 |
| JPiece | 2 |

The run logged two single clears for scores of 100 and 200. A SquarePiece landing then cleared two rows at once and added 300 points for a score of 500. Both `Full row: 4` records belong to that single double-clear operation. After a clear, the blocks above shift down and the same row index is checked again.

The developer confirmed X/Z rotation, successful kicks at the left and right walls, Soft Drop and Hard Drop, Resume after Pause, Game Over, and Restart retaining High Score. The captures show Score 500, four lines, Level 1, and High Score 1,000. The final capture shows empty NEXT and a Console with 107 messages, zero warnings, and zero errors. The supplied export continues into the next scene. The wall kicks and retained record after Restart are developer confirmations without separate captures of those actions.

### Automated Play Mode tests

All 16 tests reported at implementation passed again in the isolated Unity 6000.6.9f1 test copy. Seven exercised geometry and materials, deterministic reachability, movement and rotation in both directions, both walls and blocked turns, gravity and drops, four-cell locking, and preview fit and transitions. They included a T kick at each wall and a controlled mixed-piece double clear that awarded 300 points. The automated test used synthetic input and controlled board fixtures. The normal-play double clear above came from the developer's run.

The nine progression and lifecycle tests passed again, including storage across separate Unity Editor processes. The test copy used its own PlayerPrefs identity to protect the developer's high score.

## Seven-Bag Randomizer (Steps 129–133)

Step 129 audited the original independent draws and the seven active prefab references. Steps 130–133 implement and exercise the bag against the real GameManager, NEXT preview, and scene reload paths.

### Developer Play Mode evidence

The final Console export contains 264 entries, three `GameManager.Start` sessions, 72 CURRENT records, 72 NEXT records, 70 landings, and one Game Over. The 225-entry partial export is a prefix of that export. Only the final export was counted.

The first run produced 70 successful spawns. All 69 within-session NEXT transitions matched, no legacy piece appeared, and the final queued L could not spawn. The following two sessions began L → I and J → L (CURRENT → NEXT). Each stopped at one successful spawn in the export, so neither contributed a complete bag.

| Bag | Aligned CURRENT sequence |
| ---: | --- |
| 1 | I Z J T L O S |
| 2 | I L S Z O J T |
| 3 | O S I J Z T L |
| 4 | O I J Z S L T |
| 5 | L Z T S O J I |
| 6 | J T S O I L Z |
| 7 | T Z J O L S I |
| 8 | I O T J L Z S |
| 9 | T L Z O S I J |
| 10 | T S L J O Z I |

Each shape appeared ten times in the first run. The only adjacent repeat was I across bags 7 and 8. The longest observed gap was 11 intervening pieces. The theoretical maximum is 12, when a shape appears first in one bag and last in the next.

Fifteen single clears and one double clear produced 17 lines and a final score of 1,800. The captures show score 100 after one clear, score 400 after the double clear, and score 700 at six lines. The 14:42:39 capture shows active Level 2 play at score 1,600 and 15 lines. The 14:42:40 capture shows Pause with the same I queued. Game Over kept the finished board visible, emptied NEXT, and showed Level 2, 17 lines, and a final score of 1,800. High Score rose from 1,000 to 1,800. The Game Over restart capture shows Score 0, Lines 0, Level 1, and High Score 1,800. The Game Over and restart captures show 260 and 262 Console messages respectively, both with zero warnings and errors.

The developer confirmed horizontal movement, X/Z rotation, wall kicks, Soft Drop and Hard Drop, row clearing and scoring, level progression and faster gravity, Pause and Resume, Game Over, and restart from both overlays with the record retained. Restart from Pause and the Resume action are developer confirmations. The captures establish the pictured board and queue states. The developer observed faster gravity without timing the interval manually.

### Automated results

The publication review rechecked the original XML results and Editor logs against the same production files. The counts below are from implementation.

| Suite | Passed | Coverage |
| --- | ---: | --- |
| Randomizer unit tests | 9/9 | First bag, refill on draw eight, valid index range, deterministic seeds, independent instances, null argument, and a scripted repeat across adjacent bags. The aligned-bag check covered 10,000 bags per seed for four seeds. The drought check reached a maximum of 12 intervening pieces across four additional fixed seeds. |
| Unity integration | 6/6 | Exact scene pool, invalid configurations before and during a run, initial active piece and preview, exact draw and NEXT order over four complete bags, preview refresh without a draw, pause and resume, blocked spawn at a bag boundary, and restart from both overlays with a fresh bag and retained High Score. |
| Previous regression suite | 16/16 | Seven-piece gameplay and preview, wall kicks, drops, locking, row clearing and scoring, progression, lifecycle, HUD, and persistence across separate Unity Editor processes. Selection fixtures that used Unity's old independent draws now seed the production bag. |

Each category ran in a separate Unity 6000.6.9f1 Editor process using the same temporary project copy. That copy used its own PlayerPrefs identity. The tests used synthetic input, direct button events, and controlled board fixtures. Unity compilation and standalone C# compilation passed with zero C# compiler warnings or errors.

```sh
for category in SevenBagUnit SevenBagIntegration PieceSet MilestoneSuite WritePersistentRecord ReadPersistentRecord; do
  "$unity" -batchmode -nographics -projectPath "$test_project" \
    -runTests -testPlatform PlayMode -testCategory "$category" \
    -testResults "$test_project/$category.xml" -logFile "$test_project/$category.log"
done
```

Set `unity` to the Unity Editor executable and `test_project` to the isolated copy. The adapted harness is in that copy's `Assets/LifecycleChecks`. The XML results and Editor logs are at its root.

### Manual regression checklist

1. Open `SampleScene` in Unity 6000.6.9f1, set the Game view to **Portrait 9:16**, open **Window > General > Console**, and turn off **Collapse**. Clear the Console before pressing Play.
2. Record the starting High Score. Note the active piece and NEXT. Move with Left/Right, rotate with X/Z, hold Down for Soft Drop, and press Space for Hard Drop. Confirm the previous NEXT becomes active after each successful spawn.
3. Keep one run going through at least 21 spawned pieces if possible. Clear rows as usual and confirm score, lines, and level update. Three complete groups of seven in one run give evidence of two crossed bag boundaries.
4. Pause and confirm that the active piece and NEXT stay the same. Resume and confirm the queued piece still becomes active. Restart from Pause and check the reset board, score, and lines, Level 1, and retained High Score.
5. Play until the spawn is blocked. Confirm the Console reports Game Over once, the finished board remains, and NEXT is empty. Restart from the overlay and check the same reset and retention behavior. Check the Console warning and error counters.

### Console export and analysis

Keep informational messages and their stack traces visible. With the Console list focused, select the entries with **⌘A**, copy with **⌘C**, and paste them into a local plain-text file. If the copied entries lack stack traces, use **Open Editor Log** from the Console menu and copy the relevant session range from `~/Library/Logs/Unity/Editor.log`. Keep the raw file private because it may contain local paths.

- Start a new group at a `Current piece:` entry whose stack trace shows `GameManager.Start` (it may appear as `GameManager:Start ()`). Mark `Game Over!` and Restart boundaries. Compare NEXT only within the same session.
- Use only `Current piece:` entries to group actual spawns into aligned blocks of seven, starting with the first piece in each run. Each complete group should contain SquarePiece, LinePiece, TPiece, SPiece, ZPiece, JPiece, and LPiece once. A partial final group is valid.
- Compare each `Next piece:` with the following successful `Current piece:` in that run. A queue entry at a blocked spawn has no matching CURRENT. Matching shapes across two bags are valid.

## Ghost Piece (Steps 134–138)

Step 134 reviewed the existing collision, movement, and locking order. Steps 135–138 share the landing-distance query between Hard Drop and a visual-only Ghost, synchronized after movement.

### Developer Play Mode evidence

The final Console export contains 107 informational entries across five scene starts, with 34 successful spawns, 34 NEXT records, 31 landings, two single-row clears, and two Game Over events. All 29 within-session NEXT transitions matched. The earlier export is an exact byte prefix and was excluded from the counts. No legacy pieces appeared.

| Run | CURRENT sequence | NEXT matches |
| ---: | --- | ---: |
| 1 | LTISJOZS | 7/7 |
| 2 | JLOIZTSOTIL | 10/10 |
| 3 | JS | 1/1 |
| 4 | TOLISJZISTJZ | 11/11 |
| 5 | Z | 0/0 |

Runs 1, 2, and 4 each start with one complete aligned bag containing all seven shapes. The remaining partial bags are excluded from that count. At Game Over, the final queued piece does not spawn.

The developer confirmed left/right movement, both rotations, wall kicks, Soft Drop and gravity, and that Hard Drop landed on the Ghost's projected cells. The developer also confirmed a stationary Ghost during Pause, Resume, and Restart from both Pause and Game Over. These checks cover behavior across frames. The exported logs establish scene starts and queue transitions, while the screenshots establish the pictured board states.

The captures show the Ghost over an uneven stack and beneath the Pause overlay at score 200 and two lines. Game Over retains the finished board and clears Ghost and NEXT. The final restart capture shows an active Z with its Ghost, J in NEXT, Score and Lines at zero, Level 1, and High Score 1,800. Its Console shows zero warnings and zero errors.

### Automated results

Seven new headless Play Mode tests passed in Unity 6000.6.9f1. An independent column-scan reference checked all seven shapes in four orientations at the left edge, center, and right edge across four board layouts. Other fixtures covered floating obstacles, zero distance, and invalid or locked pieces. The tests compared projections with actual Hard Drop placements, including a double clear and the next spawn.

The integration checks verified movement synchronization in the same frame, rotation and wall kicks, blocked rotation, gravity and Soft Drop, visibility on the locking frame, four reused renderers, and unchanged bag and NEXT consumption. Pause, both restart routes, Game Over, manager disabling, and manager destruction were also exercised.

All 31 prior tests ran again with the original harness during implementation and passed. The publication review rechecked the original XML and Editor logs, then reran all 39 tests in the same isolated project with byte-identical production files. All 39 passed again. Unity and standalone C# compilation passed with zero C# warnings or errors in the final headless runs. Tests used synthetic input and controlled boards in a temporary project with its own PlayerPrefs identity.

```sh
for category in GhostPiece SevenBagUnit SevenBagIntegration PieceSet MilestoneSuite WritePersistentRecord ReadPersistentRecord; do
  "$unity" -batchmode -nographics -projectPath "$test_project" \
    -runTests -testPlatform PlayMode -testCategory "$category" \
    -testResults "$test_project/$category.xml" -logFile "$test_project/$category.log"
done
```

The same headless command reran the strengthened Ghost assertions with `GhostPiece-final.xml` and `GhostPiece-final.log`. An eighth new test passed using the actual URP camera and lighting with Metal. Offscreen pixel checks verified that the Ghost was visible in an empty cell, the grid drew over it, and an opaque block covered it at the same cell.

```sh
"$unity" -batchmode -projectPath "$test_project" \
  -runTests -testPlatform PlayMode -testCategory GhostRender \
  -testResults "$test_project/GhostRender.xml" -logFile "$test_project/GhostRender.log"
```

The harness is in the isolated project's `Assets/LifecycleChecks`. XML results and Editor logs are at its root.

### Manual regression checklist

1. Open `SampleScene` in Unity 6000.6.9f1, set the Game view to **Portrait 9:16**, open the Console, and start Play Mode. Note the High Score. On the empty board, confirm the Ghost matches the active shape and tint and appears below it at reduced opacity.
2. Move left and right with the arrow keys. Rotate clockwise and counterclockwise with **X/Z** and try a wall kick at each edge. Check that the Ghost follows successful moves and turns and stays put when a move is rejected. Repeat across all seven shapes.
3. Build an uneven stack and move the piece over it. Include a block with a gap beneath it. The Ghost should stop above the first obstruction. Compare that forecast with the cells occupied immediately after pressing **Space**.
4. Observe normal gravity and hold **Down** for Soft Drop. The Ghost should stay at the same landing cells while the piece falls straight toward it and disappear at contact or lock. Clear a row and check the new piece's projection against the shifted board.
5. Pause with a visible Ghost, confirm it stays stationary, and Resume. Restart from Pause and check that the board and Ghost reset while High Score stays.
6. Trigger Game Over. Check that Ghost and NEXT disappear while the finished board remains. Restart from the overlay, confirm a fresh Ghost and retained record, and check the Console warning and error counters.

Useful evidence includes captures of the empty board, after horizontal movement and rotation, above an uneven stack, before and after the same Hard Drop, during Pause, at Game Over, and immediately after Restart.

### Known visual limitation

In an earlier manual session, shrinking the Unity Game view at Portrait 9:16 made the golden I in NEXT appear to merge into rectangular segments, made grid lines look uneven, and reduced HUD readability. The cause remains unconfirmed. The release candidate checks the board and HUD geometry at five sizes. A visual check of grid and preview readability at fractional browser scales remains open. Phone layouts and touch controls are outside this release.

## v0.1.0 release candidate (Steps 139–149)

**42 Unity checks passed, with zero failures and zero skips.** The suite ran in an isolated project with a separate PlayerPrefs identity. The earlier fixtures now start a run with the Play button and verify in-place session cleanup and immediate High Score saves.

| Unity check | Passed | Coverage |
| --- | ---: | --- |
| Headless Play Mode regression | 39/39 | Ghost geometry, input and locking, seven-piece rotation and wall kicks, seven-bag order and NEXT, scoring and progression, session navigation, and five viewport geometries. |
| Metal rendering | 1/1 | Actual URP pixels show the Ghost in an empty cell, keep grid lines visible, and prioritize opaque placed blocks. |
| PlayerPrefs across Editor processes | 2/2 | A score is written in one process and read in the next. |
| Session stress | Included above | 32 cycles through Pause and Game Over, with rapid repeated button actions and checks for cleared board arrays, previews, and retained records. |

Controlled Unity fixtures cover single, double, triple, and four-row scoring, including consecutive rows and level changes. The browser run below used normal play.

### Developer browser validation

On **December 20, 2026**, the developer completed all seven remaining checklist items in desktop Safari and Chrome on macOS, using the release ZIP extracted and served over loopback HTTP. The developer confirmed:

- Safari and Chrome opened the game. Main Menu, Play, and fullscreen worked.
- Movement, NEXT, Ghost, scoring, and progression worked. In Safari, the run reached **1,700 points, 15 cleared lines, and Level 2**.
- Resume preserved the run. Restart and Main Menu worked from both Pause and Game Over.
- High Score 1,700 survived restarting a game, refreshing the page, fully closing Safari, and reopening it on the same origin.
- Substantial browser-window resizing preserved the board and HUD layout.

### Browser QA gallery

| Safari Main Menu | Safari fullscreen gameplay | Safari Pause |
| --- | --- | --- |
| <img src="images/gameplay/v010-safari-menu.png" alt="Title screen showing Play and High Score 0" width="155"> | <img src="images/gameplay/v010-safari-fullscreen.png" alt="Playfield during the fullscreen run, with an orange L, its Ghost, and a blue J in NEXT" width="155"> | <img src="images/gameplay/v010-safari-pause.png" alt="Pause overlay with Resume, Restart, and Main Menu and the queued blue J beside it" width="155"> |

| Safari Level 2 | Safari Game Over | Safari fresh run |
| --- | --- | --- |
| <img src="images/gameplay/v010-safari-level-two.png" alt="Active run at 1,700 points, Level 2, and 15 cleared lines" width="155"> | <img src="images/gameplay/v010-safari-game-over.png" alt="Final score 1,700 with Restart and Main Menu visible and NEXT empty" width="155"> | <img src="images/gameplay/v010-safari-restart.png" alt="Fresh run at Score 0 and Level 1, with High Score 1,700 retained" width="155"> |

| Safari resized viewport | Chrome gameplay |
| --- | --- |
| <img src="images/gameplay/v010-safari-resized-window.png" alt="Board, HUD, controls, and Pause overlay fit inside a smaller Safari game viewport" width="300"> | <img src="images/gameplay/v010-chrome-gameplay.png" alt="Active red Z, its Ghost, and purple T in NEXT running in Chrome" width="155"> |

The nine original captures show the menu in a browser window and in fullscreen, fullscreen gameplay and Pause, the Level 2 run, Game Over, the fresh run, the resized Pause screen, and gameplay in Chrome. The fullscreen originals display **Exit fullscreen**. The resized original shows the smaller browser window. The public crops remove browser and desktop details. Button transitions, refresh and relaunch persistence, and play across resizing are based on the developer's report.

### Build and distribution checks

The Web build took 3 minutes 32 seconds with **three Unity-reported warnings and zero errors**. Unity's IL2CPP backend emitted separate generated C++ files for the TextMeshPro parsing initializer and the world-space and UI text-mesh methods to handle their compilation cost. The browser evidence shows the menu, overlays, and HUD text rendering. See the [exact build warnings](RELEASE.md#build-warnings).

The archive is 15.11 MB and extracts to 51.05 MB. The archive checksum, file contents served over HTTP, and tested production inputs were verified. The loopback server log showed successful game asset requests, cached revalidations, and optional browser icon lookups returning 404. The log covers only that server and does not capture outbound browser traffic. No browser performance benchmarks were recorded.

## Remaining Checks

- After authorization, smoke-test the hosted itch.io frame in Safari and Chrome. Check loading, input and fullscreen, browser Console and Network, and High Score after a reload on the hosted origin.
- Firefox, private or restricted browser storage, mobile, and standalone-player relaunch are outside this validation.
- Triple and four-row scoring passed controlled tests. Those cases and ten-digit HUD values remain unconfirmed in normal play.

## Rotation and Spawn Checks

Step 128 closed the manual wall-kick and normal-play mixed-piece double-clear checks. The table retains those scenarios for regression testing. The specific LinePiece turn and the blocked-rotation case can also be repeated in the editor.

| Scenario | Expected result |
| --- | --- |
| Inspect a fresh spawn for each shape | The highest blocks occupy row 19 and the prefab is centered as closely as the grid permits. |
| Press X, Z, and Up Arrow on a falling line | X turns clockwise, Z turns counterclockwise, and Up Arrow has no effect. |
| Turn a vertical line back to horizontal near each wall | A valid horizontal offset lets the turn succeed without crossing the board edge. |
| Attempt a turn where all offsets hit a boundary or placed blocks | The turn leaves the piece orientation and position unchanged. |
| Turn a square in open space | The square turns in place and keeps the same footprint. |
| Clear multiple rows in a single landing with mixed pieces | Completed rows disappear, blocks above shift down, and the score matches the number cleared together. |

## Import and Repository Notes

- Unity logged a warning because the bundled Liberation Sans `.meta` uses TrueTypeFontImporter version 2 and Unity expects at least version 4. The log shows a successful import. The original metadata stays intact.
- TextMeshPro Essentials files match the installed uGUI package archive byte for byte, including its [font license](../Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt). Whitespace shipped in those files is an exception for the original import. Check whitespace normally for project-authored files and verify the imported files against the archive when reviewing the exception.
- The package's default sprite asset GUID did not resolve in the project or installed package cache. The score uses its assigned font and material and does not use inline sprites. The audit also flagged pre-existing unresolved references in the 2D scene template and renderer probe-debug settings. These are separate from the score scene's references.

## Technical Screenshot Gallery

### Step 138 Ghost Piece run

The final restart capture shows 107 informational messages, zero warnings, and zero errors.

<img src="images/technical/ghost-138-console-counters.png" alt="Unity Console counters after restart show 107 informational messages, zero warnings, and zero errors" width="166">

### Step 133 seven-bag run (historical)

| First draw | Double clear | Paused at Level 2 | Game Over | Record retained |
| --- | --- | --- | --- | --- |
| <img src="images/gameplay/seven-bag-133-start.png" alt="Golden I active, red Z in NEXT, and the previous high score of 1000" width="144"> | <img src="images/gameplay/seven-bag-133-double-clear.png" alt="Blue J active after a double clear raises score to 400 and lines to three" width="144"> | <img src="images/gameplay/seven-bag-133-paused.png" alt="Pause overlay with 1600 points, 15 lines, and the golden I still in NEXT" width="144"> | <img src="images/gameplay/seven-bag-133-game-over.png" alt="Finished board with final score and high score of 1800, 17 lines, and empty NEXT" width="144"> | <img src="images/gameplay/seven-bag-133-restart.png" alt="Fresh run with an orange L active, Score and Lines at zero, and High Score 1800" width="144"> |

| Level 2 active | Double-clear Console |
| --- | --- |
| <img src="images/gameplay/seven-bag-133-level-2.png" alt="Active green S at Level 2, score 1600, 15 lines, and an I in NEXT" width="144"> | <img src="images/technical/seven-bag-133-double-clear-console.png" alt="Unity Console shows a two-row clear and score 400" width="430"> |

| Game Over counters | Restart counters |
| --- | --- |
| <img src="images/technical/seven-bag-133-game-over-counters.png" alt="Unity Console counters show 260 messages, zero warnings, and zero errors at Game Over" width="166"> | <img src="images/technical/seven-bag-133-restart-counters.png" alt="Unity Console counters show 262 messages, zero warnings, and zero errors after Restart" width="166"> |

### Step 128 complete piece set (historical)

| Z in play, L queued | S in play, T queued | O in play, J queued | Paused after double clear | All seven colors | Game Over |
| --- | --- | --- | --- | --- | --- |
| <img src="images/gameplay/pieces-128-z-and-l.png" alt="Red Z near the left wall with an orange L in NEXT" width="120"> | <img src="images/gameplay/pieces-128-s-and-t.png" alt="Green S falling above placed blocks with a purple T in NEXT" width="120"> | <img src="images/gameplay/pieces-128-o-and-j.png" alt="Turquoise O with blue J in NEXT at score 200 and two lines" width="120"> | <img src="images/gameplay/pieces-128-double-clear-paused.png" alt="Pause overlay with 500 points and four cleared lines after the double clear" width="120"> | <img src="images/gameplay/pieces-128-all-seven-colors.png" alt="Purple T in play, golden-orange I queued, and all seven piece colors visible" width="120"> | <img src="images/gameplay/pieces-128-game-over.png" alt="Game Over at score 500 and four lines, high score 1000 retained, NEXT empty" width="120"> |

| Double-clear result | Final landing and Game Over |
| --- | --- |
| <img src="images/technical/pieces-128-double-clear-console.png" alt="Console shows Full row 4, two cleared rows, and score 500" width="430"> | <img src="images/technical/pieces-128-game-over-console.png" alt="Console shows LinePiece queued, a landing, and the Game Over message" width="430"> |

The focused double-clear crop shows one of the repeated row-index entries. The raw export shows two entries and a single `Cleared rows: 2` result. The final Console counters show 107 informational messages, zero warnings, and zero errors.

<img src="images/technical/pieces-128-game-over-counters.png" alt="Unity Console counters showing 107 messages, 0 warnings, and 0 errors" width="162">

### Step 123 progression run (historical)

| Starting HUD | Paused | Level 2 | Game Over | Record retained |
| --- | --- | --- | --- | --- |
| <img src="images/gameplay/progression-123-initial-hud.png" alt="Full portrait board with Score and High Score at zero, Level 1, and zero cleared lines" width="144"> | <img src="images/gameplay/progression-123-paused.png" alt="Pause overlay with Resume and Restart while a golden line remains in NEXT" width="144"> | <img src="images/gameplay/progression-123-level-2.png" alt="Level 2 at ten cleared lines with Score and High Score both 1000" width="144"> | <img src="images/gameplay/progression-123-game-over.png" alt="Game Over with Final score 1000, Level 2, ten lines, and empty NEXT" width="144"> | <img src="images/gameplay/progression-123-retained-high-score.png" alt="Later run at Level 1 with Score 100 and one cleared line while High Score stays at 1000" width="144"> |

| Tenth line and score | Blocked spawn |
| --- | --- |
| <img src="images/technical/progression-123-row-clear-console.png" alt="Unity Console shows a clear at row index 10, one row cleared, and score 1000" width="430"> | <img src="images/technical/progression-123-game-over-console.png" alt="Unity Console shows StairPiece queued, a landing, and the Game Over message" width="430"> |

The Game Over screenshot shows 180 informational messages, zero warnings, and zero errors.

<img src="images/technical/progression-123-game-over-counters.png" alt="Unity Console counters showing 180 messages, 0 warnings, and 0 errors" width="168">

### Step 118 lifecycle run (historical)

| Fresh run | Paused | Row cleared | Game Over | Fresh run after Game Over |
| --- | --- | --- | --- | --- |
| <img src="images/gameplay/lifecycle-118-line-next.png" alt="Pink stair in play and a golden-orange line queued in NEXT" width="144"> | <img src="images/gameplay/lifecycle-118-paused.png" alt="Paused overlay with Resume and Restart buttons while the line stays in NEXT" width="144"> | <img src="images/gameplay/lifecycle-118-score-100.png" alt="Score 100 with a purple corner queued above the mixed stack" width="144"> | <img src="images/gameplay/lifecycle-118-game-over.png" alt="Game Over overlay shows final score 100 over the finished stack, with an empty NEXT panel" width="144"> | <img src="images/gameplay/lifecycle-118-restarted.png" alt="Score zero and a turquoise square falling over an empty settled board, with a pink stair in NEXT" width="144"> |

| Row clear and score | Blocked spawn |
| --- | --- |
| <img src="images/technical/lifecycle-118-row-clear-console.png" alt="Unity Console lists full row 1, one cleared row, and score 100" width="430"> | <img src="images/technical/lifecycle-118-game-over-console.png" alt="Unity Console lists StairPiece next, followed by Piece landed and Game Over" width="430"> |

The Game Over capture shows 57 informational messages, zero warnings, and zero errors.

<img src="images/technical/lifecycle-118-game-over-counters.png" alt="Game Over Console counters showing 57 messages, 0 warnings, and 0 errors" width="158">

### Step 113 final run (historical)

The start of the final run shows SquarePiece active and CornerPiece queued. The Console entries match the board and the visible NEXT preview.

<img src="images/technical/next-113-corner-editor.png" alt="Step 113 Hierarchy, board, and Console showing SquarePiece active and CornerPiece next" width="760">

At Game Over, the final score is 100 and NEXT is empty. The Hierarchy no longer shows an active piece or preview shape. The Console reports 79 informational messages, zero warnings, and zero errors.

<img src="images/technical/next-113-game-over-editor.png" alt="Step 113 Game Over with score 100, an empty NEXT panel, and Console counters of 79 messages, zero warnings, and zero errors" width="760">

| Step 113 · Corner queued | Step 113 · Game Over | Step 112 · Square queued | Step 112 · Stair queued |
| --- | --- | --- | --- |
| <img src="images/gameplay/next-113-corner.png" alt="Purple corner in NEXT while a turquoise square falls on the thicker grid" width="172"> | <img src="images/gameplay/next-113-game-over-score-100.png" alt="Score 100 and an empty NEXT panel after a blocked spawn, before the Game Over overlay was added" width="172"> | <img src="images/gameplay/next-112-square.png" alt="Turquoise square in NEXT and a golden-orange line on the earlier thin grid" width="172"> | <img src="images/gameplay/next-112-stair.png" alt="Pink stair in NEXT above a mixed stack on the earlier thin grid" width="172"> |

### Original four-piece thumbnails (historical)

| SquarePiece | LinePiece | CornerPiece | StairPiece |
| --- | --- | --- | --- |
| <img src="images/pieces/square.png" alt="Unity prefab thumbnail of a turquoise two-by-two square" width="90" height="90"> | <img src="images/pieces/line.png" alt="Unity prefab thumbnail of a golden-orange horizontal line" width="90" height="90"> | <img src="images/pieces/corner.png" alt="Unity prefab thumbnail of a purple corner" width="90" height="90"> | <img src="images/pieces/stair.png" alt="Unity prefab thumbnail of a pink stair rising to the right" width="90" height="90"> |
| 4 blocks · pivot `(1, 1, 0)` | 4 blocks · pivot `(1, 0, 0)` | 3 blocks · pivot `(1, 1, 0)` | 5 blocks · pivot `(1.5, 1.5, 0)` |

### Earlier gameplay showcase

| Four shapes in play | Stair rotation | Live score | Earlier Game Over milestone |
| --- | --- | --- | --- |
| <img src="images/gameplay/four-shapes.png" alt="A pink stair falling above turquoise squares, purple corners, and golden-orange lines" width="172"> | <img src="images/gameplay/stair-rotated.png" alt="A pink stair rotated to face right above a line and square" width="172"> | <img src="images/gameplay/score-200.png" alt="Score 200 above a stack of all four piece types" width="172"> | <img src="images/gameplay/mixed-game-over.png" alt="Cyan squares and lines reaching the spawn area in the earlier two-shape build" width="172"> |
| Four colors distinguish the shapes. | The stair turns around its local pivot. | Two separate single-row clears add 200 points. | Step 96 capture from before distinct piece colors. |

### Steps 94–108

| Capture | Evidence |
| --- | --- |
| [Mixed-piece score at 200](images/technical/score-200-editor.png) | Two separate single-row clears. The Console records 100 and 200, and the HUD matches the final total. |
| [Four shapes in play](images/technical/four-shapes-editor.png) | A mixed stack and four prefab thumbnails in the Project panel. |
| [Line prefab](images/technical/line-prefab-editor.png) | The golden-orange line and its four child blocks. |
| [Empty prefab array](images/technical/empty-array-editor.png) | Deliberate validation test. Unity logs `No piece prefabs assigned!`. |
| [Missing prefab entry](images/technical/missing-prefab-editor.png) | Deliberate validation test. Unity logs `Piece prefab is missing!`. |
| [Step 96 Game Over](images/technical/mixed-game-over-editor.png) | Earlier two-shape build with cyan pieces. The Console confirms a blocked spawn. |

Additional Game view crops show the [step 98 color distinction](images/gameplay/two-colors.png), a [vertical line during the rotation milestone](images/gameplay/vertical-rotation.png), and an [active stair in step 106](images/gameplay/stair-active.png). The captures document those states. They do not establish successful wall kicks at both walls or a simultaneous mixed-piece multi-row clear.

### Earlier development milestones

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

## Frozen Mosaic v0.1.1 candidate

Frozen Mosaic changes the presentation while retaining the seven-bag game loop, board geometry, input bindings, scoring, and save key. The landing guide checks still compare its cells against Hard Drop and test the draw order against solid blocks. The approved art change moves the raster sample to the frost stroke and checks that the center is transparent. The scene tests expect the Tesselumi menu title.

### Automated Unity checks

Unity 6000.6.9f1 passed all 42 existing checks in an isolated project. The run covered 39 Play Mode cases, one Metal raster case for the landing guide, and two separate processes that wrote and reloaded a High Score record. The raster check verifies a visible stroke, a clear center, stable grid pixels, and occlusion by a solid block.

### Developer browser validation

On December 21, 2026, the developer completed the manual checks in Safari and Chrome against the checksum-verified Frozen Mosaic Web candidate.

| Area | Developer-confirmed result |
| --- | --- |
| Presentation | The Main Menu, winter branding, all seven tile designs, small-window layout, and fullscreen worked. |
| Gameplay | Movement, rotation, landing, NEXT, and the frost Ghost matching Hard Drop worked. Line clearing triggered the ice effect and updated the score and High Score. |
| Session controls | Pause, Resume, Restart, Main Menu, and Game Over worked. The High Score survived Restart and reloading the same browser URL. |
| Browser observations | The developer reported no noticeable freezes or new browser Console errors. Browser frame rate and frame times were unmeasured. |

### Browser screenshot evidence

The 12 original captures show the Tesselumi menu, active play in Safari and Chrome, the landing guide and NEXT, Pause, Game Over, and a fresh Safari run. The Safari HUD shows Score **400**, High Score **400**, **3** cleared lines, and **Level 1**. Game Over shows a final score of **400**. The following capture shows Score **0** and High Score **400**. The developer confirmed Restart between those two captures.

| Safari Pause | Safari after Restart |
| --- | --- |
| <img src="images/gameplay/v011-safari-pause.png" alt="Paused Safari game with Resume, Restart and Main Menu, with the landing outline visible" width="160"> | <img src="images/gameplay/v011-safari-restart.png" alt="New Safari run with Score 0, High Score 400, Level 1 and zero cleared lines" width="160"> |

See the [README gameplay gallery](../README.md#gameplay-screenshots) for the menu, 400-point run, Game Over, and Chrome gameplay. The stills show the visible states and counters. Ghost and Hard Drop matching, the ice-clear animation, persistence after browser reload, small-window and fullscreen behavior, and Console observations are developer-confirmed checks.

### Unity captures and render cost

The local captures are under `Builds/Tesselumi-v0.1.1/Evidence/`. The Unity fixture rendered the production scene at 720×1280 and 1280×720. It staged the seven-piece display, completed row, and blocked spawn so each visual state could be captured. It also checked the NEXT block count, menu-only snowfall, ice burst expiration, and the transition to Game Over.

A separate Unity Metal check rendered the same static portrait board and active square for both versions. It timed 60 world renders with a one-pixel readback after 10 warmup renders. The median was 0.690 ms for v0.1.0 and 0.960 ms for v0.1.1. The 95th percentiles were 0.912 and 1.907 ms. These measurements exclude the HUD and browser and do not establish browser frame rates. The new source PNGs total 17,435 bytes. The effects cap their pools at 24 menu flakes and 32 ice shards.

### Public Web package smoke test

The developer confirmed all 10 manual checks on `Tesselumi-v0.1.1-Web-Public.zip`, with each check passing in desktop Safari and Chrome.

| Check | Safari | Chrome |
| --- | --- | --- |
| Player terms notice is visible before Play | Pass | Pass |
| The local player terms link opens | Pass | Pass |
| Keyboard controls work after clicking Play | Pass | Pass |
| The layout remains usable in a narrow window | Pass | Pass |
| Entering and exiting fullscreen works | Pass | Pass |

The four Unity player files match those used for the earlier 42 automated Unity checks byte for byte.

### Hosted itch.io validation

The developer published [Tesselumi on itch.io](https://nikikikl.itch.io/tesselumi) on December 22, 2026 and tested the public build in desktop Chrome. Unity WebGL loaded, and the developer verified keyboard controls, scoring, line clearing, level progression, the Ghost and NEXT previews, Game Over and restart, High Score persistence between sessions, fullscreen, and the Player Terms notice. The hosted run reached **2,100 points, 20 cleared lines, and Level 3**.

An independent check received HTTP 200 from the public page without authentication. In a separate unsigned-in browser session, **Run game** loaded the Tesselumi main menu and the Player Terms link opened the hosted terms. The gameplay and persistence results above are from the developer’s longer run.

Hosted Safari, Firefox, and mobile remain unverified. Browser performance was unmeasured.

### Desktop browser review

Serve only the extracted candidate Web folder. From the repository root, run `python3 -m http.server 8765 --bind 127.0.0.1 --directory Builds/Tesselumi-v0.1.1/Web` and open `http://127.0.0.1:8765/` in Safari or Chrome.

1. Check that the title, emblem, tagline, snowfall, and Play button remain readable at portrait and landscape sizes. Resize the window and enter and exit fullscreen.
2. Start a game and click the canvas. Check Left/Right, X/Z, the Down Arrow, Space, and Escape. Compare NEXT with the following spawn and the frost outline with the actual Hard Drop landing.
3. Look at all seven pieces over at least one full bag. Check that active, landed, and NEXT tiles keep their markings and colors. Fill a row and check the short ice burst, the block shift, and the score.
4. Use Resume, Restart, and Main Menu from Pause. Block the spawn to exercise Game Over, then try Restart and Main Menu. Check that snowfall appears only in the main menu.
5. Set a high score, refresh, and close and reopen the same URL. Keep the same browser profile and URL for the persistence check. A new local port or hosted path can have separate storage.
6. In the browser’s developer tools, check for Console errors and verify that the loader, framework, WebAssembly, and game data requests succeed.
