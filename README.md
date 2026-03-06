# Unity Intern Test - Implementation Notes

This README outlines the specific parts of the project I have worked on, modified, and optimized during the test.

## Parts I Have Worked On

### 1. Tray UI & Core Interaction (`TrayController.cs`)
* Implemented the core mechanic: Moving items from the Board into the UI Tray when clicked.
* Fixed the UI positioning logic (converting World Space to UI Canvas Space) to ensure items align correctly inside the 5 Tray slots.

### 2. Match-3 & End Game Logic (`TrayController.cs` & `GameManager.cs`)
* **Match-3:** Added LINQ grouping to detect 3 identical items in the tray. Implemented destruction logic with `DOTween` scaling animations.
* **Game Over:** Handled the condition where the game ends immediately if the tray reaches its 5-slot limit without any matches.
* **Game Win:** Implemented logic to check if the board is completely empty, properly routing the state to `GameManager.GameWin()` and displaying the Win Panel.

### 3. Level Generation Algorithm (`Board.cs`)
* **Refactored `Fill()` method:** Replaced the legacy random generation with a **"Shuffle Deck" algorithm** (Fisher-Yates).
* **Winnable Design:** Ensured the board always generates matching items in multiples of 3.
* **Difficulty Mechanic:** Added logic to insert exactly 4 "blocker" items (leftovers) into the grid to challenge the player's 5-slot tray management.

### 4. Code Cleanup & Architecture Refactoring
* **`BoardController.cs`:** Removed obsolete legacy Match-3 mechanics (gravity, item swapping, shifting) to strictly fit the new Zen Match / 3-Tiles gameplay.
* **`GameManager.cs`:** Unified the `WaitBoardController` coroutine to dynamically handle both Win and Lose states cleanly.
* **`UIMainManager.cs`:** Fixed UI Panel overlapping bugs, ensuring mutually exclusive panel states (Win vs. Lose).

---
*Completed for the HMGames Unity Intern Test.*
