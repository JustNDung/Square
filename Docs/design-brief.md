# Square design brief

## Reusable implementation prompt

Finish the existing Unity project as an original, offline, swipe-to-paint puzzle game for short sessions. Keep the project's tile vocabulary. Give the player a clear goal, immediate feedback on each move, and an easy recovery path. A first-time player should be able to start, understand the first board, make a mistake, undo it, finish, and continue without reading a manual.

Use an original island setting and a lively, expressive square cat. Give playable tiles, rocks, rails, arrows, portals and the cat distinct silhouettes or symbols. Keep the board still while the cat slides. Line up short sounds and squash with movement, and let players turn off sound and motion independently.

Build and verify in small, separately committed features.

1. Share a deterministic slide resolver between play, undo and shortest-route search. Reject blocked moves and cycles.
2. Introduce obstacles, direction changes, rails and portals progressively. Replay every shipped puzzle and test exact undo.
3. Keep the original art editable. Include the generator and font license.
4. Make home, level selection, play, pause, settings, and completion usable in a resizable window. Keep live controls clear of unsafe screen edges.
5. Keep custom boards separate from campaign scores. Validate drafts before test play.
6. Produce a Windows build, run the player flow, inspect landscape and portrait frames and document how to reproduce the result.

## Working references

- [Matt Pocock's engineering skills](https://github.com/mattpocock/skills) informed the separation of puzzle logic from rendering and the tests of observable behavior.
- [Superpowers](https://github.com/obra/superpowers) informed the small feature plan and regression checks.
- [ECC verification loop](https://github.com/affaan-m/ECC/tree/main/skills/verification-loop) informed the build, test, review and player checks.
- [Game Loop](https://github.com/gamedev-skills/awesome-gamedev-agent-skills) informed puzzle validation, UI scaling, visual hierarchy and movement feedback.
