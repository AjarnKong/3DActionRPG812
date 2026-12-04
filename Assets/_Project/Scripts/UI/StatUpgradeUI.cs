using TMPro;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Shows the three upgradable stats and handles the purchase buttons.
/// </summary>
public class StatUpgradeUI : MonoBehaviour
{
    /// <summary>
    /// Groups the four changing parts of one stat row,
    /// so the Inspector shows three tidy blocks instead of twelve fields.
    /// </summary>
    [System.Serializable]
    public class StatRow
    {
        public TextMeshProUGUI valueText;
        public TextMeshProUGUI levelText;
        public TextMeshProUGUI costText;
        public Button upgradeButton;
    }
    [Header("References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private CharacterStats stats;
    [SerializeField] private CurrencyManager currency;
    [SerializeField] private TextMeshProUGUI goldText;
    [Header("Rows")]
    [SerializeField] private StatRow healthRow;
    [SerializeField] private StatRow attackRow;
    [SerializeField] private StatRow defenseRow;
    public void Open()
    {
        panelRoot.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Refresh();
    }
    public void Close()
    {
        panelRoot.SetActive(false);
    }
    // The three methods below are hooked to the buttons in the Inspector

    public void OnUpgradeHealthClicked()
    {
        stats.TryUpgradeHealth(currency);
        Refresh();
    }
    public void OnUpgradeAttackClicked()
    {
        stats.TryUpgradeAttack(currency);
        Refresh();
    }
    public void OnUpgradeDefenseClicked()
    {
        stats.TryUpgradeDefense(currency);
        Refresh();
    }
    private void Refresh()
    {
        goldText.text = currency.Gold.ToString("N0");
        DrawRow(healthRow, stats.MaxHealth, stats.HealthLevel);
        DrawRow(attackRow, stats.TotalAttack, stats.AttackLevel);
        DrawRow(defenseRow, stats.TotalDefense, stats.DefenseLevel);
    }
    /// <summary>
    /// One method draws every row, so the three rows can never
    /// drift apart in behaviour.
    /// </summary>
    private void DrawRow(StatRow row, int currentValue, int level)
    {
        row.valueText.text = currentValue.ToString();
        row.levelText.text = $"Lv. {level} / {stats.MaxStatLevel}";
        if (level >= stats.MaxStatLevel)
        {
            row.costText.text = "MAX";
            row.upgradeButton.interactable = false;
            return;
        }
        int cost = stats.GetUpgradeCost(level);
        row.costText.text = cost.ToString("N0");
        row.upgradeButton.interactable = currency.CanAfford(cost);
    }
}