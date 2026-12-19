using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private ClickerController clicker;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text balanceText;

    [SerializeField] private UpgradeManager upgrades;
    [SerializeField] private Button tapPowerButton;
    [SerializeField] private TMP_Text tapPowerText;
    [SerializeField] private Button coinMultiplierButton;
    [SerializeField] private TMP_Text coinMultiplierText;
    [SerializeField] private Button autoClickerButton;
    [SerializeField] private TMP_Text autoClickerText;

    [SerializeField] private ShardManager shardManager;
    [SerializeField] private TMP_Text shardsText;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Button shopToggleButton;
    [SerializeField] private Button[] skinButtons;
    [SerializeField] private TMP_Text[] skinButtonTexts;
    [SerializeField] private Image[] skinIcons;

    [SerializeField] private AudioManager audioManager;
    [SerializeField] private Slider volumeSlider;

    private void OnEnable()
    {
        clicker.OnHealthChanged += UpdateHealthUI;
        clicker.OnBalanceChanged += UpdateBalanceUI;

        upgrades.OnTapUpgradeChanged += UpdateTapButton;
        upgrades.OnCoinUpgradeChanged += UpdateCoinButton;
        upgrades.OnAutoUpgradeChanged += UpdateAutoButton;

        tapPowerButton.onClick.AddListener(upgrades.BuyTapUpgrade);
        coinMultiplierButton.onClick.AddListener(upgrades.BuyCoinUpgrade);
        autoClickerButton.onClick.AddListener(upgrades.BuyAutoUpgrade);

        shardManager.OnShardsChanged += UpdateShardsUI;
        shardManager.OnShopUpdated += UpdateShopUI;
        shopToggleButton.onClick.AddListener(ToggleShop);

        for (int i = 0; i < skinButtons.Length; i++)
        {
            int skinIndex = i;
            skinButtons[i].onClick.AddListener(() => shardManager.SelectOrBuySkin(skinIndex));
        }

        volumeSlider.onValueChanged.AddListener(audioManager.SetMasterVolume);
    }

    private void OnDisable()
    {
        clicker.OnHealthChanged -= UpdateHealthUI;
        clicker.OnBalanceChanged -= UpdateBalanceUI;

        upgrades.OnTapUpgradeChanged -= UpdateTapButton;
        upgrades.OnCoinUpgradeChanged -= UpdateCoinButton;
        upgrades.OnAutoUpgradeChanged -= UpdateAutoButton;

        tapPowerButton.onClick.RemoveListener(upgrades.BuyTapUpgrade);
        coinMultiplierButton.onClick.RemoveListener(upgrades.BuyCoinUpgrade);
        autoClickerButton.onClick.RemoveListener(upgrades.BuyAutoUpgrade);

        shardManager.OnShardsChanged -= UpdateShardsUI;
        shardManager.OnShopUpdated -= UpdateShopUI;
        shopToggleButton.onClick.RemoveListener(ToggleShop);

        for (int i = 0; i < skinButtons.Length; i++)
            skinButtons[i].onClick.RemoveAllListeners();

        volumeSlider.onValueChanged.RemoveListener(audioManager.SetMasterVolume);
    }

    private void ToggleShop()
    {
        shopPanel.SetActive(!shopPanel.activeSelf);
    }

    private void UpdateHealthUI(int currentHp, int maxHp)
    {
        hpSlider.maxValue = maxHp;
        hpSlider.value = currentHp;
        hpText.text = $"{FormatNumber(currentHp)} / {FormatNumber(maxHp)}";
    }

    private void UpdateBalanceUI(int balance)
    {
        balanceText.text = $"Coins: {FormatNumber(balance)}";
    }

    private void UpdateShardsUI(float shards)
    {
        string formatted = shards < 1000f ? $"{shards:0.#}" : FormatNumber(Mathf.FloorToInt(shards));
        shardsText.text = $"Shards: {formatted}";
    }

    private void UpdateShopUI()
    {
        for (int i = 0; i < skinButtons.Length; i++)
        {
            bool unlocked = shardManager.IsUnlocked(i);
            bool equipped = shardManager.SelectedSkinIndex == i;
            int cost = shardManager.GetCost(i);

            skinButtons[i].interactable = unlocked || shardManager.Shards >= cost;
            skinIcons[i].sprite = shardManager.GetSkinSprite(i);

            string multText = $"{shardManager.GetMultiplier(i):0.#}x Coins";
            if (equipped)
                skinButtonTexts[i].text = $"Equipped ({multText})";
            else if (unlocked)
                skinButtonTexts[i].text = $"Equip ({multText})";
            else
                skinButtonTexts[i].text = $"{FormatNumber(cost)} Shards\n({multText})";
        }
    }

    private void UpdateTapButton(int level, int cost, bool canAfford) =>
        SetUpgradeButton(tapPowerButton, tapPowerText, "Tap Power", level, cost, canAfford);

    private void UpdateCoinButton(int level, int cost, bool canAfford) =>
        SetUpgradeButton(coinMultiplierButton, coinMultiplierText, "Coin Boost", level, cost, canAfford);

    private void UpdateAutoButton(int level, int cost, bool canAfford) =>
        SetUpgradeButton(autoClickerButton, autoClickerText, "Auto-Clicker", level, cost, canAfford);

    private static void SetUpgradeButton(Button button, TMP_Text label, string title, int level, int cost, bool canAfford)
    {
        button.interactable = canAfford;
        label.text = $"{title} (Lv.{level})\nCost: {FormatNumber(cost)}";
    }

    private static string FormatNumber(int value)
    {
        if (value < 1000) return value.ToString();
        if (value < 1_000_000) return $"{value / 1000f:0.#}K";
        return $"{value / 1_000_000f:0.##}M";
    }
}
