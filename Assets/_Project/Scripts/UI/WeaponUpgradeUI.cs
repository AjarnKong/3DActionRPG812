using TMPro;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Shows the upgrade preview for the currently equipped weapon.
/// </summary>
public class WeaponUpgradeUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private EquipmentManager equipment;
    [SerializeField] private WeaponUpgradeSystem upgrades;
    [SerializeField] private CurrencyManager currency;
    [SerializeField] private TextMeshProUGUI weaponNameText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI powerText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Button upgradeButton;
    public void Open()
    {
        panelRoot.SetActive(true);
        // Needed when opened straight from a blacksmith in the world,
        // because the cursor is still locked at that moment
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Refresh();
    }

    public void Close()
    {
        panelRoot.SetActive(false);
    }
    // Hooked to the upgrade button in the Inspector
    public void OnUpgradeClicked()
    {
        upgrades.TryUpgrade(equipment.EquippedWeapon, currency);
        Refresh();
    }
    private void Refresh()
    {
        WeaponData weapon = equipment.EquippedWeapon;
        if (weapon == null)
        {
            weaponNameText.text = "No weapon equipped";
            levelText.text = string.Empty;
            powerText.text = string.Empty;
            costText.text = string.Empty;
            upgradeButton.interactable = false;
            return;
        }
        int level = upgrades.GetLevel(weapon);
        int current = weapon.attackPower + upgrades.GetBonus(weapon);
        bool isMax = upgrades.IsMaxLevel(weapon);
        weaponNameText.text = $"{weapon.displayName} +{level}";
        levelText.text = $"Level {level} / {upgrades.MaxLevel}";
        if (isMax)
        {
            powerText.text = $"Attack {current}";
            costText.text = "Max level reached";
            upgradeButton.interactable = false;
            return;
        }
        int cost = upgrades.GetCost(weapon);
        // Showing the value before and after makes the choice concrete
        powerText.text = $"Attack {current} -> {current + 3}";
        costText.text = cost.ToString("N0");
        upgradeButton.interactable = currency.CanAfford(cost);
    }
}