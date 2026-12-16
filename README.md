# Square

Slide across each island and paint every open tile without crossing your trail. Square has **240 offline levels on 40 islands**, **54 character skins** and a [Workshop](#workshop) for building and sharing puzzles. The original 24 levels keep their numbers and your saved scores.

![Square home screen](Docs/home.png)

## Play

**Browser** — Click inside the game to give it keyboard focus. Progress stays in this browser and can be lost if you clear site data. The Windows version has its own save. In the browser Workshop, select **Copy code** and copy the highlighted text. To import a puzzle, choose **Paste code**, paste into the text box and press **Import**.

**Windows x64** — Extract `Square-Workshop-Windows-x64.zip` and open **Square.exe**. Keep the executable, DLLs and data folders together. If you already have the unpacked Workshop build in your project, run `Builds/Windows-Workshop/Square.exe`.

**From a fresh clone** — The repository includes the Unity project. Follow [Build from source](#build-from-source) to play in the editor or create a Windows build. No game server or account is required.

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

Open **Workshop → Boards** to choose one of six autosaved drafts. An existing 5×5 draft from the previous version appears in Board 1. Your selected skin appears on the leader and its starred twin.

![Workshop with two characters, an anchor and directional tiles](Docs/workshop.png)

- **Size** lets you set width and height independently from 3 to 8 tiles. Shrinking trims the right and bottom edges. Use **Clear board** in this panel to start over at the current size.
- **Start** moves the leader. **Twin** adds or moves the second character. Use **Erase** to remove the twin. Place portals in a pair and tap arrows or rails again to rotate them.
- Drag to paint rocks, anchors, arrows and rails or to erase tiles. Each stroke counts as one edit. Use the curved arrows or **Z** and **Y** to undo and redo. Each slot keeps up to 100 edits during this session, including resizes, imports and clears.
- **Test board** checks for a solution before play. The pencil returns to your draft with its edit history intact. Test runs leave campaign scores unchanged.
- **Share → Copy code** copies a solvable puzzle to the clipboard. Send the code to another player. **Share → Paste code** checks the clipboard and replaces the current board only if the puzzle passes validation. Undo restores the previous draft. Sharing works offline.

#### Try an eight-move puzzle

1. Choose a spare slot in **Workshop → Boards**. Pasting replaces the selected draft.
2. Copy the entire line below, including the `SQ1:` prefix.

   ```text
   SQ1:S..o./..#../-.!.v/..#../.o..T
   ```

3. Choose **Share → Paste code**, then **Test board**. Can you paint every tile in eight moves?
4. Use the pencil to return to the editor. Choose **Undo** to restore the previous draft during the same session.

## Build from source

1. Open the project in Unity **6000.3.10f1** with Windows Build Support.
2. Open `Assets/Scenes/InitScene.unity` and press Play. The interface is created at runtime.
3. Choose **Square → Build Windows**. The command verifies the campaign and writes `Builds/Windows/Square.exe` and its dependencies. Exclude debug folders ending in `DoNotShip` and any test screenshots from redistribution.

For a batch build with the Unity project closed, run this PowerShell command from the project root.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.10f1\Editor\Unity.exe'
& $unity -batchmode -nographics -quit -projectPath "$PWD" -buildTarget Win64 -executeMethod BuildSquare.Windows -logFile "$PWD\build.log"
```

### Build for itch.io

1. Install Web Build Support for Unity **6000.3.10f1**, switch the active build profile to Web, then choose **Square → Build itch.io Web**. This builds the same 240-level campaign and Workshop into `Builds/SquareWeb`.
2. The build command packages the page, compressed files and font license in `Builds/Itch/Square-Web.zip` and verifies the archived files against the build. To generate the cover from the game art, use the dependencies under [Art and design](#art-and-design) and run `node Tools/coast.cjs --itch`.
3. Use [itch.io's HTML game settings](https://itch.io/docs/creators/html5). Mark `Builds/Itch/Square-Web.zip` as playable in the browser, enable fullscreen and use a 960×600 embed. Upload the Windows ZIP separately as a Windows download.
4. Preview the embedded player, finish a level, reload and try the [Workshop puzzle](#try-an-eight-move-puzzle). Browser storage permissions can differ from a local test.

### Verification

- Run `dotnet run --project Tests/Rules.csproj` with the .NET 10 SDK. It checks board codes, legacy draft loading, resizing, edit history, tile rules, exact undo and shortest solutions for every campaign board.
- Run `.\Builds\Windows\Square.exe -square-smoke -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$PWD\smoke.log"` in a writable location. This checks UI hit targets, swipe, undo, hint, pause, completion, scoring, navigation, and the workshop. It uses temporary scores, drafts and an in-memory clipboard. Look for `SQUARE SMOKE PASSED` and inspect the offscreen PNG captures beside the executable.

## Extend the game

| Location | Responsibility |
| --- | --- |
| `Assets/Scripts/Puzzle` | Pure C# board rules, immutable positions, run history, solver and campaign layouts |
| [WorkshopDraft.cs](Assets/Scripts/Puzzle/WorkshopDraft.cs) | Tile placement, resizing, edit history, board codes and validation |
| [WorkshopBook.cs](Assets/Scripts/Coast/WorkshopBook.cs) | Draft slots, current selection and autosave through local preferences |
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

The previous `GamePlay`, `LevelList` and `LevelEditor` scenes remain in the repository for the prototype and backend tools. The offline player uses only `InitScene`. The workshop uses the same movement rules and solver as the campaign. It supports one leader, an optional twin and at most one portal pair. If a search reaches the 50,000-state limit, simplify the layout before testing or sharing it.

### Art and design

The [design brief](Docs/design-brief.md) records the gameplay and verification goals. To regenerate the illustrations, install `@resvg/resvg-js@2.6.2` in `Tools` with Node.js and run `node Tools/coast.cjs` and `node Tools/wardrobe.cjs` from the project root. Each new skin uses a three-frame strip for its idle, blink and happy expressions. Keep the names in `Wardrobe.cs` stable across updates. The generated PNGs are checked in. [Lilita One](https://github.com/google/fonts/tree/main/ofl/lilitaone) by Juan Montoreano is included under the [SIL Open Font License](Assets/Resources/Coast/OFL.txt).
