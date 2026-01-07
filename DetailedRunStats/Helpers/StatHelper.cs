using System.Collections.Generic;

namespace DetailedRunStats.Helpers
{
    /// <summary>
    /// Helper class for organizing and formatting player stats.
    /// EStat enum values discovered from Assets.Scripts.Menu.Shop.EStat
    /// </summary>
    public static class StatHelper
    {
        public enum StatCategory
        {
            Defensive,
            Offensive,
            Utility,
            Movement,
            Economy,
            Spawning
        }

        public class StatDef
        {
            public int EnumValue { get; set; }
            public string DisplayName { get; set; }
            public string Format { get; set; } // "percent", "integer", "float", "multiplier"

            public StatDef(int enumValue, string displayName, string format = "float")
            {
                EnumValue = enumValue;
                DisplayName = displayName;
                Format = format;
            }
        }

        // Stats organized by category - enum values from Assets.Scripts.Menu.Shop.EStat
        public static readonly Dictionary<StatCategory, List<StatDef>> CategorizedStats = new()
        {
            {
                StatCategory.Defensive, new List<StatDef>
                {
                    new(0, "Max HP", "integer"),           // MaxHealth
                    new(1, "HP Regen", "float"),           // HealthRegen
                    new(47, "Overheal", "integer"),        // Overheal
                    new(2, "Shield", "integer"),           // Shield
                    new(4, "Armor", "percent"),            // Armor
                    new(5, "Evasion", "percent"),          // Evasion
                    new(17, "Lifesteal", "percent"),       // Lifesteal
                    new(3, "Thorns", "integer"),           // Thorns
                }
            },
            {
                StatCategory.Offensive, new List<StatDef>
                {
                    new(12, "Damage", "multiplier"),       // DamageMultiplier
                    new(18, "Crit Chance", "percent"),     // CritChance
                    new(19, "Crit Damage", "multiplier"),  // CritDamage
                    new(15, "Attack Speed", "percent"),    // AttackSpeed
                    new(16, "Projectiles", "integer"),     // Projectiles
                    new(45, "Proj. Bounces", "integer"),   // ProjectileBounces
                }
            },
            {
                StatCategory.Utility, new List<StatDef>
                {
                    new(9, "Size", "multiplier"),              // SizeMultiplier
                    new(11, "Proj. Speed", "multiplier"),      // ProjectileSpeedMultiplier
                    new(10, "Duration", "multiplier"),         // DurationMultiplier
                    new(23, "Elite Damage", "multiplier"),     // EliteDamageMultiplier
                    new(24, "Knockback", "multiplier"),        // KnockbackMultiplier
                    new(25, "Move Speed", "multiplier"),       // MoveSpeedMultiplier
                }
            },
            {
                StatCategory.Movement, new List<StatDef>
                {
                    new(46, "Extra Jumps", "integer"),     // ExtraJumps
                    new(26, "Jump Height", "integer"),     // JumpHeight
                }
            },
            {
                StatCategory.Economy, new List<StatDef>
                {
                    new(30, "Luck", "percent"),                // Luck
                    new(38, "Difficulty", "percent"),          // Difficulty
                    new(29, "Pickup Range", "integer"),        // PickupRange
                    new(32, "XP Gain", "multiplier"),          // XpIncreaseMultiplier
                    new(31, "Gold Gain", "multiplier"),        // GoldIncreaseMultiplier
                    new(49, "Silver Gain", "multiplier"),      // SilverIncreaseMultiplier
                }
            },
            {
                StatCategory.Spawning, new List<StatDef>
                {
                    new(39, "Elite Spawn", "multiplier"),      // EliteSpawnIncrease
                    new(40, "Powerup Mult.", "multiplier"),    // PowerupBoostMultiplier
                    new(41, "Powerup Chance", "multiplier"),   // PowerupChance
                }
            }
        };

        // Additional elemental damage stats (optional display)
        public static readonly List<StatDef> ElementalStats = new()
        {
            new(20, "Fire Damage", "multiplier"),      // FireDamage
            new(21, "Ice Damage", "multiplier"),       // IceDamage
            new(22, "Lightning Dmg", "multiplier"),    // LightningDamage
        };

        /// <summary>
        /// Format a stat value for display based on its type.
        /// </summary>
        public static string FormatStatValue(float value, string format)
        {
            return format switch
            {
                "percent" => $"{value * 100:F0}%",
                "integer" => $"{(int)value}",
                "multiplier" => $"{value:F1}x",
                _ => $"{value:F1}"
            };
        }

        /// <summary>
        /// Get display-friendly category name.
        /// </summary>
        public static string GetCategoryDisplayName(StatCategory category)
        {
            return category switch
            {
                StatCategory.Defensive => "Defensive",
                StatCategory.Offensive => "Offensive",
                StatCategory.Utility => "Utility",
                StatCategory.Movement => "Movement",
                StatCategory.Economy => "Economy",
                StatCategory.Spawning => "Spawning",
                _ => category.ToString()
            };
        }
    }
}
