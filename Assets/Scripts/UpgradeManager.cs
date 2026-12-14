using System;
using System.Collections;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClickerController clicker;

    [Header("Tap Power Upgrade")]
    [SerializeField] private int tapUpgradeBaseCost = 15;
    [SerializeField] private float tapCostMultiplier = 1.45f;
    [SerializeField] private int tapDamageBonus = 5;

    [Header("Auto-Clicker Upgrade")]
    [SerializeField] private int autoUpgradeBaseCost = 100;
    [SerializeField] private float autoCostMultiplier = 1.75f;
    [SerializeField] private int autoBaseDamage = 8;
    [SerializeField] private float autoBaseInterval = 1f;
    [SerializeField] private float autoMinInterval = 0.25f;
    [SerializeField] private float autoIntervalStep = 0.1f;

    public event Action<int, int, bool> OnTapUpgradeChanged;
    public event Action<int, int, bool> OnAutoUpgradeChanged;
    public event Action OnUpgradePurchased;

    private int tapLevel;
    private int tapCost;
    private int autoLevel;
    private int autoCost;
    private Coroutine autoClickRoutine;

    private void Awake()
    {
        tapCost = tapUpgradeBaseCost;
        autoCost = autoUpgradeBaseCost;
    }

    private void OnEnable()
    {
        if (clicker != null)
        {
            clicker.OnBalanceChanged += HandleBalanceChanged;
        }
    }

    private void OnDisable()
    {
        if (clicker != null)
        {
            clicker.OnBalanceChanged -= HandleBalanceChanged;
        }

        if (autoClickRoutine != null)
        {
            StopCoroutine(autoClickRoutine);
            autoClickRoutine = null;
        }
    }

    private void Start()
    {
        int currentBalance = clicker != null ? clicker.Balance : 0;
        NotifyAll(currentBalance);
    }

    public void BuyTapUpgrade()
    {
        if (clicker == null || !clicker.TrySpendCoins(tapCost))
        {
            return;
        }

        tapLevel++;
        clicker.AddTapDamage(tapDamageBonus);
        tapCost = Mathf.CeilToInt(tapCost * tapCostMultiplier);

        OnUpgradePurchased?.Invoke();
        NotifyAll(clicker.Balance);
    }

    public void BuyAutoUpgrade()
    {
        if (clicker == null || !clicker.TrySpendCoins(autoCost))
        {
            return;
        }

        autoLevel++;
        autoCost = Mathf.CeilToInt(autoCost * autoCostMultiplier);

        if (autoClickRoutine == null)
        {
            autoClickRoutine = StartCoroutine(AutoClickLoop());
        }

        OnUpgradePurchased?.Invoke();
        NotifyAll(clicker.Balance);
    }

    private void HandleBalanceChanged(int balance)
    {
        NotifyAll(balance);
    }

    private void NotifyAll(int balance)
    {
        OnTapUpgradeChanged?.Invoke(tapLevel, tapCost, balance >= tapCost);
        OnAutoUpgradeChanged?.Invoke(autoLevel, autoCost, balance >= autoCost);
    }

    private IEnumerator AutoClickLoop()
    {
        while (autoLevel > 0)
        {
            float interval = Mathf.Max(autoMinInterval, autoBaseInterval - (autoLevel - 1) * autoIntervalStep);
            yield return new WaitForSeconds(interval);

            if (clicker != null)
            {
                clicker.ApplyHit(autoBaseDamage * autoLevel);
            }
        }

        autoClickRoutine = null;
    }
}
