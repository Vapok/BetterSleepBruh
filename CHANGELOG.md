# 2.1.9 - Wave Speed, Morning Wake-Up & Sleep HUD Fixes
* **Ocean Wave Speed**: Fixed ocean waves staying sped up after sleeping ended or running too fast at high frame rates. Waves now stay at normal speed during and after sleep.
* **Morning Wake-Up & 6:00 AM Time Stop**: Fixed a bug (especially with mods that change day and night length like Seasons) where time could freeze at 6:00 AM and players stayed in bed until everyone stood up manually.
* **Sleep Bar After Full Night Skip**: Fixed the sleep bar staying on screen and flashing fast-forward arrows after waking up from a full night skip.

<details>
<summary><b>2.0 Changelog History (Valheim Release)</b> (<i>click to expand</i>)</summary>



### 2.1.8 - Ocean Calming, Boat Protection & Server Bot Fixes
* **Ocean Calming**: Fixed ocean calming so both big ocean waves and visible water waves flatten down to the configured Ocean Calm Multiplier during partial sleep, while keeping wind and sailing speed normal.
* **Boat Wave Damage**: Fixed wave timing running too fast during partial sleep and snapping forward when sleep ends, which caused boats to take wave impact damage even with boat protection enabled.
* **Boat Protection Settings**: Prevent Boat Sleep Impact Damage and Suppress Boat Impact Screen Shake now work independently when toggled separately, with a short grace window while waves return to normal.
* **Multiplayer Sync**: Improved how clients receive sleep status from the server so ocean and boat protections stay active even if the sleep bar UI is hidden or moved by another mod.
* **Dedicated Server Night Skip**: Fixed an issue where server mods that add a fake bot to the F2 player list (such as ServerRestart) prevented night from skipping when all real players were in bed.



### 2.1.7 - Store Packaging & Dependency Alignment
* **Compatibility**: Updated internal dependencies and store build packaging.



### 2.1.6 - Valheim 1.0.32 Update & Dependency Alignment
* **Compatibility**: Updated dependencies for Valheim 1.0.32 stability.

### 2.1.5 - Dedicated Server Crop, Mead & Pickable Timer Sync Fix
* **Crop, Mead & Pickable Timers**: Fixed a bug on multiplayer and dedicated servers where logging out and back in with timer protections enabled caused remaining grow, fermentation, and respawn times to jump backward and increase instead of counting down.
* **Existing World Recovery**: Crops, fermenters, and berry bushes that had their timers pushed into the future by this bug will automatically recover when loaded.
* **Fermenter Batches**: Fixed an issue where sleep time skipped while a fermenter was empty could delay the next batch of mead added to that barrel.
* **Compatibility**: Updated Jotunn to 2.30.3 and dependencies for Valheim 1.0.31 stability.
### 2.1.4 - Valheim 1.0.30 Update & Dependency Alignment
* **Compatibility**: Updated dependencies for Valheim 1.0.30 stability.

### 2.1.3 - Valheim 1.0.21 Update & Stability Fixes
* **Sleep Tracking**: Fixed a rare error when checking sleeping players while a world is loading or shutting down.
* **Documentation**: Added AI transparency audit disclosure to README.
* **Compatibility**: Updated dependencies for Valheim 1.0.21 and BepInEx 5.4.2360.




### 2.1.2 - Dependency Updates & Valheim 1.0.20 Alignment
* **Compatibility**: Updated internal dependencies for stability and Valheim 1.0.20 compatibility.

### 2.1.1 - Dependency Updates & Stability
* Updated internal dependencies for stability.

### 2.1.0 - Station & Ocean Partial Sleep Safeguards
* **Station Timer Protections**: Cooking stations, ovens, smelters, blast furnaces, kilns, crops, mead fermenters, and wild pickables (berry bushes and mushrooms) now progress at normal speed during partial sleep instead of accelerating.
* **Granular Server Settings**: Added independent server-synced settings under `[Station Timers]` allowing admins to toggle protections for cooking, smelters, crops, mead, and pickables individually.
* **Calmer Ocean Waves**: Decoupled physical wave simulation speed during partial sleep and added a smooth wave damping effect to keep sea conditions calm while night accelerates.
* **Boat Safeguards**: Suppressed unintended high-speed wake impact damage and camera screen shake on boats during accelerated sleep.
* **Sleep HUD Stability**: Fixed a duplicate network registration that could cause the sleep HUD arrow animation to stop flashing.
* **General Stability**: Added safety checks to prevent dedicated server timing exceptions during sleep transitions.

