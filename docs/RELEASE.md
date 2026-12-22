# Web Release Notes

## Tesselumi v0.1.1 — Frozen Mosaic

Published on itch.io on December 22, 2026. [Play for free in your desktop browser](https://nikikikl.itch.io/tesselumi) · [GitHub Release and verified ZIP](https://github.com/Nikikikl/blockfall-unity/releases/tag/v0.1.1).

The Frozen Mosaic candidate passed developer validation in desktop Safari and Chrome on December 21, 2026. A Safari run reached 400 points, three cleared lines, and Level 1. Restart retained High Score 400, and the developer confirmed persistence after a browser reload. The same candidate passed 42 automated Unity checks before browser validation. See the [developer validation and screenshot evidence](TESTING.md#developer-browser-validation).

Keep the candidate files under the ignored `Builds/Tesselumi-v0.1.1/` folder. The ZIP includes the existing Unity and package notices and the Liberation Sans license. The separate checksum identifies the exact tested archive.

| Web archive | Compressed bytes | Uncompressed game payload bytes |
| --- | ---: | ---: |
| Published BlockFall v0.1.0 | 15,108,679 | 51,041,130 |
| Tesselumi v0.1.1 candidate | 15,129,603 | 51,059,554 |

The game payload is the HTML shell and four Unity player files. Archive sizes include each release’s notices. The candidate built with zero errors and the same three TextMeshPro IL2CPP warnings listed below. The ZIP passed an integrity check, and the loopback server returned the exact extracted player files.

```text
b588fd9cf723523d0c01e4b03d06c5e0905dfe20c873de2f508f418618b30fa0  Tesselumi-v0.1.1-Web.zip
```

### Public Web package

The separate `Tesselumi-v0.1.1-Web-Public.zip` adds a visible footer notice and an accessible local terms page. It retains all four Unity player files and all third-party notices byte for byte. The original, manually tested ZIP and its checksum remain unchanged. This package is the GitHub release attachment and the build the developer uploaded to itch.io.

| Public package | Bytes | SHA-256 |
| --- | ---: | --- |
| `Tesselumi-v0.1.1-Web-Public.zip` | 15,131,019 | `620a95611ed75ff9e2753afc0a36b727354228b46be490e26885601df4bd69fe` |

### Release readiness

- **Local validation complete.** The developer passed the [desktop browser checklist](TESTING.md#desktop-browser-review) in Safari and Chrome. All 42 automated Unity checks passed before publication.
- **Public package verified.** The developer passed all 10 [Safari and Chrome smoke checks](TESTING.md#public-web-package-smoke-test) before GitHub publication. The notice gives players an opportunity to review the [Web player terms](PLAYER-TERMS.md) before play. Enforceability is not guaranteed. The developer accepted the remaining name similarity risk.
- **Hosting verified.** In Chrome on itch.io, the developer reached **2,100 points, 20 cleared lines, and Level 3** and confirmed that High Score persists between sessions. An independent unsigned-in check reached the hosted main menu and opened the Player Terms. Hosted Safari, Firefox, and mobile remain unverified. Browser performance was unmeasured. See the [hosted validation record](TESTING.md#hosted-itchio-validation).

## BlockFall v0.1.0 published release

BlockFall is a keyboard-controlled falling-block puzzle for desktop browsers with WebGL 2 and WebAssembly. The v0.1.0 release passed local Safari and Chrome validation on December 20, 2026.

## Publication artifacts

- `BlockFall-v0.1.0-Web.zip` · tested archive, 15,108,679 bytes.
- `BlockFall-v0.1.0-Web.zip.sha256` · checksum file for the archive.
- [Browser QA crops](TESTING.md#browser-qa-gallery) · images for the release page and README. Use the Level 2 gameplay crop as the lead screenshot.

The ZIP and checksum are kept locally in the ignored `Builds/BlockFall-v0.1.0/` directory. The ZIP has six files, totaling 51,045,599 bytes extracted, with `index.html` at its root and the Liberation Sans notice included. The checksum below identifies the tested ZIP.

```text
45ce153d3e8a96ac64a668b2df090c789b8c72e74d62261395d2175f7b766d5d
```

The packaged files match the extracted copy used for the browser tests. The production scripts, scene, Web template, and player settings match the recorded build inputs. If those inputs change, build a new archive, compute its checksum, and repeat affected validation.

Before preparing a new distribution from this release, review the [separate notice-only candidate and remaining Unity distribution checks](LICENSING.md#release-status-and-distribution-checks).

## Build the Web player

1. Install Unity Editor `6000.6.9f1` with **Web Build Support** in Unity Hub. Open the project at its root.
2. Open **File > Build Profiles**. Choose **Web** and switch to it. Keep [SampleScene](../Assets/Scenes/SampleScene.unity) as the sole enabled scene, using the [shared scene list](../ProjectSettings/EditorBuildSettings.asset).
3. In Web Player Settings, verify the product name **BlockFall**, version **0.1.0**, and **BlockFall** Web template. Use **Disabled** for compression, with debug symbols, diagnostics and native Web threading disabled. Leave **Development Build** unchecked.
4. Choose **Build** and select a fresh folder outside the project. Preserve the generated `index.html` at its root and the files under `Build/`. Include the [Liberation Sans redistribution notice](../Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt) and review the [applicable Web player and package notices](LICENSING.md#web-build-evidence-and-notices) for that build.
5. Serve the folder through HTTP. For a local check, run `python3 -m http.server 8764 --bind 127.0.0.1 --directory /path/to/web-build` and open `http://127.0.0.1:8764/` in a desktop browser. Click **Play** inside the game to begin.

HTTP hosting must serve `.wasm` as `application/wasm`. The uncompressed Unity files need no precompressed-file headers. Hosts can compress transfers normally. The build uses single-threaded WebAssembly, so it requires no cross-origin isolation headers. For a public deployment, use HTTPS. See [Unity's Web build settings](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/building-distribution/web-build-settings) and [deployment documentation](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/building-distribution/deploying).

## Package and validate

Zip the contents of the build folder with `index.html` at the archive root. Include the applicable notices and exclude debug information, Editor logs, caches, and captures. Run `unzip -t BlockFall-v0.1.0-Web.zip` and `shasum -a 256 BlockFall-v0.1.0-Web.zip`. Extract the ZIP to an empty folder and exercise the resulting page over HTTP. itch.io accepts this ZIP as an HTML game and can compress supported files at its CDN. [itch.io HTML5 upload guide](https://itch.io/docs/creators/html5)

## Before publishing

Local validation is complete for the declared desktop scope. The developer confirmed gameplay, scoring and progression, fullscreen, resizing, and session navigation in the browser. The Safari record of 1,700 persisted through a game restart, page refresh, and browser relaunch. The isolated Unity suite passed **42/42**. [Full test results and screenshots](TESTING.md#v010-release-candidate-steps-139149)

After authorization, use the same ZIP in an itch.io preview. Open it in Safari and Chrome and check game loading, keyboard focus, fullscreen, and High Score after a reload. Review the browser Console and Network panels during the hosted check. Unity Web uses IndexedDB. A browser or embed can restrict storage, and the hosted origin has its own record. [Unity PlayerPrefs documentation](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/playerprefs)

Firefox, mobile play, restricted browser storage, and browser performance benchmarks are outside the verified release scope.

## Build warnings

Unity 6000.6.9f1 built the release Web player in 3 minutes 32 seconds. It reported zero errors and the three warnings below.

```text
Warning: [Unity.TextMeshPro] - System.Void TMPro.TMP_TextParsingUtilities::.cctor() - Method was given it's own cpp file because it is large and costly to compile
Warning: [Unity.TextMeshPro] - System.Void TMPro.TextMeshPro::GenerateTextMesh() - Method was given it's own cpp file because it is large and costly to compile
Warning: [Unity.TextMeshPro] - System.Void TMPro.TextMeshProUGUI::GenerateTextMesh() - Method was given it's own cpp file because it is large and costly to compile
```

IL2CPP put the parsing initializer and two mesh generators into separate generated C++ files because of their compilation cost. The build succeeded and the label, HUD, and overlay text is visible in the tested browsers. These warnings require no release fix. The raw toolchain output separately contains Firefox WebGPU and Emscripten `$stackTrace` notices. [Unity IL2CPP documentation](https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/scripting-backends/il2cpp/il2cpp-introduction)

## Security and privacy review

| Severity | Finding and disposition |
| --- | --- |
| Low | Release player settings inherited Unity's enabled analytics submission flag. The candidate sets it to off. Unity service integrations were already disabled. The project template and game scripts define no analytics requests. |
| Low | A new High Score could previously wait for quit or another lifecycle event before saving. The game now saves a new record immediately and handles PlayerPrefs write exceptions. Separate Editor processes and normal Safari reload and relaunch verified persistence. Private storage and the hosted embed remain unverified. |
| Informational | The locked package graph contains 54 Unity built-ins and 17 Unity Registry packages. The release uses URP 17.6.0, Input System 1.20.1, and uGUI 2.6.0, which supplies TextMeshPro. No project-authored native plugin, third-party browser script, network client, or permission request was found. The project includes the Liberation Sans notice with the archive. |
| Informational | Pattern searches of source and 296 reachable history blobs found no credential signatures or tracked private archives. OCR on 77 tracked screenshots found no text matching the targeted account and path patterns. Pattern searches and OCR are limited to what they can detect. |

The review covered project scripts, the browser template, project settings, dependency sources, tracked assets and the packaged file list. The generated Web page references only local runtime files. The archive has no separate symbols or source maps. The verified loopback responses matched the archive and used the expected MIME types. Developer-session server logs show successful asset loads and optional icon requests returning 404. Generated Unity JavaScript contains generic browser APIs and documentation links. A complete browser traffic and permissions trace was unavailable. The original browser QA ZIP is ignored. The public crops contain only the game canvas and omit EXIF metadata.

Unity 6000.6.9f1 is later than the vendor's 6000.6.8f1 fixes for the October 2026 certificate and Brotli advisories. The November Android OpenJDK advisory concerns an Android module absent from this Apple Silicon Web build environment. The September 2025 advisory applies to the listed native platforms. No applicable critical or high issue was confirmed for this candidate in the sources reviewed. This was an advisory and source review, without an exhaustive inventory of components inside the engine runtime. [Unity security updates](https://unity.com/security) · [Brotli advisory](https://activation.unity3d.com/security/unity-brotli-decoder-vulnerability) · [NVD record](https://nvd.nist.gov/vuln/detail/cve-2026-111497) · [Android OpenJDK advisory](https://unity.com/unity-java4shell-vulnerability) · [September 2025 advisory](https://unity.com/security/sept-2025-01)

## itch.io page draft

**Title** · BlockFall

**Short description** · Stack seven shapes, clear rows, and beat your local high score in a keyboard-driven falling-block puzzle.

**Description**

Stack seven colored tetrominoes on a 10×20 board. Use **NEXT** to plan ahead and the translucent **Ghost** to line up your drop. Clear rows to score points. Every ten cleared lines raises the level and speeds up the fall.

Pause whenever you need a break. Resume the same run, start a new one, or return to the menu. Your High Score is saved in the current browser when local storage is available.

- **Controls** · Left and Right move. X and Z rotate. Hold Down for Soft Drop. Space drops and locks. Escape pauses or resumes.
- **Platform** · Tested on desktop Safari and Chrome on macOS. A keyboard is required.
- **Tags** · Puzzle, Falling Blocks, 2D, Singleplayer, Unity.
- **Embed** · HTML Game, 960 × 640 to start. Enable fullscreen if the host allows it.
- **Screenshots** · Use the [Level 2 gameplay](images/gameplay/v010-safari-level-two.png), [Main Menu](images/gameplay/v010-safari-menu.png), and [Game Over](images/gameplay/v010-safari-game-over.png) crops.

## GitHub Release draft

**Title** · BlockFall v0.1.0

The first BlockFall Web release includes seven tetrominoes in shuffled seven-piece bags, wall kicks, NEXT, a Ghost landing guide, row clearing, scoring, and level progression. Play, Pause, Resume, Restart, and Main Menu support a complete session. The board and HUD resize with the browser, and High Score persists on the current origin when browser storage is available.

The candidate passed 42 Unity checks and developer gameplay checks in desktop Safari and Chrome. Open the Web ZIP through an HTTP server after extracting it, or use the hosted page once published. Attach the Web ZIP and its checksum file listed above.

## Prepared commit sequence

| Order | Commit message | Included paths |
| --- | --- | --- |
| 1 | `feat: add session menus and responsive gameplay layout` | `SampleScene.unity`, `GameManager.cs`, `BoardFraming.cs`, and its `.meta`. Scene references and their code land together. |
| 2 | `build: configure the BlockFall v0.1.0 Web player` | `ProjectSettings/ProjectSettings.asset`, the Web template, and its three Unity metadata files. |
| 3 | `docs: finalize v0.1.0 release validation` | README, Architecture, Testing, Release, eight cropped PNGs, and the private QA ZIP ignore rule. |

Each of the three source snapshots compiled with Unity’s bundled Roslyn against both Editor and Web player references. The scene and template references were checked without creating commits. Build output, raw captures, and private logs stay local.
