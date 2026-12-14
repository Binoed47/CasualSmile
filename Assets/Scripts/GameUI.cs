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

    private void OnEnable()
    {
        if (clicker != null)
        {
            clicker.OnHealthChanged += UpdateHealthUI;
            clicker.OnBalanceChanged += UpdateBalanceUI;
        }
    }

    private void OnDisable()
    {
        if (clicker != null)
        {
            clicker.OnHealthChanged -= UpdateHealthUI;
            clicker.OnBalanceChanged -= UpdateBalanceUI;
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
            hpText.text = $"{currentHp} / {maxHp}";
        }
    }

    private void UpdateBalanceUI(int balance)
    {
        if (balanceText != null)
        {
            balanceText.text = $"Coins: {balance}";
        }
    }
}
