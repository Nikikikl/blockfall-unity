# BlockFall

BlockFall is a first learning project: an original 2D falling-block game built with Unity 6.6 (Universal 2D / URP), with a Web release planned for itch.io.

## Development principles

- Keep implementations simple, readable, and minimal. Apply the project's `$ponytail` principles when implementing and reviewing code.
- Prefer built-in Unity and C# features over third-party dependencies. Avoid premature abstractions, unnecessary frameworks, and speculative features.
- Maintain compatibility with Unity 6.6 and Web builds.

## Incremental workflow

- The developer implements gameplay in VS Code and Unity. Codex reviews the changes, runs available checks, and helps with Git.
- Work in small, numbered steps. A typical batch contains about five completed steps, each in its own sequential commit and published together with one normal push when requested.
- Implement only the requested task in small, independently testable changes. Start the next development stage only when asked.
- Explain what changed and why in plain language. Help the developer understand the C# and Unity concepts involved.
- Update the README and relevant notes in `docs/` after major milestones. Keep documentation commits separate from gameplay commits.

## Small atomic commits

- Each commit must contain one small, independent logical change, compile on its own, and pass the relevant checks.
- Separate features, bug fixes, build configuration, security changes, tests, and documentation when each change can stand on its own.
- Apply these rules even when one task covers several development steps. Break large requests into small commits and review their scope before publication.
- Get explicit developer approval before combining independent changes or rewriting published history.
- Keep tightly coupled edits together when splitting them would leave a broken or non-compilable snapshot.

## Testing and verification

- Check the modified code and relevant project files. Give exact steps and expected results for testing each change in the Unity Editor.
- Claim that Unity compilation, Play Mode, or a Web build succeeded only after verifying it. Report what was not verified and any unresolved issues.
- Attribute manual Play Mode results to the developer when Codex has only reviewed the source or run standalone checks.

## Git safety

- Preserve Unity `.meta` files and their GUID references. Do not modify or commit generated directories such as `Library/`, `Temp/`, `Logs/`, or `Obj/`.
- Never run destructive Git commands. Commit, push, create branches, or rewrite history only with explicit permission.
- When asked to commit, give each completed and verified milestone its own commit. Push only when requested.

## Project boundaries

- Work only inside the BlockFall repository unless explicitly authorized to work elsewhere. Do not modify university projects or other repositories.
- Do not change global Codex settings or skills. Do not install executable hooks or additional tools without permission.
