# Square

Paint a path across **240 offline levels on 40 islands**. Choose from 54 characters, chase the shortest routes, or build a puzzle in the workshop. The original 24 levels keep their numbers and your saved scores.

![Square home screen](Docs/home.png)

## Play

Extract the whole Windows ZIP and open **Square.exe**. Keep the executable, DLLs, and data folders together. No server or account is required.

| Action | Controls |
| --- | --- |
| Slide | Drag or swipe, arrow keys, WASD, or controller D-pad |
| Undo | Undo button, Z, or Backspace |
| Restart | Reset button or R |
| Get a hint | Hint button or H |
| Pause or go back | Pause button or Escape |

A slide continues until the edge, a rock, an anchor or your existing trail stops it. Paint every cream tile and anchor. Arrows redirect you, rails restrict the axis, and matching portals preserve your direction. Match **Par**, the shortest solution, to earn a star. Best scores unlock later levels and persist locally. The speaker button on the home screen opens sound and motion settings.

### Skins

Tap **Skins** or the mascot on the home screen. Use the arrows to browse the six collections. Tap a character to equip it immediately, then press Home or the gold button to return. All skins are available from the start. The choice is saved locally and also appears in the workshop and on the second character.

![Beach buddies skin collection](Docs/skins.png)

### Island guide

Choose **Levels → Islands** to jump directly to any island's level list. Clear boards in order to unlock the next one.

- Level 25 introduces anchors. Landing on one paints the cell and stops that slide.
- Level 61 introduces twins. One swipe moves both characters. The leader reserves its path first, then the starred twin follows the same direction. If one character is blocked, the other can still move. Undo rewinds both together.
- Later islands combine these rules with portals, arrows, rails and larger boards up to 7×7.

![Final board with twin characters, anchor and portals](Docs/board.png)

### Workshop

Choose a brush, then click a cell on the 5×5 board. Tap an arrow or rail again to rotate it. Use Start to move the cat. Place portals in a pair. **Test board** checks for a solution before play. The pencil returns to editing. The workshop keeps one local draft, independent of campaign scores.

## Build from source

1. Open the project in Unity **6000.3.10f1** with Windows Build Support.
2. Open `Assets/Scenes/InitScene.unity` and press Play. The interface is created at runtime.
3. Choose **Square → Build Windows**. The command verifies the campaign and writes `Builds/Windows/Square.exe` and its dependencies. Exclude debug folders ending in `DoNotShip` and any test screenshots from redistribution.

For a batch build with the Unity project closed, run this PowerShell command from the project root.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.10f1\Editor\Unity.exe'
& $unity -batchmode -nographics -quit -projectPath "$PWD" -buildTarget Win64 -executeMethod BuildSquare.Windows -logFile "$PWD\build.log"
```

### Verification

- Run `dotnet run --project Tests/Rules.csproj` with the .NET 10 SDK. It compiles the same rules used in Unity and checks blocked moves, special tiles, cycle rejection, exact undo, and shortest solutions for every board.
- Run `.\Builds\Windows\Square.exe -square-smoke -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$PWD\smoke.log"` in a writable location. This checks UI hit targets, swipe, undo, hint, pause, completion, scoring, navigation, and the workshop. It uses temporary scores and a temporary draft. Look for `SQUARE SMOKE PASSED` and inspect the offscreen PNG captures beside the executable.

## Extend the game

| Location | Responsibility |
| --- | --- |
| `Assets/Scripts/Puzzle` | Pure C# board rules, immutable positions, run history, solver and campaign layouts |
| `Assets/Scripts/InitScene` | Safe-area sizing, menus, level selection and screen transitions |
| `Assets/Scripts/Coast` | Board rendering, input, animation, audio, progress and workshop |
| `Assets/Resources/Coast` | Original illustrations, control sprites and licensed typeface |
| `Assets/Editor/BuildSquare.cs` | Reproducible Windows build entry point |

Add layouts to `Campaign.cs` in groups of six and give each island a name. Rows run from top to bottom, separated by `/`. A board supports up to 64 cells. Keep existing level indices stable because best scores are keyed by index.

| Symbol | Meaning |
| --- | --- |
| `S` | Single starting position |
| `T` | Optional second character |
| `!` | Paintable anchor that stops the current slide |
| `.` | Paintable tile |
| `#` | Rock |
| `>` `<` `^` `v` | Arrow |
| `-` and vertical bar | Horizontal and vertical rail |
| `o` | Portal, paired in reading order |

The previous `GamePlay`, `LevelList` and `LevelEditor` scenes remain in the repository for the prototype and backend tools. The offline player uses only `InitScene`. Its local workshop supports a single start and the original tile palette. Twin and anchor boards are available in the campaign.

### Art and design

The [design brief](Docs/design-brief.md) records the gameplay and verification goals. To regenerate the illustrations, install `@resvg/resvg-js@2.6.2` in `Tools` with Node.js and run `node Tools/coast.cjs` and `node Tools/wardrobe.cjs` from the project root. Each new skin uses a three-frame strip for its idle, blink and happy expressions. Keep the names in `Wardrobe.cs` stable across updates. The generated PNGs are checked in. [Lilita One](https://github.com/google/fonts/tree/main/ofl/lilitaone) by Juan Montoreano is included under the [SIL Open Font License](Assets/Resources/Coast/OFL.txt).
