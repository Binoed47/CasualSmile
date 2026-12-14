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
    [SerializeField] private Button coinMultiplierButton;
    [SerializeField] private TMP_Text coinMultiplierText;
    [SerializeField] private Button autoClickerButton;
    [SerializeField] private TMP_Text autoClickerText;

    [Header("Shard Shop")]
    [SerializeField] private ShardManager shardManager;
    [SerializeField] private TMP_Text shardsText;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Button shopToggleButton;
    [SerializeField] private Button[] skinButtons;
    [SerializeField] private TMP_Text[] skinButtonTexts;
    [SerializeField] private Image[] skinIcons;

    [Header("Audio")]
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private Slider volumeSlider;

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
            upgrades.OnCoinUpgradeChanged += UpdateCoinButton;
            upgrades.OnAutoUpgradeChanged += UpdateAutoButton;
        }

        if (tapPowerButton != null && upgrades != null)
        {
            tapPowerButton.onClick.AddListener(upgrades.BuyTapUpgrade);
        }

        if (coinMultiplierButton != null && upgrades != null)
        {
            coinMultiplierButton.onClick.AddListener(upgrades.BuyCoinUpgrade);
        }

        if (autoClickerButton != null && upgrades != null)
        {
            autoClickerButton.onClick.AddListener(upgrades.BuyAutoUpgrade);
        }

        if (shardManager != null)
        {
            shardManager.OnShardsChanged += UpdateShardsUI;
            shardManager.OnShopUpdated += UpdateShopUI;
        }

        if (shopToggleButton != null)
        {
            shopToggleButton.onClick.AddListener(ToggleShop);
        }

        if (skinButtons != null)
        {
            for (int i = 0; i < skinButtons.Length; i++)
            {
                int skinIndex = i;
                if (skinButtons[i] != null)
                {
                    skinButtons[i].onClick.AddListener(() => OnSkinClicked(skinIndex));
                }
            }
        }

        if (volumeSlider != null && audioManager != null)
        {
            volumeSlider.onValueChanged.AddListener(audioManager.SetMasterVolume);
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
            upgrades.OnCoinUpgradeChanged -= UpdateCoinButton;
            upgrades.OnAutoUpgradeChanged -= UpdateAutoButton;
        }

        if (tapPowerButton != null && upgrades != null)
        {
            tapPowerButton.onClick.RemoveListener(upgrades.BuyTapUpgrade);
        }

        if (coinMultiplierButton != null && upgrades != null)
        {
            coinMultiplierButton.onClick.RemoveListener(upgrades.BuyCoinUpgrade);
        }

        if (autoClickerButton != null && upgrades != null)
        {
            autoClickerButton.onClick.RemoveListener(upgrades.BuyAutoUpgrade);
        }

        if (shardManager != null)
        {
            shardManager.OnShardsChanged -= UpdateShardsUI;
            shardManager.OnShopUpdated -= UpdateShopUI;
        }

        if (shopToggleButton != null)
        {
            shopToggleButton.onClick.RemoveListener(ToggleShop);
        }

        if (skinButtons != null)
        {
            for (int i = 0; i < skinButtons.Length; i++)
            {
                if (skinButtons[i] != null)
                {
                    skinButtons[i].onClick.RemoveAllListeners();
                }
            }
        }

        if (volumeSlider != null && audioManager != null)
        {
            volumeSlider.onValueChanged.RemoveListener(audioManager.SetMasterVolume);
        }
    }

    private void ToggleShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(!shopPanel.activeSelf);
        }
    }

    private void OnSkinClicked(int index)
    {
        if (shardManager != null)
        {
            shardManager.SelectOrBuySkin(index);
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

    private void UpdateShardsUI(float shards)
    {
        if (shardsText != null)
        {
            string formatted = shards < 1000f ? $"{shards:0.#}" : FormatNumber(Mathf.FloorToInt(shards));
            shardsText.text = $"Shards: {formatted}";
        }
    }

    private void UpdateShopUI()
    {
        if (shardManager == null || skinButtons == null)
        {
            return;
        }

        for (int i = 0; i < skinButtons.Length; i++)
        {
            bool unlocked = shardManager.IsUnlocked(i);
            bool equipped = shardManager.SelectedSkinIndex == i;
            int cost = shardManager.GetCost(i);

            if (skinButtons[i] != null)
            {
                skinButtons[i].interactable = unlocked || shardManager.Shards >= cost;
            }

            if (skinIcons != null && i < skinIcons.Length && skinIcons[i] != null)
            {
                Sprite s = shardManager.GetSkinSprite(i);
                if (s != null) skinIcons[i].sprite = s;
            }

            if (skinButtonTexts != null && i < skinButtonTexts.Length && skinButtonTexts[i] != null)
            {
                string multText = $"{shardManager.GetMultiplier(i):0.#}x Coins";
                if (equipped) skinButtonTexts[i].text = $"Equipped ({multText})";
                else if (unlocked) skinButtonTexts[i].text = $"Equip ({multText})";
                else skinButtonTexts[i].text = $"{FormatNumber(cost)} Shards\n({multText})";
            }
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

    private void UpdateCoinButton(int level, int cost, bool canAfford)
    {
        if (coinMultiplierButton != null)
        {
            coinMultiplierButton.interactable = canAfford;
        }

        if (coinMultiplierText != null)
        {
            coinMultiplierText.text = $"Coin Boost (Lv.{level})\nCost: {FormatNumber(cost)}";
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
