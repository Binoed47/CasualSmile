using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClickerController clicker;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text balanceText;

    [Header("Upgrades")]
    [SerializeField] private UpgradeManager upgrades;
    [SerializeField] private Button tapPowerButton;
    [SerializeField] private TMP_Text tapPowerText;
    [SerializeField] private Button autoClickerButton;
    [SerializeField] private TMP_Text autoClickerText;

    private void OnEnable()
    {
        if (clicker != null)
        {
            clicker.OnHealthChanged += UpdateHealthUI;
            clicker.OnBalanceChanged += UpdateBalanceUI;
        }

        if (upgrades != null)
        {
            upgrades.OnTapUpgradeChanged += UpdateTapButton;
            upgrades.OnAutoUpgradeChanged += UpdateAutoButton;
        }

        if (tapPowerButton != null && upgrades != null)
        {
            tapPowerButton.onClick.AddListener(upgrades.BuyTapUpgrade);
        }

        if (autoClickerButton != null && upgrades != null)
        {
            autoClickerButton.onClick.AddListener(upgrades.BuyAutoUpgrade);
        }
    }

    private void OnDisable()
    {
        if (clicker != null)
        {
            clicker.OnHealthChanged -= UpdateHealthUI;
            clicker.OnBalanceChanged -= UpdateBalanceUI;
        }

        if (upgrades != null)
        {
            upgrades.OnTapUpgradeChanged -= UpdateTapButton;
            upgrades.OnAutoUpgradeChanged -= UpdateAutoButton;
        }

        if (tapPowerButton != null && upgrades != null)
        {
            tapPowerButton.onClick.RemoveListener(upgrades.BuyTapUpgrade);
        }

        if (autoClickerButton != null && upgrades != null)
        {
            autoClickerButton.onClick.RemoveListener(upgrades.BuyAutoUpgrade);
        }
    }

    private void UpdateHealthUI(int currentHp, int maxHp)
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHp;
            hpSlider.value = currentHp;
        }

        if (hpText != null)
        {
            hpText.text = $"{FormatNumber(currentHp)} / {FormatNumber(maxHp)}";
        }
    }

    private void UpdateBalanceUI(int balance)
    {
        if (balanceText != null)
        {
            balanceText.text = $"Coins: {FormatNumber(balance)}";
        }
    }

    private void UpdateTapButton(int level, int cost, bool canAfford)
    {
        if (tapPowerButton != null)
        {
            tapPowerButton.interactable = canAfford;
        }

        if (tapPowerText != null)
        {
            tapPowerText.text = $"Tap Power (Lv.{level})\nCost: {FormatNumber(cost)}";
        }
    }

    private void UpdateAutoButton(int level, int cost, bool canAfford)
    {
        if (autoClickerButton != null)
        {
            autoClickerButton.interactable = canAfford;
        }

        if (autoClickerText != null)
        {
            autoClickerText.text = $"Auto-Clicker (Lv.{level})\nCost: {FormatNumber(cost)}";
        }
    }

    private static string FormatNumber(int value)
    {
        if (value < 1000) return value.ToString();
        if (value < 1_000_000) return $"{value / 1000f:0.#}K";
        return $"{value / 1_000_000f:0.##}M";
    }
}
