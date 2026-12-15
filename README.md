<div align="center">

# 🛏️ Better Sleep *Bruh!*

### *Dynamic sleep acceleration and multiplayer time progression for Valheim.*

[![GitHub Release](https://img.shields.io/github/v/release/Vapok/BetterSleepBruh?include_prereleases&logo=github&style=for-the-badge)](https://github.com/Vapok/BetterSleepBruh/releases)
[![Thunderstore Version](https://img.shields.io/thunderstore/v/Vapok/BetterSleepBruh?logo=thunderstore&style=for-the-badge)](https://thunderstore.io/c/valheim/p/Vapok/BetterSleepBruh/)
[![Nexus Mods](https://img.shields.io/badge/Nexus_Mods-Available-da8e35?logo=nexusmods&style=for-the-badge)](https://www.nexusmods.com/valheim/mods/3280)
<br>
[![Discord](https://img.shields.io/badge/Discord-Join%20Community-7289da?logo=discord&logoColor=white&style=for-the-badge)](https://discord.gg/5YAJkRFBXt)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](https://opensource.org/licenses/MIT)

---

</div>

Gone are the days of yelling in chat for everyone to sprint to bed or log off just to make the dark, perilous night pass. **Better Sleep Bruh!** introduces dynamic time acceleration to Valheim: the more players resting in bed on a multiplayer server, the faster night ticks away!

---

<div align="center">

<br>

[![Survival Servers](https://raw.githubusercontent.com/Vapok/BetterSleepBruh/main/images/survivalservers_banner.png)](https://www.survivalservers.com/services/game_servers/valheim/?ref=vapok)

</div>

## 🌙 How It Works

* 💤 **Proportional Acceleration**: Nighttime automatically accelerates proportionally to the percentage of players currently sleeping in beds.
* 🛌 **No 100% Requirement**: If some players are out sailing on a longship, mining in a crypt, or AFK, players back at base can still sleep to significantly speed up the night.
* 🪶 **On-Screen Pillow HUD**: An intuitive on-screen HUD displays pillow icons for all connected players, lighting up in real time as Vikings tuck themselves into bed.
* 🌅 **Smooth Morning Ramp-Down**: Time speed smoothly transitions back to 1x as dawn approaches so you never get jolted awake.

### 📊 Sleep Speed Example

| Players Connected | Players in Bed | Active Speed Bonus | Nighttime Experience |
| :---: | :---: | :---: | :--- |
| **5** | **5 (100%)** | **100%** | Full vanilla dream state; instant skip to morning. |
| **5** | **4 (80%)** | **80%** | Blazing-fast night progression. |
| **5** | **3 (60%)** | **60%** | Fast night acceleration while miners/sailors continue working. |
| **5** | **1 (20%)** | **20%** | Noticeable time speedup for the solo sleeper. |
| **5** | **0 (0%)** | **0%** | Normal vanilla passage of time. |

---

## ⚙️ Configuration & Settings

Configure via the in-game [BepInEx Configuration Manager](https://github.com/BepInEx/BepInEx.ConfigurationManager) (<kbd>F1</kbd>) or in `vapok.mods.BetterSleepBruh.cfg`:

### Server Settings

| Setting | Default | Description |
| :--- | :--- | :--- |
| **Sleep Start** | `0.5` *(Noon)* | Earliest day fraction when players are permitted to sleep. |
| **Bonus Multiplier** | `0.6` | Scales the bonus increment added on top of normal time. |
| **Bonus Increment Scale** | `20x` | Multiplier scaling the speed bonus per sleeping player. |
| **Boost Fade (Real Seconds)** | `3.0s` | Seconds before morning when time acceleration ramps down to standard speed. |
| **Use Vanilla Sleep Start** | `false` | When enabled, enforces standard vanilla nighttime sleep eligibility checks. |
| **Enable Testing Mode** | `false` | Developer testing mode to simulate connected and sleeping players. |

### Station & World Timers

| Setting | Default | Description |
| :--- | :--- | :--- |
| **Protect Cooking Timers** | `true` | Food on cooking stations and in ovens will not cook or burn faster during partial sleep. |
| **Protect Smelter Timers** | `true` | Smelters, blast furnaces, and kilns process at normal speed during partial sleep. |
| **Protect Crop Timers** | `true` | Planted crops and saplings grow at normal speed during partial sleep. |
| **Protect Mead Timers** | `true` | Fermenters and mead barrels ferment at normal speed during partial sleep. |
| **Protect Pickable Timers** | `true` | Berry bushes and wild harvestables respawn at normal speed during partial sleep. |

### Ocean & Boat Physics

| Setting | Default | Description |
| :--- | :--- | :--- |
| **Decouple Water Wave Speed** | `true` | Ocean wave simulation moves at normal real-time speed while time is accelerated, preventing violent wave physics. |
| **Calm Ocean During Sleep** | `true` | Ocean waves are calmed and smoothed while night is accelerated. |
| **Ocean Calm Multiplier** | `0.5` | Wave height multiplier applied when ocean calming is active (0.0 = completely flat, 1.0 = normal). |
| **Prevent Boat Sleep Impact Damage** | `true` | Prevents boats from taking spurious water impact damage from waves during accelerated sleep. |
| **Suppress Boat Impact Screen Shake** | `true` | Prevents camera screen shake caused by high-velocity wave wakes during accelerated sleep. |

---

## 🛡️ Advanced Safeguards

* 🖥️ **Server-Driven Operation**: Time calculations run strictly on the server. Clients do not need the mod installed to benefit from sleep acceleration (the client mod is only required for the on-screen Pillow HUD).
* 🔄 **Smooth Environment Sync**: Weather, skybox lighting, and day counters transition smoothly across all clients without stutter or desync.
* 🌐 **ServerSync Enforced**: Configuration parameters are managed by server admins and synced to all clients automatically.

---

## 🤝 Verified Mod Compatibility

<div align="center">

| Mod | Compatibility Status |
| :--- | :--- |
| **AdventureBackpacks** | 🟢 Fully Supported |
| **NoFogBruh** | 🟢 Fully Supported |
| **Valheim Plus** | 🟢 Fully Supported |
| **Jotunn / JVL Mods** | 🟢 Fully Supported |

</div>

---

## 🌐 Available Translations

<div align="center">

🇺🇸 **English** (Default)

</div>

*Want to help translate Better Sleep Bruh? Community translations are welcome! Please submit a PR on [GitHub](https://github.com/Vapok/BetterSleepBruh) or stop by our [Discord](https://discord.gg/5YAJkRFBXt).*

---

## 📥 Installation & Server Setup

### Mod Manager (Recommended)
1. Install via **R2ModMan** or **Thunderstore Mod Manager**.
2. Dependencies (`BepInExPack`, `Jotunn (JVL)`) are installed automatically.

### Dedicated Servers
* **Server Installation**: Place the DLL on the dedicated server to enable sleep acceleration for all players.
* **Client Installation (Optional)**: Recommended for players who want to see the visual on-screen Pillow HUD.

---

---

## 🔌 For Mod Developers & AI Coding Agents

* 🤖 **[AI Agent Rules & Invariants](AGENTS.md)**: Guidelines for AI assistants (Cursor, Claude, Copilot, ChatGPT, Gemini).
* ⚠️ **Integration Policy**: BetterSleepBruh is a self-contained mod without a public API. Do not use reflection or Harmony patches on internal classes.
* 💡 **Feature Requests**: If you need integration hooks or functionality, open a [Feature Request](https://github.com/Vapok/BetterSleepBruh/issues) or reach out in our [Discord](https://discord.gg/5YAJkRFBXt).

---

## 🤖 AI Disclosure & Transparency Audit

In accordance with mod store's various AI policies, below is the full transparency breakdown for **BetterSleepBruh**:

* **Audit Status**: `AI GENERATED`
* **Weighted LLM Score**: `36.3%`

| Category | Evaluated Surface | LLM Score | Status |
| :--- | :--- | :--- | :--- |
| **C# Assembly & Logic** | Decompiled C# source (95 files) | `48.3%` | Forensic telemetry indicates approximately 48.3% of the substantive C# codebase (1,551 of 3,214 lines across 3 core files including SleepHudView.cs and SleepTracker.cs) exhibits structured post-decompilation LLM idioms and component state scaffolding. |
| **Package Manifest & Structure** | Manifest, structure & icon (v2.1.9) | `0.0%` | Package manifest is properly structured, and the 256x256 storefront icon (icon.png) contains explicit desktop image-editor metadata chunks with flat brand and screenshot composition indicating a 100% authentic human asset. |
| **Documentation & Copywriting** | Package documentation (10612 chars) | `85.0%` | The README.md features systematic emoji-prefixed section headers, HTML alignment blocks, structured Markdown compatibility and configuration tables, and polished promotional copywriting characteristic of extensive LLM formatting. |
| **Visual & Audio Media** | In-package Unity & media assets | `0.0%` | The mod contains zero in-mod UnityFS AssetBundles and only 3 simple embedded PNG vector/pixel UI resource icons (sleephud_bed.png, sleephud_moon.png, sleephud_pillow.png) without AI generation artifacts. |

---

## 🔒 Anonymous Telemetry, Error Reporting & Privacy

BetterSleepBruh includes lightweight, privacy-first telemetry and error reporting to help monitor mod stability, diagnose unhandled bugs, and track active version adoption across game updates.

* **100% Anonymous**: We never collect personal data, Steam IDs, IP addresses, character/world names, or file system paths. Stack traces from errors are automatically sanitized to strip local user directories.
* **Granular Player Control**:
  * **Anonymous Telemetry (Opt-In)**: Tracks version adoption and session launches. Defaults to **unchecked / disabled** when first loaded (`Enable Anonymous Telemetry = false`).
  * **Error Reporting (Opt-Out)**: Captures sanitized mod crash diagnostics to rapidly identify and fix bugs. Defaults to **enabled** (`Send Error Reports = true`) with one-click opt-out.
  * **Data Disclaimers**: Hover over any toggle in the startup modal for interactive tooltip disclaimers detailing exactly what data is transmitted.
* **In-Game & Online Privacy Policy**: The full privacy policy can be viewed directly in-game by clicking **`[ PRIVACY POLICY ]`** on the startup splash modal, or online at [vapok.io/privacy-policy](https://vapok.io/privacy-policy/).
* **Configuration Files**: Settings can be managed in-game via the startup modal, through the BepInEx Configuration Manager, or under `[Local Config]` in `BepInEx/config/vapok.mods.BetterSleepBruh.cfg`.

---

<div align="center">

### 👨‍💻 Created by Vapok Gaming

[![Vapok Gaming](https://avatars.githubusercontent.com/u/1264136?s=120&v=4)](https://github.com/Vapok)

**Author**: [Vapok](https://github.com/Vapok)  
**Source Code**: [GitHub Repository](https://github.com/Vapok/BetterSleepBruh)  
**Community & Support**: [Discord Server](https://discord.gg/5YAJkRFBXt)  
**Changelog**: [Release Notes](https://github.com/Vapok/BetterSleepBruh/blob/main/CHANGELOG.md)

</div>
