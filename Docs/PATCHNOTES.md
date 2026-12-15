# 2.1.9 - Wave Speed, Morning Wake-Up & Sleep HUD Fixes
* **Monotonic Real-Time Wave Clock (`WaterVolumePatches.cs`, Fixes [GitHub Issue #9](https://github.com/Vapok/BetterSleepBruh/issues/9))**:
  * Replaced `Time.deltaTime` inside `UpdateCalmAndGraceState` and `UpdateWaterTimePatch` (which was invoked from `MonoUpdaters.FixedUpdate` where `Time.deltaTime` returns `0.02f`, causing 1.6x-1.8x wave speed at >50 FPS) with monotonic `Time.timeAsDouble` deltas capped at `0.25s`.
  * Reduced post-sleep drift convergence from `0.5s/s` to an imperceptible `0.02s/s` for small drift (`<= 10s`), kept large-drift snapping disabled while `Ship.GetLocalShip() != null`, and synced `_decoupledWaterTime` cleanly during vanilla full-sleep `EnvMan.IsTimeSkipping()`.
* **Seasons-Safe Morning Cap & Unsmoothed Day Fraction (`EnvMan.cs`, `SleepTracker.cs`, `ZNet.cs`, Fixes [GitHub Issue #10](https://github.com/Vapok/BetterSleepBruh/issues/10))**:
  * Added `EnvManPatches.GetTrueDayFraction(EnvMan)` computed directly from `ZNet.instance.GetTimeSeconds()` passed through `envMan.RescaleDayFraction(...)`, eliminating `m_smoothDayFraction` exponential lerp lag while preserving `shudnal.Seasons` custom day/night lengths.
  * Replaced hardcoded `dayLen * 0.15` arithmetic in `SleepTracker.GetNextMorningCapSeconds()` with `env.GetDay(timeSeconds)` and `env.GetMorningStartSec(...)` directly, preventing summer sunrise offsets (`< 0.15`) from returning today's morning and deadlocking time at 6:00 AM.
  * Removed backward `__instance.SetNetTime(morningStartSec)` clamping in `ZNetPatches.UpdateNetTime.Postfix` and added `SleepTracker.HandleMorningReached()` so morning stops boost and dispatches `RPC_StopSleep` on the exact frame morning is reached.
* **Post-TimeSkip Sleep HUD Cleanup (`SleepTracker.cs`, `Game.cs`, `SleepHudView.cs`)**:
  * Added `_pendingStopSleepAfterSkip` in `SleepTracker` and invoked `HandleMorningReached()` when `GamePatches.UpdateSleepingPatch` finishes a full skip (`!EnvMan.instance.IsTimeSkipping()`), guaranteeing `RPC_StopSleep` hides the HUD after full night skips.
  * Gated `SleepHudView.Update()` and `OnSleepingPlayerInfo()` on `EnvManPatches.IsInSleepWindow` and gated `SleepHudView.Refresh()` boost arrows and bonus text on `SleepTracker.CurrentExtraRate > 0.0`.

# 2.1.8 - Ocean Calming, Boat Protection & Server Bot Fixes
* **Ocean Wave Calming (`WaterVolumePatches.cs`, Fixes [GitHub Issue #8](https://github.com/Vapok/BetterSleepBruh/issues/8))**:
  * Replaced the `WaterVolume.GetWaterSurface` prefix (which only scaled `waveFactor`, affecting 4 minor ripples / 6.4% of CPU wave height and 0% of GPU water rendering) with a frame-guarded `WaterVolume.StaticUpdate` postfix scaling `WaterVolume.s_globalWind1.w` and `WaterVolume.s_globalWind2.w` by `_currentCalmFactor`. This scales all 10 physical waves (`waveFactorBig` swells and `waveFactor` ripples) across `Ship`, `Floating`, and `Fish`.
  * Added an `EnvMan.UpdateWindTransition` postfix (guarded with `GUIManager.IsHeadless()`) to re-upload `_GlobalWind1` and `_GlobalWind2` shader uniforms with `.w * _currentCalmFactor`, keeping rendered ocean waves matched 1:1 with calmed physics while leaving `EnvMan.m_wind`, `m_clothWindZone`, and `_GlobalWindForce` untouched.
* **Continuous Decoupled Wave Clock & Boat Protection (`WaterVolumePatches.cs`, `ShipPatches.cs`, Fixes [GitHub Issue #8](https://github.com/Vapok/BetterSleepBruh/issues/8))**:
  * Fixed `WaterVolume.UpdateWaterTime` advancing wave time 3x per frame (called from `MonoUpdaters` in `FixedUpdate`, `Update`, and `LateUpdate`) and eliminated the instantaneous phase snap-back when `SleepTracker.CurrentExtraRate` returned to `0.0`.
  * Replaced wave time decoupling with a frame-guarded continuous clock (`_decoupledWaterTime`) anchored to `(ZNet.instance.GetTimeSeconds() - SleepTracker.TotalPartialSleepBoostSeconds) % 86400.0` with capped post-sleep convergence (`0.5s/s`) and session reset cleanup via `WaterVolumePatches.ResetState()`.
  * Extended `Ship.UpdateWaterForce` protection via `WaterVolumePatches.IsBoatProtectionActive` (covering active boost, calm ramp-back, a 2.0s post-sleep grace window, and a 1.0s initial boost sync grace window) and separated `PreventBoatSleepImpactDamage` from `SuppressBoatImpactScreenShake` so each toggle operates independently.
* **Decoupled Client Sleep RPC Sync (`SleepClientSync.cs`, `SleepHudView.cs`, `BetterSleepBruh.cs`)**:
  * Moved client `ZRoutedRpc` registrations (`RPC_SleepingPlayerInfo`, `RPC_StartSleep`, `RPC_StopSleep`, `BSB_SyncSleepBoostTotal`) and sync retry loop off `SleepHudView` onto a dedicated non-UI `SleepClientSync` MonoBehaviour attached to `Game.instance.gameObject` on non-headless/non-dedicated clients.
* **Server Fake Player Bot Fix (`SleepTracker.cs`, Fixes [GitHub Issue #6](https://github.com/Vapok/BetterSleepBruh/issues/6))**:
  * Removed `ZNet.GetNrOfPlayers()` / `Math.Max(zdosCount, sessionPlayers)` from `SleepTracker.GetSleepOccupancyCounts`, counting only real character ZDOs from `ZNet.GetAllCharacterZDOS()` (matching vanilla `Game.EverybodyIsTryingToSleep()`). Prevents synthetic `ZNet.m_players` entries injected by mods such as `Tristan/ServerRestart` from blocking full night skips.

# 2.1.7 - Store Packaging & Dependency Alignment
* **Dual-Flavor Store Build Pipeline**:
  * Updated internalized dependency `Vapok.Valheim.Common` to `3.1032.2`.
  * Added MSBuild `StoreTarget=Hexium` configuration so Thunderstore `Release` builds link the clean public NuGet package while Hexium, Nexus Mods, and GitHub Releases link the guarded `Hexium` build.
  * Added explicit `BepInEx` assembly reference in `BetterSleepBruh.csproj`.

# 2.1.6 - Valheim 1.0.32 Update & Dependency Alignment
* **Dependency & Engine Alignment**:
  * Updated internalized dependency `Vapok.Valheim.Common` to 3.1032.1.
  * Aligned game assembly references to Valheim 1.0.32 (Jotunn 2.30.3).

# 2.1.5 - Dedicated Server Crop, Mead & Pickable Timer Sync Fix
* **Client/Server Partial Sleep Boost Synchronization (`SleepTracker.cs`, `SleepHudView.cs`, `BetterSleepBruh.cs`, `ZNet.cs`)**:
  * Resolved [GitHub Issue #7](https://github.com/Vapok/BetterSleepBruh/issues/7) where `SleepTracker.TotalPartialSleepBoostSeconds` defaulted to `0.0` on client launch prior to receiving `BSB_SyncSleepBoostTotal` from the server, causing client-owned `Plant`, `Fermenter`, and `Pickable` instances to reset their stored ZDO checkpoint (`BSB_LastBoostChecked`, `BSB_FermenterBoostChecked`, `BSB_PickableBoostChecked`) to `0` and subsequently shift `s_plantTime`, `s_startTime`, and `s_pickedTime` forward by the server's entire historical boost total.
  * Added `SleepTracker.HasSyncedBoostTotal` and `SleepTracker.ResetSessionState()` to gate client timer protection patches until the authoritative server boost total has been received and to clear static state on session reset / `ZNet` disconnect.
  * Added `SleepHudView.EnsureBoostTotalSynced` driven from `BetterSleepBruh.Update()` so clients connecting during daytime (while `SleepHudView` is inactive) reliably retry initial sync requests if the server peer handshake is not yet complete.
  * Flushed trailing `< 0.25s` boost deltas to connected peers in `ZNetPatches.UpdateNetTime.Postfix` when partial sleep boost terminates or reaches `morningStartSec`.
* **Timer Protection Hardening & Self-Healing (`PlantPatches.cs`, `FermenterPatches.cs`, `PickablePatches.cs`)**:
  * Removed destructive `lastCheckedTicks > currentTotalTicks` ZDO checkpoint overwrites across `PlantPatches`, `FermenterPatches`, and `PickablePatches`.
  * Added `Plant.Awake` (`PlantAwakePatch`) and `Fermenter.RPC_AddItem` / `Fermenter.ResetFermentationTimer` postfixes to stamp current boost ticks immediately upon timer creation, and reset `BSB_FermenterBoostChecked` to `-1L` while a fermenter is empty (`s_startTime == 0L`) so partial sleep accumulated while empty does not shift the next batch.
  * Clamped `s_plantTime`, `s_startTime`, and `s_pickedTime` against `ZNet.instance.GetTime().Ticks` to automatically self-heal existing world entities whose start timestamps were previously pushed into the future.
* **Dependency & Engine Alignment**:
  * Updated `JotunnLib` dependency to 2.30.3.
  * Aligned game assembly references to Valheim 1.0.31.

# 2.1.4 - Valheim 1.0.30 Update & Dependency Alignment
* **Dependency & Engine Alignment**:
  * Updated internalized dependency `Vapok.Valheim.Common` to 3.1030.1.
  * Aligned game assembly references to Valheim 1.0.30.

# 2.1.3 - Valheim 1.0.21 Update & Stability Fixes
* **SleepTracker & Game Sleep RPC Hardening (`BETTERSLEEPBRUH-3` & `BETTERSLEEPBRUH-A`)**:
  * Added `ZDOMan.instance != null` and configuration entry guards in `SleepTracker.GetSleepOccupancyCounts` and `ComputeExtraRateForPartialBoost`.
  * Guarded `ZRoutedRpc.instance.InvokeRoutedRPC(0L, "SleepStop")` and `"SleepStart"` invocations inside `GamePatches.UpdateSleepingPatch.Prefix` so exceptions thrown by broken world piece `WearNTear.OnSleep()` handlers on dedicated servers do not abort the sleep update loop.
* **Dependency & Engine Alignment**:
  * Inherited `VapokModBase` to declare `[BepInIncompatibility("IAmOnTheInternetAndItIsScary.NoPopUpsInMyValheim")]`.
  * Updated internalized dependency `Vapok.Valheim.Common` to 3.1021.2.
  * Aligned game assembly references to Valheim 1.0.21 and BepInEx 5.4.2360.

# 2.1.2 - Dependency Updates & Valheim 1.0.20 Alignment
* **Dependency & Engine Alignment**:
  * Updated internalized dependency `Vapok.Valheim.Common` to 3.1020.1.
  * Aligned game assembly references to Valheim 1.0.20.

# 2.1.1 - Dependency Updates & Stability
* **Dependency & Engine Alignment**:
  * Updated internalized dependency `Vapok.Valheim.Common` to 3.1017.1.
  * Aligned game assembly references to Valheim 1.0.17.

# 2.1.0 - Station & Ocean Partial Sleep Safeguards
* **Delta-Based Station Timers (`CookingStationPatches.cs`, `SmelterPatches.cs`)**:
  * Decoupled `CookingStation.GetDeltaTime()` and `Smelter.GetDeltaTime()` from partial sleep acceleration via normalized delta division: `result /= (1.0 + SleepTracker.CurrentExtraRate)`.
  * Preserves standard real-time cooking and smelting duration when campmates sleep, preventing burnt food and sudden smelting completion.
* **Timestamp-Based World Timers (`PlantPatches.cs`, `FermenterPatches.cs`, `PickablePatches.cs`)**:
  * Tracked global partial sleep boost duration authoritatively on the server in `SleepTracker.TotalPartialSleepBoostSeconds` and persisted to `BetterSleepBruh_Data_<WorldName>.txt` on world saves.
  * Synchronized boost totals to all clients via `BSB_SyncSleepBoostTotal` routed RPC.
  * Shifted entity ZDO timestamps (`s_plantTime`, `s_startTime`, `s_pickedTime`) forward by accumulated partial sleep boost deltas using entity-local baseline keys (`BSB_LastBoostChecked`, `BSB_FermenterBoostChecked`, `BSB_PickableBoostChecked`).
  * Guarded mutations by `nview.IsOwner()` to ensure non-destructive peer-to-peer network state propagation.
* **Ocean Waves & Boat Physics Safeguards (`WaterVolumePatches.cs`, `ShipPatches.cs`)**:
  * Decoupled wave time progression in `WaterVolume.UpdateWaterTime` by advancing `s_waterTime` and `s_wrappedDayTimeSeconds` by un-boosted frame `dt` while partial sleep acceleration is active.
  * Added smooth wave height damping in `WaterVolume.GetWaterSurface` scaled by `OceanCalmMultiplier`, guarded by `Time.frameCount` to advance at most once per frame.
  * Suppressed spurious high-speed wake impact damage and camera screen shake in `Ship.UpdateWaterForce` during accelerated sleep.
* **Network & Sentry Fixes**:
  * Resolved Sentry issue [BETTERSLEEPBRUH-8](https://vapok-gaming.sentry.io/issues/BETTERSLEEPBRUH-8): Removed duplicate client RPC registration in `SleepHudView.RegisterRpcs` and uncoupled server/client registration paths.
  * Resolved Sentry issue [BETTERSLEEPBRUH-3](https://vapok-gaming.sentry.io/issues/BETTERSLEEPBRUH-3): Guarded `__instance` against null in `GamePatches.UpdateSleepingPatch.Prefix`.
* **Configuration Registry (`ConfigRegistry.cs`)**:
  * Added server-synced settings: `ProtectCookingTimers`, `ProtectSmelterTimers`, `ProtectCropTimers`, `ProtectMeadTimers`, `ProtectPickableTimers`, `DecoupleWaterWaveSpeed`, `CalmOceanDuringSleep`, `OceanCalmMultiplier`, `PreventBoatSleepImpactDamage`, and `SuppressBoatImpactScreenShake`.

# 2.0.12 - Compatibility Stability
* **Compatibility Stability**: Updated dependencies for third party mod compatibilities.

# 2.0.11 - Nighttime Skip & Networking Stability
* **EnvMan SkipToMorning Guarding (`Game.cs`)**:
  * Wrapped `EnvMan.instance.SkipToMorning(time)` invocation in `GameUpdatePatch.Prefix` in guarded try/catch with single-trigger error logging, preventing unhandled server exceptions when time transitions race with world save cycles (resolves Sentry issue [BETTERSLEEPBRUH-3](https://vapok-gaming.sentry.io/issues/BETTERSLEEPBRUH-3)).
  * In `SleepTracker.BroadcastSleepingInfoNow`, replaced `ZRoutedRpc.Everybody` reference with explicit `0L` literal to ensure resilience against 3rd-party patchers modifying `InvokeRoutedRPC`.

# 2.0.10 - Configuration Sync & Stability Updates
* **Multiplayer Sleep HUD Visibility & Synchronization**:
  * Moved `SleepHudView` routed RPC registrations (`RPC_SleepingPlayerInfo`, `RPC_StartSleep`, `RPC_StopSleep`) from `Start()` to `Awake()`, ensuring clients that connect during daytime register network handlers even while the HUD GameObject starts inactive.
  * Replaced client-side per-frame HUD active overrides in `BetterSleepBruh.Update()` with server-driven sleep state synchronization, eliminating client HUD hiding caused by local wakeup cooldown checks (`localPlayer.m_wakeupTime + m_sleepCooldownSeconds`).
  * Added `EnvManPatches.IsInSleepWindow` helper for global sleep window checks decoupled from player bed interaction cooldowns, ensuring dedicated and player-hosted listen servers maintain active sleep tracking throughout nighttime.
  * Server responds to client `RPC_RequestSleepingPlayerInfo` queries with immediate `RPC_StartSleep` or `RPC_StopSleep` dispatch to synchronize clients connecting mid-night.
  * Hardened session lifecycle reset on disconnect/reconnect in `BetterSleepBruh.cs` and `FejdStartupAwakePatch` to prevent UI build lockout.
* **Library Configuration Synchronization (`Vapok.Valheim.Common`)**:
  * Updated internalized `Vapok.Valheim.Common` to 3.21.1015.
  * Resolves dedicated server issue where admin-only synchronized configurations were stuck in `ReadOnly = true` mode, preventing authorized server admins from editing mod settings in `ConfigDrawers`.
  * Synchronizes admin status immediately upon receiving `ZNet.RPC_AdminList`.

# 2.0.9 - Performance Optimizations & Time Sync Smoothness
* **Bed Occupancy Hook Refactor (`PlayerPatches.cs`)**:
  * Replaced universal `ZDO.Set(int, bool)` hook with surgical postfixes on `Player.AttachStart` and `Player.AttachStop` to trigger occupancy recalculation only when players interact with beds.
* **Server Performance & RPC Hardening (`SleepTracker.cs`)**:
  * Eliminated per-frame / 50Hz polling of `GetAllCharacterZDOS()`. Caches occupancy metrics and recalculates strictly on bed transition events and a 1-second server update tick.
  * Replaced unconditional 1-second `RPC_SleepingPlayerInfo` broadcasts with state-change-driven broadcasts and a 3-second heartbeat fallback.
  * Hardened `NotifyBedOccupancyChanged` and `RPC_RequestSleepingPlayerInfo` endpoints by validating sender peer IDs and rate-limiting incoming requests to prevent packet spam.
  * Changed client occupancy notifications and initial state queries to unicast directly to the server peer ID (`ZRoutedRpc.instance.GetServerPeerID()`) instead of broadcasting across all peers.
* **Network Time Peer Synchronization (`ZNetPatches.cs`)**:
  * Implemented 0.25-second active peer `NetTime` broadcast during partial sleep time acceleration, preventing 2-second client time snap-backs.
* **UI Stability & Features (`SleepHudView.cs`)**:
  * Added dynamic 3-arrow sequential chaser (`>>>`) swapping with the bed icon during active partial sleep acceleration (`0 < boost < 100%`). Animation step rate scales dynamically with configured sleep boost percentage (`0.35s` to `0.08s` per step).
  * Resolved `BETTERSLEEPBRUH-4` by guarding `_segmentsRoot` against null in `Refresh()` and `EnsureSegments()` prior to full hierarchy construction.
  * Resolved missing font warnings by assigning resolved font to `TMP_Settings.defaultFontAsset`.
  * Removed lazy `var` keywords across UI creation methods in adherence to workspace engineering standards.
  * Replaced all `?.` on `UnityEngine.Object` derived types with explicit `!= null` checks.
* **Testing Mode Calculation (`ConfigRegistry.cs`)**:
  * Changed testing mode simulation math to add fake players on top of real connected players rather than overriding them, allowing solo testers to act as the final sleeper and trigger `SkipToMorning()`.

# 2.0.8 - Internalized Library & Dependency Updates
* **Dependency Updates**:
  * Updated internalized `Vapok.Valheim.Common` to 3.19.1015.
  * Updated `JotunnLib` dependency to 2.30.2.
* **Code Cleanliness**:
  * Replaced lazy `var` declarations with explicit types across mod startup and UI construction.

# 2.0.7 - Dedicated Server Sleep Tracking Hardening & Valheim 1.0.15 Alignment
* **SleepTracker & GamePatches Null Safety**:
  * In `Game.cs` (`UpdateSleepingPatch.Prefix`), guarded `ZRoutedRpc.instance?.InvokeRoutedRPC(...)` against null instances when `SleepStop` or `SleepStart` RPCs trigger.
  * In `SleepTracker.cs`, added null and validity checks for character `ZDO` instances in `IsCharacterInBedForBoost` and `GetSleepOccupancyCounts`.
  * Added null-conditional invocation for all `ZRoutedRpc.instance` registrations and RPC dispatches in `SleepTracker`.
* **Valheim 1.0.15 Game Reference Alignment**:
  * Updated game assembly bindings to target Valheim `1.0.15`.
  * Internalized `Vapok.Valheim.Common` v3.13.1015.

# 2.0.6 - Splash Window Updates & Valheim 1.0.14 Alignment
* **Splash Window Updates**:
  * Updated telemetry default to unchecked on first launch (Opt-In).
  * Added Send Error Logs toggle (Opt-Out) to capture anonymous crash diagnostics and error reports.
  * Added in-game scrollable Privacy Policy overlay with responsive mouse wheel support.
  * Added interactive tooltip data disclaimers on checkbox hover.
* **Valheim 1.0.14 Alignment**:
  * Aligned publicized game assembly and UnityEngine references to Valheim 1.0.14.
  * Updated internalized  dependency to 3.12.1014.

# 2.0.5 - Jewelcrafting Font Compatibility
* **Compatibility Fix**: Fixed issue where Jewelcrafting packages its own font which was overriding part of a vanilla font, causing the Splash screen to appear blank.
* **Vapok.Common Dependency Bump**: Updated internalized dependency to `Vapok.Valheim.Common` 3.11.1012.

# 2.0.4 - Updated README with Telemetry Information
* **Documentation Update**: Updated the README.md with Anonymous Telemetry and Privacy section per request of mod stores.
* **Vapok.Common Dependency Bump**: Updated internalized dependency to `Vapok.Valheim.Common` 3.9.1012.

# 2.0.3 - Unified Splash Screen & Telemetry Controls
* **Unified Startup Splash Screen & Telemetry**:
  * Updated `Vapok.Valheim.Common` dependency reference to `v3.5.1012`.
  * Registered mod metadata with centralized `ModSplashManager`.
  * Added `ShowSplashOnStartup` and `Enable Anonymous Telemetry` configuration bindings to `ConfigRegistry`.

# 2.0.1 - Dependency & Compatibility Maintenance
* **Runtime & Dependency Updates**:
  * Synchronized package manifest and project references with Jotunn `2.30.0` and BepInEx `5.4.2350`.
  * Verified build pipeline and ILRepack bundling with `Vapok.Valheim.Common` `3.2.1012`.
* **Compatibility & Documentation**:
  * Validated environment time progression, sleep rate calculations, and HUD overlay against current Valheim 1.0 builds.
  * Standardized mod documentation, changelog tiers, and release staging.

# 2.0.0 - Valheim 1.0 Update & Environment System Refactoring
* **Valheim 1.0 Compatibility**:
  * Updated assembly references for Valheim 1.0 (`1.0.12`), BepInEx 5.4.2350, and Jotunn 2.30.0.
  * Rebuilt on .NET Framework 4.8.
  * Bundled latest `Vapok.Valheim.Common` 3.2.1012 via ILRepack.
* **Environment & Time Synchronization (`EnvMan` / `ZNet`)**:
  * Updated Harmony patches targeting `EnvMan.Update` and `EnvMan.UpdateTime` for Valheim 1.0 internal timing loop changes.
  * Refactored world time progression calculations to ensure smooth transition during sleep acceleration without client desync.
  * Synchronized weather and environment state changes across dedicated servers and connected clients via network RPCs.
* **Sleep & Bed Mechanics Patches**:
  * Updated `Game.UpdateSleeping` and `Bed.Interact` patches to properly handle Valheim 1.0 dream/sleep state transitions.
  * Added defensive null checks when querying local player bed references and nearby enemies during sleep eligibility checks.

# 1.0.2 - Time Advancement Fixes & Dependency Updates
* Resolved edge-case issue where day cycle counters failed to increment under rapid sleep transitions.
* Updated Jotunn and BepInEx references.

# 1.0.1 - Dedicated Server Sync & Null Safety
* Fixed configuration sync on dedicated servers.
* Added null checks to avoid errors when sleeping without active environment managers initialized.

# 1.0.0 - Initial Release of BetterSleepBruh
* Initial release of time, environment, and sleep manipulation mod.
* Implemented configurable sleep speed, bed requirements, and day cycle skipping.
