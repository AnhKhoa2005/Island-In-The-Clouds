# Island-In-The-Clouds

## Demo Gallery

> The images below are loaded directly from this repository so visitors can quickly preview the visual style, tower roster, and island-themed art direction on GitHub.

<table>
	<tr>
		<td width="50%" align="center">
			<img src="Assets/_Data/Docs/Demo/Demo_1.png" alt="Sky Island Gameplay Background" width="100%" />
			<br/>
		</td>
		<td width="50%" align="center">
			<img src="Assets/_Data/Docs/Demo/Demo_2.png" alt="Island In The Clouds Key Art" width="100%" />
			<br/>
		</td>
	</tr>
	<tr>
		<td width="50%" align="center">
			<img src="Assets/_Data/Docs/Demo/Demo_3.png" alt="First Strike Tower" width="100%" />
			<br/>
		</td>
		<td width="50%" align="center">
			<img src="Assets/_Data/Docs/Demo/Demo_4.png" alt="Siege Tower" width="100%" />
			<br/>
		</td>
	</tr>
</table>

---

## Game Overview

Island-In-The-Clouds is a phase-based Tower Defense game where players defend the Main Base by placing and upgrading towers on build nodes while enemy waves scale harder over time.

### Core Loop

1. Start from MainMenu and select a map.
2. Enter the battlefield with map-specific starting coin.
3. Choose a tower from HUD and enter Build Mode.
4. Place towers on valid build nodes and spend coin.
5. Defend through multiple enemy phases with increasing stats.
6. Earn coin from kills, upgrade/sell towers, and adapt strategy.
7. Win by clearing all phases with Main Base still alive, or lose if base HP reaches zero.

---

## Gameplay Features

- Phase-based enemy spawning with weighted random enemy selection.
- Dynamic difficulty scaling per phase (health, speed, damage, armor).
- Real-time tower placement with ghost preview and node validation.
- Six unique tower archetypes with dedicated skill behavior.
- Full upgrade pipeline for six combat stats per tower.
- Coin economy loop: kill reward, build/upgrade cost, sell refund (50%).
- Result flow with replay, next level, and return-to-main-menu options.
- Object pooling for towers, enemies, bullets, VFX, and popup UI.
- Event-driven UI updates for coin, phase progress, and menus.

---

## Tower Roster

Current build includes 6 tower classes:

- FirstStrikeTower
- FlameTower
- FrostTower
- PoisonTower
- SiegeTower
- GoldHuntingTower

Each tower uses ScriptableObject data with:

- price
- icon
- pool type
- base stats + per-level scaling
- max level and upgrade cost
- unique tower skill

Core upgradable stats:

- Damage
- Fire Rate
- Range
- Critical Chance
- Critical Damage
- Armor Piercing

---

## Skill Highlights

- First Strike: empowered opener shot versus new targets.
- Burning Shot: damage-over-time burn effect.
- Frost Slow: movement slow crowd control.
- Venom Stack: stacking bonus damage on repeated hits.
- Bombardment: periodic AoE burst after hit count threshold.
- Bounty Hunter: bonus coin income on kill.

---

## Controls

| Action                      | Input                                  |
| --------------------------- | -------------------------------------- |
| Select tower for build mode | Click Build on tower card              |
| Choose build node           | Left mouse release / touch release     |
| Confirm build               | Build button in Build Menu             |
| Cancel build                | Cancel button in Build Menu            |
| Select built tower          | Click placed tower node                |
| Upgrade / Sell tower        | Buttons in Tower Action / Upgrade Menu |
| Pause game                  | Pause button on HUD                    |
| Resume / Home / Settings    | Buttons in Pause Menu                  |

---

## Scene Flow

Based on current build settings:

- Index 0: MainMenu
- Index 1: Map1
- Index 2: Map2
- Index 3: Map3

Standard progression flow:

- MainMenu -> LevelSelection -> Map
- In-game HUD -> Phase transitions -> ResultMenu (Win/Lose)
- ResultMenu -> Replay / Next Level / MainMenu

---

## Tech Stack

- Unity 2022.3.62f2
- UniTask (async initialization and flow)
- DOTween (UI/gameplay tween effects)
- Odin Inspector (editor tooling)

---

## Quick Start

1. Open the project with Unity 2022.3.62f2.
2. Load the MainMenu scene (or press Play from current setup if bootstrapped).
3. Click Play and choose Map1, Map2, or Map3.
4. Build towers, manage coin, and survive all phases.
5. Use Replay/Next Level from the Result Menu to continue.
