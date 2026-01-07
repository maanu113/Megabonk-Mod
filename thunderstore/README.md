# Detailed Run Stats

Displays all player stats on the death/end-of-run screen in Megabonk. Adds a 4th column to the right of the existing death screen showing your complete stat breakdown.

## Features

- Shows ALL player stats from the in-game Stats panel
- Organized by category for easy reading
- Scrollable panel for viewing all stats
- Appears automatically on death/end-of-run screen

## Stats Displayed

### Defensive
- Max HP
- HP Regen
- Overheal
- Shield
- Armor
- Evasion
- Lifesteal
- Thorns

### Offensive
- Damage
- Crit Chance
- Crit Damage
- Attack Speed
- Projectile Count
- Projectile Bounces

### Utility
- Size
- Projectile Speed
- Duration
- Damage to Elites
- Knockback
- Movement Speed

### Movement
- Extra Jumps
- Jump Height

### Economy
- Luck
- Difficulty
- Pickup Range
- XP Gain
- Gold Gain
- Silver Gain

### Spawning
- Elite Spawn Increase
- Powerup Multiplier
- Powerup Drop Chance

## Installation

### Via Gale Mod Manager (Recommended)
1. Search for "DetailedRunStats" in Gale
2. Click Install

### Manual Installation
1. Ensure BepInEx IL2CPP is installed
2. Extract `DetailedRunStats.dll` to `BepInEx/plugins/DetailedRunStats/`
3. Launch the game

## Compatibility

- Requires BepInEx IL2CPP 6.0.738+
- Compatible with MegabonkTogether multiplayer mod
- Compatible with EnemyHealthBarMod

## Troubleshooting

If stats show "---" or "N/A":
- Check `BepInEx/LogOutput.log` for error messages
- Ensure the mod loaded successfully (look for "DetailedRunStats loaded" in logs)

## Changelog

### v1.0.0
- Initial release
- Full stat display on death screen
- Scrollable categorized layout