### 2.0.12 - Compatibility Stability
* **Compatibility Stability**: Updated dependencies for third party mod compatibilities.

### 2.0.11 - Nighttime Skip & Networking Stability
* **Dedicated Server Stability**: Guarded nighttime skip routines against rare server timing exceptions.
* **Network RPC Optimization**: Replaced legacy network target references with explicit peer constants.
* **Dependency Updates**: Updated internal dependencies for stability.

### 2.0.10 - Configuration Sync & Stability Updates
* **Sleep HUD Visibility**: Fixed an issue where the sleep HUD would not appear for some players on dedicated servers or multiplayer.
* **Configuration Sync**: Resolved a library configuration synchronization issue.
* **Dependency Updates**: Updated internal dependencies for stability.

### 2.0.9 - Performance Optimizations & Time Sync Smoothness
* **Nighttime Stutter Fix**: Fixed game stuttering when players get into bed by updating player counts only when players enter or leave bed instead of checking every game frame.
* **Smoother Fast-Forward**: Network time is now synchronized more frequently during sleep acceleration to prevent sudden time jumps on multiplayer servers.
* **Time Acceleration Indicator**: Added animated flashing arrows in place of the bed icon that blink faster as sleep boost increases, giving a clear visual cue when nighttime is speeding up.
* **Testing Mode Improvements**: Testing mode now properly adds simulated players to real player counts, making it easier to test sleep acceleration when playing alone.
* **Display Improvements**: Cleaned up the sleep pillow display so it appears right away and doesn't show console warnings about fonts.

### 2.0.8 - Dependency Updates & Code Maintenance
* **Dependency Updates**: Updated Jotunn to 2.30.2 and internal dependencies for stability.
* **Code Maintenance**: Refactored internal code to adhere to workspace engineering standards.

### 2.0.7 - Dedicated Server Sleep Tracking Hardening & Valheim 1.0.15 Alignment
* **Dedicated Server Sleep Tracking Hardening**: Added null-safety checks across network calls and character bed occupancy checks, preventing crashes on dedicated servers during sleep cycles and time-skip transitions.
* **Valheim 1.0.15 Alignment**: Updated all game assembly references for stability with the latest game patch.

### 2.0.6 - Splash Window Updates & Valheim 1.0.14 Alignment
* **Splash Window Updates**:
  * Telemetry is now unchecked when first loaded (Opt-In visibility)
  * Added Send Error Logs (Opt-Out)
  * Privacy Policy is now available directly in-game
  * Added Data Disclaimers on hover over checkboxes for transparency on what data is sent
* **Valheim 1.0.14 Alignment**: Updated game assembly references for Valheim 1.0.14.

### 2.0.5 - Jewelcrafting Font Compatibility
* Fixed: Jewelcrafting packages its own font which was overriding part of a vanilla font, causing the Splash screen to appear blank.

### 2.0.4 - Updated README with Telemetry Information
* Updated the README.md with Anonymous Telemetry information per request of mod stores.

### 2.0.3 - Unified Splash Screen & Telemetry Controls
* **Unified Startup Splash Screen**: Integrated with a centralized startup splash screen.
  * Added configurable `Show on Game Startup` which can be enabled or disabled in the configuration file.
* **Anonymous Telemetry**: 
  * Added configurable `Enable Anonymous Telemetry` configuration which can be enabled or disabled in the configuration file.
    * Defaults to enabled with auto-opt-in on launch. Uncheck to Opt-Out
    * ANONYMOUS DATA ONLY - I track version number and usage data. No personal data is ever collected. For more information, see the [Privacy Policy](https://vapok.io/privacy-policy/).

### 2.0.1 - Dependency & Compatibility Maintenance
* **Dependency Updates**: Updated Jotunn and BepInEx runtime package bindings.
* **Compatibility Maintenance**: Verified compatibility against the latest Valheim 1.0 release.
* **Documentation Improvements**: Standardized README, user guides, and technical patch documentation.

### 2.0.0 - Updating for Valheim 1.0+
* Updated codebase and game references for Valheim 1.0.
* Modernized world time and sleep progression mechanics.
* Improved dedicated server synchronization and stability.

</details>
