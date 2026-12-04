using System;
using UnityEngine;
/// <summary>
/// Single source of truth for the player stats.
/// Every other system asks this class instead of doing its own maths.
/// </summary>
public class CharacterStats : MonoBehaviour
{
    [Header("Base Values")]
    [SerializeField] private int baseMaxHealth = 100;
    [SerializeField] private int baseAttack = 5;
    [SerializeField] private int baseDefense = 2;
    [Header("Gain Per Upgrade Level")]
    [SerializeField] private int healthPerLevel = 20;
    [SerializeField] private int attackPerLevel = 2;
    [SerializeField] private int defensePerLevel = 1;
    [Header("Upgrade Cost")]
    [SerializeField] private int baseCost = 60;
    [SerializeField] private float costMultiplier = 1.5f;
    [SerializeField] private int maxStatLevel = 10;
    [Header("References")]
    [SerializeField] private EquipmentManager equipment;
    [SerializeField] private WeaponUpgradeSystem weaponUpgrades;
    public int HealthLevel { get; private set; }
    public int AttackLevel { get; private set; }

    public int DefenseLevel { get; private set; }
    public int MaxStatLevel => maxStatLevel;
    public event Action OnStatsChanged;
    public int MaxHealth => baseMaxHealth + HealthLevel * healthPerLevel;
    public int TotalDefense => baseDefense + DefenseLevel * defensePerLevel;
    public int TotalAttack
    {
        get
        {
            int weaponPower = 0;
            WeaponData weapon = equipment.EquippedWeapon;
            if (weapon != null)
            {
                weaponPower = weapon.attackPower
                + weaponUpgrades.GetBonus(weapon);
            }
            return baseAttack + AttackLevel * attackPerLevel + weaponPower;
        }
    }
    public int GetUpgradeCost(int currentLevel)
    {
        return Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier,
        currentLevel));
    }
    public bool TryUpgradeHealth(CurrencyManager currency)
    {
        if (HealthLevel >= maxStatLevel) return false;
        if (!currency.TrySpend(GetUpgradeCost(HealthLevel))) return false;
        HealthLevel++;
        OnStatsChanged?.Invoke();
        return true;
    }
    public bool TryUpgradeAttack(CurrencyManager currency)
    {
        if (AttackLevel >= maxStatLevel) return false;
        if (!currency.TrySpend(GetUpgradeCost(AttackLevel))) return false;
        AttackLevel++;
        OnStatsChanged?.Invoke();
        return true;
    }

    public bool TryUpgradeDefense(CurrencyManager currency)
    {
        if (DefenseLevel >= maxStatLevel) return false;
        if (!currency.TrySpend(GetUpgradeCost(DefenseLevel))) return false;
        DefenseLevel++;
        OnStatsChanged?.Invoke();
        return true;
    }
    /// <summary>
    /// Defense reduces damage but can never block it completely.
    /// </summary>
    public static int CalculateDamage(int attack, int defense)
    {
        return Mathf.Max(1, attack - defense / 2);
    }
}