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

The developer reported zero errors and warnings in the final Play Mode Console.

## Remaining Checks

- The switch values for one, three, and four rows were checked in source. Those cases have no reported Play Mode verification.
- Try several Game view sizes and aspect ratios. The score is a top-center 18 px label on a constant-pixel-size canvas, so the scale and spacing relative to the board can vary.
- Verify a Web build and browser behavior before release.

## Import and Repository Notes

- Unity logged a warning because the bundled Liberation Sans `.meta` uses TrueTypeFontImporter version 2 and Unity expects at least version 4. The log shows a successful import. The original metadata stays intact.
- TextMeshPro Essentials files match the installed uGUI package archive byte for byte, including its [font license](../Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt). Whitespace shipped in those files is an exception for the original import. Check whitespace normally for project-authored files and verify the imported files against the archive when reviewing the exception.
- The package's default sprite asset GUID did not resolve in the project or installed package cache. The score uses its assigned font and material and does not use inline sprites. The audit also flagged pre-existing unresolved references in the 2D scene template and renderer probe-debug settings. These are separate from the score scene's references.
