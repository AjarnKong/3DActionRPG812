using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores weapon upgrade levels for the current play session.
/// Levels live here and never inside the ScriptableObject asset,
/// because asset values persist after play mode ends.
/// </summary>
public class WeaponUpgradeSystem : MonoBehaviour
{
    [SerializeField] private int maxLevel = 5;
    [SerializeField] private int baseCost = 80;
    [SerializeField] private float costMultiplier = 1.8f;
    [SerializeField] private int bonusPerLevel = 3;
    // Keyed by itemId so the data survives a save and load cycle
    private readonly Dictionary<string, int> _levels = new Dictionary<string, int>();
    public int MaxLevel => maxLevel;
    public event Action OnUpgradeChanged;
    public int GetLevel(WeaponData weapon)
    {
        if (weapon == null)
        {
            return 0;
        }
        return _levels.TryGetValue(weapon.itemId, out int level) ? level : 0;
    }
    public int GetBonus(WeaponData weapon)
    {
        return GetLevel(weapon) * bonusPerLevel;
    }
    public bool IsMaxLevel(WeaponData weapon)
    {
        return GetLevel(weapon) >= maxLevel;
    }
    /// <summary>
    /// Geometric growth keeps early upgrades cheap and late ones meaningful.
    /// </summary>
    public int GetCost(WeaponData weapon)
    {
        int level = GetLevel(weapon);
        return Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, level));
    }
    public bool TryUpgrade(WeaponData weapon, CurrencyManager currency)
    {
        if (weapon == null || IsMaxLevel(weapon))
        {
            return false;
        }

        if (!currency.TrySpend(GetCost(weapon)))
        {
            return false;
        }
        _levels[weapon.itemId] = GetLevel(weapon) + 1;
        OnUpgradeChanged?.Invoke();
        return true;
    }
}