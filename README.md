#  Fruit Merge — Unity Casual Game

A physics-based fruit merging game built in Unity, inspired by the *Suika Game* genre. Drop fruits into a container, merge matching ones to evolve them into larger fruits, and survive as long as possible before the pile reaches the deadline line.

---

## 📋 Table of Contents

- [Gameplay Overview](#gameplay-overview)
- [Project Structure](#project-structure)
- [Architecture & System Design](#architecture--system-design)
- [Script Reference](#script-reference)
- [Data Layer — Scriptable Objects](#data-layer--scriptable-objects)
- [Event-Driven Communication](#event-driven-communication)
- [Persistence Strategy](#persistence-strategy)
- [Design Patterns Used](#design-patterns-used)
- [Known Considerations & Technical Notes](#known-considerations--technical-notes)
- [Getting Started](#getting-started)

---

## Gameplay Overview

- The player clicks or drags to aim and drop a fruit from the top of the screen.
- When two identical fruits collide, they **merge** into the next fruit in the hierarchy.
- The fruit hierarchy (by `FruitType` enum) is: `Blueberry → Cherry → Plum → Kiwi → Peach → Orange → Melon → Coconut → Watermelon`.
- Each merge awards **score** and **coins**, where the reward scales with the fruit tier.
- If fruits stack above the **deadline line** for too long, the game ends.
- Players can spend coins on a **Blast powerup** (destroys all small fruits) or unlock **cosmetic skins** via the in-game shop.

---

## Project Structure

```
Assets/
└── Scripts/
    ├── Core Gameplay
    │   ├── Fruit.cs                  # Individual fruit entity
    │   ├── FruitManager.cs           # Spawning, input, merged fruit creation
    │   ├── MergeManager.cs           # Merge arbitration logic
    │   └── MergePushEffect.cs        # Physics push-force on merge
    │
    ├── Game State
    │   ├── GameManager.cs            # Central game state machine
    │   ├── GameoverManager.cs        # Deadline violation detection
    │   └── DeadlineDisplay.cs        # Deadline warning visual
    │
    ├── Economy & Progression
    │   ├── CoinManager.cs            # Coin balance, persistence
    │   ├── ScoreManager.cs           # Score tracking, best score
    │   └── PowerupManager.cs         # Blast powerup purchase & use
    │
    ├── Shop & Customization
    │   ├── ShopManager.cs            # Skin browsing, unlock, selection
    │   ├── SkinButton.cs             # Individual shop button widget
    │   └── SkinDataSO.cs             # Scriptable Object: skin data
    │
    ├── UI & Audio
    │   ├── UIManager.cs              # Panel switching (Menu/Game/Gameover)
    │   ├── FruitManagerUI.cs         # "Next fruit" preview HUD
    │   ├── CoinText.cs               # Reusable coin display component
    │   └── AudioManager.cs           # SFX & BGM management
    │
    ├── Settings
    │   └── SettingsManager.cs        # Push magnitude slider, SFX toggle
    │
    ├── Utilities
    │   ├── WallFixer.cs              # Responsive wall placement
    │   └── Enums.cs                  # FruitType, GameState definitions
```

---

## Architecture & System Design

### Core Philosophy: Event-Driven Decoupled Architecture

The codebase deliberately avoids tight coupling between systems. Rather than managers calling each other directly, the game communicates almost entirely through **static C# `Action` events**. This means systems like `AudioManager`, `ScoreManager`, and `CoinManager` all react to a merge happening without `MergeManager` ever knowing they exist.

```
[ Fruit ] ──collision──▶ [ MergeManager ] ──onMergeProcessed──▶ ┌─ AudioManager
                                                                  ├─ ScoreManager
                                                                  ├─ CoinManager
                                                                  ├─ FruitManager (spawn merged fruit)
                                                                  └─ MergePushEffect
```

This pattern keeps responsibilities cleanly separated, makes it trivial to add new systems that react to merges, and eliminates the need for `FindObjectOfType<>` chains at runtime.

### Game State Machine

`GameManager` owns a simple three-state machine (`Menu → Game → Gameover`) and broadcasts every transition via `onGameStateChanged`. All systems that care about state — UI panels, input gating, deadline monitoring, score finalization — subscribe to this single event rather than polling `GameManager.GetGameState()` in their `Update()` loops.

```
GameState.Menu
    │  PlayButtonCallback()
    ▼
GameState.Game
    │  IsFruitAboveLine() sustained for durationThreshold
    ▼
GameState.Gameover
    │  NextButtonCallback() → SceneManager.LoadScene(0)
    ▼
GameState.Menu  (scene reload)
```

### Merge Pipeline

The merge pipeline is split across three components with clearly bounded responsibilities:

1. **`Fruit`** — Owns collision detection. When two fruits of the same type touch and both satisfy the merge-readiness check, it fires `Fruit.onCollisionWithFruit`. Critically, a 0.25s delay (`Invoke("AllowMerge", .25f)`) prevents freshly spawned merged fruits from immediately re-merging, avoiding an infinite merge chain.

2. **`MergeManager`** — Arbitrates the event. The `lastSender` guard ensures that when both fruits in a collision pair fire the event on the same frame, only the first one is processed. It calculates the spawn midpoint, destroys both fruits, increments the `FruitType` by one tier, and broadcasts `onMergeProcessed`.

3. **`MergePushEffect`** — Purely a feel system. On every `onMergeProcessed`, it uses `Physics2D.OverlapCircleAll` to find nearby fruits and applies an outward force. Magnitude is configured via `SettingsManager` in real-time, with `Mathf.Lerp` mapping the normalized slider value to a min/max force range.

### Skin System

The skin system uses a **Scriptable Object (`SkinDataSO`)** as the data contract between the shop and the gameplay. Each `SkinDataSO` holds two prefab arrays:

- `spawnablePrefabs` — The subset of fruits that can randomly appear for the player to drop (typically smaller fruit tiers).
- `objectPrefabs` — The full set of all fruit tiers for a skin, used to look up which merged-result prefab to spawn.

`ShopManager` fires `onSkinSelected` with the chosen `SkinDataSO`, and `FruitManager` updates its `skinData` reference. Swapping a skin at runtime requires no scene reload; the next dropped fruit will use the new skin's prefabs automatically.

### Responsive Layout

`WallFixer` calculates the playfield's horizontal boundaries at runtime using the camera's orthographic size and the device's aspect ratio. This ensures the side walls are always flush with the screen edges regardless of resolution, making the game resolution-agnostic out of the box without needing multiple scene setups.

---

## Script Reference

### `Fruit.cs`
The atomic unit of gameplay. Each fruit prefab carries this component.

| Member | Purpose |
|---|---|
| `fruitType` | Identifies the fruit tier; drives merge matching and scoring |
| `hasCollided` | Set true on first physics contact; guards against the deadline timer counting a fruit still in free-fall |
| `canBeMerged` | Delayed flag (0.25s) that prevents a freshly spawned merged fruit from immediately re-merging |
| `onCollisionWithFruit` (static Action) | Fires when two merge-eligible fruits of the same type collide |
| `EnablePhysics()` | Switches the Rigidbody2D from Kinematic to Dynamic; called when the player releases the fruit |
| `MoveTo(Vector2)` | Repositions the fruit while held (Kinematic phase during aiming) |
| `Merge()` | Detaches particle effect, then destroys self |

---

### `FruitManager.cs`
Handles all player input and fruit lifecycle.

| Member | Purpose |
|---|---|
| `ManagePlayerInput()` | Polls mouse/touch input; only active during `GameState.Game` |
| `SpawnFruit()` | Instantiates the current fruit at the aim position using the active skin's `spawnablePrefabs` |
| `MergeProcessedCallback()` | Receives `onMergeProcessed`, finds the matching prefab in `skinData.objectPrefabs`, and spawns the result with physics enabled |
| `SetnextFruitIndex()` | Randomly selects the upcoming fruit and fires `onNextFruitIndexSet` so the HUD preview updates |
| `GetSmallFruits()` | Returns all fruits with a `FruitType` int value below 3; used by the Blast powerup |
| `fruitFallDelay` | Cooldown between drops, preventing the player from spamming fruits before the previous one settles |

**Input Guard:** `IsClickDetected()` blocks input when the mouse/touch is in the bottom quarter of the screen, preventing the player from accidentally dropping fruits into the UI area.

---

### `MergeManager.cs`
Merge arbitration — ensures each collision pair produces exactly one merge.

| Member | Purpose |
|---|---|
| `lastSender` | Set on the first fruit that reports a collision; cleared at end-of-frame via coroutine. Acts as a per-frame mutex |
| `ProcessMerge()` | Calculates midpoint, increments type, destroys both fruits, fires `onMergeProcessed` |
| `ResetLastSenderCoroutine()` | `WaitForEndOfFrame` ensures the guard persists through the entire frame where the collision was reported, then clears for the next frame |

---

### `GameManager.cs`
Singleton state machine. The single source of truth for game flow.

| Member | Purpose |
|---|---|
| `gameState` | Current state (`Menu`, `Game`, `Gameover`) |
| `onGameStateChanged` (static Action\<GameState\>) | Broadcast on every state transition |
| `SetGameState()` | Public entry point called by `UIManager.PlayButtonCallback()` to start the game |
| `SetGameoverState()` | Public entry point called by `GameoverManager.Gameover()` |
| `IsGameState()` | Boolean shorthand used by `FruitManager.Update()` to gate input |

---

### `GameoverManager.cs`
Monitors the deadline violation using a sustained-timer pattern, not an instant trigger.

| Member | Purpose |
|---|---|
| `IsFruitAboveLine()` | Iterates the fruits container, skipping fruits still in free-fall (`HasCollided() == false`), and checks vertical position against the deadline transform |
| `durationThreshold` | How many continuous seconds fruits must remain above the line before game over is triggered. Provides natural grace for cascading merges to resolve |
| `timer` | Resets to zero if fruits drop below the line before the threshold is reached |

---

### `DeadlineDisplay.cs`
Provides visual feedback that the deadline is in danger, polling every 1 second via coroutine rather than every frame to save CPU.

| Member | Purpose |
|---|---|
| `CheckForTheNearbyFruitsCoroutine()` | Checks if any settled fruit is within 1 unit of the deadline Y position. Shows/hides a warning GameObject accordingly |
| `distance <= 1` threshold | Slightly more lenient than the actual gameover check, giving the player early warning |

---

### `MergePushEffect.cs`
Adds game-feel by pushing nearby fruits outward on each merge.

| Member | Purpose |
|---|---|
| `pushRadius` | `OverlapCircleAll` radius around the merge midpoint |
| `PushMagnitudeChangedCallBack()` | Responds to the settings slider; remaps 0–1 slider range to `minMaxPushMagnitude` via `Mathf.Lerp` |
| `OnDrawGizmos()` | Editor-only; draws the push radius as a wire sphere for designer tuning. Wrapped in `#if UNITY_EDITOR` |

---

### `CoinManager.cs`
Persistent economy singleton.

| Member | Purpose |
|---|---|
| `MergeProcessedCallBack()` | Coins earned = `(int)FruitType`; higher tier merges award more coins |
| `CanPurchase(int price)` | Returns boolean; used by `ShopManager` and `PowerupManager` to gate UI interactability |
| `AddCoins(int amount)` | Accepts negative values for spending; balance is clamped to zero minimum |
| `onCoinsUpdated` (static Action) | Fired after every balance change; `PowerupManager` listens to keep the blast button's interactable state current |
| Persistence | `PlayerPrefs.GetInt/SetInt` with key `"coins"` |

---

### `ScoreManager.cs`
Tracks current session score and all-time best score.

| Member | Purpose |
|---|---|
| `MergeProcessedCallBack()` | Score added = `(int)FruitType * ScoreMultiplier`; designer-tunable multiplier in Inspector |
| `GameStateChangedCallBack()` | On `Gameover`, calls `CalculateBestScore()` to compare and save |
| Persistence | `PlayerPrefs.GetInt/SetInt` with key `"bestScoreKey"` |

---

### `PowerupManager.cs`
Implements the Blast powerup — an economic sink that clears board pressure.

| Member | Purpose |
|---|---|
| `BlastButtonCallBack()` | Gets all small fruits from `FruitManager`, calls `Merge()` on each (triggering their particle effects), then deducts `blastPrice` from `CoinManager` |
| `CoinsUpdatedCallBack()` | Re-evaluates button interactability every time the coin balance changes |

**Note:** Calling `fruit.Merge()` directly — rather than routing through `MergeManager` — intentionally bypasses the merge event pipeline. The blast clears fruits silently without awarding score or coins, which keeps it as a pure utility tool rather than an exploit.

---

### `ShopManager.cs`
Manages skin browsing, purchasing, and selection persistence.

| Member | Purpose |
|---|---|
| `Initialize()` | Instantiates one `SkinButton` per `SkinDataSO` at runtime; uses a closure capture (`int j = i`) to correctly bind each button's index |
| `SkinButtonClickedCallBack()` | Updates selection visuals, shows/hides the purchase button based on unlock state, fires `onSkinSelected` if the skin is already owned |
| `PurchaseButtonCallBack()` | Deducts coins, sets `unlockedStates[lastSelectedSkin] = true`, saves, then calls `SkinButtonClickedCallBack` again to fire `onSkinSelected` |
| `LoadLastSelectedSkin()` | Restores the previously active skin on boot with `shouldSaveLastSkin = false` to avoid re-triggering a write on load |
| Persistence | `PlayerPrefs` keyed per-skin index for unlock states; separate key for last selected skin |

---

### `SkinDataSO.cs`
ScriptableObject data container — the contract between the shop and the gameplay systems.

| Field | Purpose |
|---|---|
| `name` | Display name shown in the shop label |
| `price` | Coin cost to unlock |
| `spawnablePrefabs` | Fruits eligible for the player to drop (random pool) |
| `objectPrefabs` | Full fruit tier list used by `FruitManager` to look up the merged-result prefab |

To add a new skin, create a new `SkinDataSO` asset via `Assets → Create → Scriptable Objects → Skin Data`, populate the prefab arrays, and add it to `ShopManager`'s inspector array. No code changes required.

---

### `SettingsManager.cs`
Persists and broadcasts user preferences.

| Member | Purpose |
|---|---|
| `Initialize()` | Sets slider/toggle defaults if no saved value exists, then fires both events. A `canSave` flag (enabled after 0.5s coroutine delay) prevents the initialization `Invoke` from immediately overwriting saved data on boot |
| `SliderValueChangedCallback()` | Called by Unity's UI Slider `OnValueChanged`; broadcasts `onPushMagnitudChanged` |
| `ToggleCallBack()` | Called by Unity's UI Toggle `OnValueChanged`; broadcasts `onSFXValueChanged` |
| `ResetProgressYes()` | `PlayerPrefs.DeleteAll()` + scene reload — full state wipe |

---

### `AudioManager.cs`

| Member | Purpose |
|---|---|
| `MergeProcessedCallBack()` | Plays the merge sound with a random pitch (`0.9–1.1`) for natural variation |
| `SFXValueChangedCallBack()` | Mutes/unmutes both `mergeSource` and `BGSource` via the `mute` property |

---

### `UIManager.cs`
Thin panel router — no game logic, purely view management.

| Member | Purpose |
|---|---|
| `GameStateChangedCallBack()` | Switch statement on `GameState`; activates the correct panel and deactivates others |
| `PlayButtonCallback()` | Calls `GameManager.instance.SetGameState()` then calls `SetGame()` locally. Note: the local call is slightly redundant since `GameManager` fires `onGameStateChanged` which routes back here, but it ensures immediate visual response |
| `ShopButtonCallBack()` / `CloseShopPanel()` | The shop panel is orthogonal to game state — it overlays on top of whatever the current state panel is |

---

### `WallFixer.cs`

```csharp
float halfHorizontalFov = mainCamera.orthographicSize / aspectRatio;
rightWall.position = new Vector3(halfHorizontalFov + 0.5f, 0, 0);
leftWall.position  = -rightWall.position;
```

Derives the world-space half-width from the orthographic camera and positions walls at the screen edges with a 0.5-unit buffer so wall colliders sit just off-screen.

---

### `CoinText.cs` & `FruitManagerUI.cs`
Small, single-responsibility UI helpers.

- **`CoinText`** — A tag component. `CoinManager` uses `Resources.FindObjectsOfTypeAll<CoinText>()` to update every coin text in the scene simultaneously, including those on inactive GameObjects (e.g., panels that are currently hidden).
- **`FruitManagerUI`** — Displays the next-fruit preview sprite. Updates reactively via `FruitManager.onNextFruitIndexSet` rather than polling in `Update()`.

---

## Data Layer — Scriptable Objects

`SkinDataSO` is the only ScriptableObject in the project. It cleanly separates content data from code and makes the skin system fully data-driven.

| Aspect | Decision |
|---|---|
| Two prefab arrays | `spawnablePrefabs` is a designer-controlled subset; not all fruit tiers need to be droppable |
| First-skin always free | `ShopManager.LoadData()` force-sets index 0 to unlocked, no matter what is saved |
| Runtime skin swap | `FruitManager` holds a direct reference to the active `SkinDataSO`; swapping requires only updating that reference |

---

## Event-Driven Communication

All inter-system communication flows through static `Action` events. The table below documents every event in the project.

| Event | Declared In | Listeners |
|---|---|---|
| `Fruit.onCollisionWithFruit` | `Fruit` | `MergeManager` |
| `MergeManager.onMergeProcessed` | `MergeManager` | `FruitManager`, `AudioManager`, `CoinManager`, `ScoreManager`, `MergePushEffect` |
| `GameManager.onGameStateChanged` | `GameManager` | `UIManager`, `DeadlineDisplay`, `ScoreManager` |
| `FruitManager.onNextFruitIndexSet` | `FruitManager` | `FruitManagerUI` |
| `CoinManager.onCoinsUpdated` | `CoinManager` | `PowerupManager` |
| `SettingsManager.onPushMagnitudChanged` | `SettingsManager` | `MergePushEffect` |
| `SettingsManager.onSFXValueChanged` | `SettingsManager` | `AudioManager` |
| `ShopManager.onSkinSelected` | `ShopManager` | `FruitManager` |

> **Important:** Every subscriber that registers in `Awake()` must also unregister in `OnDestroy()`. All scripts in this project follow this pattern to prevent stale delegate references across scene reloads.

---

## Persistence Strategy

The game uses `PlayerPrefs` for all persistence — appropriate for a mobile casual title with no server requirement.

| Key | Type | Owner | Notes |
|---|---|---|---|
| `"coins"` | int | `CoinManager` | Current coin balance |
| `"bestScoreKey"` | int | `ScoreManager` | All-time high score |
| `"lastPushMagnitude"` | float | `SettingsManager` | Push force slider value |
| `"sfxActiveKey"` | int | `SettingsManager` | 1 = on, 0 = off |
| `" SkinButton" + i` | int | `ShopManager` | Per-skin unlock state (1 = unlocked) |
| `" LastSelecteSkin "` | int | `ShopManager` | Last active skin index |

`PlayerPrefs.DeleteAll()` + scene reload in `SettingsManager.ResetProgressYes()` cleanly wipes all data.

---

## Design Patterns Used

| Pattern | Where | Rationale |
|---|---|---|
| **Singleton** | `GameManager`, `FruitManager`, `CoinManager` | Single point of access for systems that have exactly one instance |
| **Observer / Event Bus** | Throughout (static `Action` events) | Decouples producers from consumers; adding a new reactive system requires no changes to existing code |
| **State Machine** | `GameManager` | Explicit states prevent ambiguous "are we playing?" checks scattered across the codebase |
| **Data-Driven Design** | `SkinDataSO` (ScriptableObject) | Content can be created and modified without touching code |
| **Component Composition** | `FruitManager` + `FruitManagerUI` | Separates rendering concerns from gameplay logic on the same GameObject |
| **Command (partial)** | `PowerupManager.BlastButtonCallBack()` | UI callback is the entry point; decoupled from the actual fruit removal logic |

---

## Known Considerations & Technical Notes

- **`Resources.FindObjectsOfTypeAll<CoinText>()`** — This call searches all loaded objects including inactive ones, which is intentional (coin text exists on hidden panels). For larger projects, a dedicated registry pattern would be more performant.
- **`FruitType` enum as integer** — Using `(int)fruitType` directly for coin rewards and score is elegant but means adding a new fruit tier between existing ones would require adjusting all reward values. A lookup table in a ScriptableObject would be more maintainable at scale.
- **`Invoke("StopControlTimer", fruitFallDelay)`** — String-based `Invoke` calls are not refactor-safe. A `Coroutine` or `async/await` pattern would be more robust.
- **`lastSender` merge guard** — The `WaitForEndOfFrame` reset assumes both collision callbacks arrive within the same frame, which is true under normal Unity physics but worth noting as an assumption.
- **`#if UNITY_EDITOR`** — Gizmo drawing in `FruitManager` and `MergePushEffect` is correctly stripped from builds.

---

## Getting Started

### Requirements
- Unity **2021.3 LTS** or newer (2D Physics, TextMeshPro)
- TextMeshPro package (install via Package Manager if not present)

### Setup
1. Clone the repository.
2. Open the project in Unity.
3. Open the main scene (`Assets/Scenes/`).
4. Assign the `SkinDataSO` assets to `ShopManager` and the default skin to `FruitManager` via the Inspector.
5. Press **Play**.

### Adding a New Skin
1. Right-click in the Project window → `Create → Scriptable Objects → Skin Data`.
2. Set a name, price, and populate `spawnablePrefabs` (fruits available to drop) and `objectPrefabs` (full tier list for this skin).
3. Add the new asset to `ShopManager`'s `skinDataSOs` array in the Inspector.
4. The shop UI will generate the button automatically at runtime.

### Adding a New Fruit Tier
1. Create a new `FruitType` enum entry in `Enums.cs` at the desired position in the hierarchy.
2. Create a prefab with a `Fruit` component, set `fruitType` to the new value, assign a `SpriteRenderer` and `Rigidbody2D`.
3. Add the prefab to the appropriate `SkinDataSO` assets in the `objectPrefabs` array.
4. If it should be droppable, also add it to `spawnablePrefabs`.

---

*Built with Unity · C# · 2D Rigidbody Physics · TextMeshPro · ScriptableObjects*
