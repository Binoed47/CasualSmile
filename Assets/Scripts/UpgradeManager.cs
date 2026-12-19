using System;
using System.Collections;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private ClickerController clicker;

    [Header("Tap Power")]
    [SerializeField] private int tapUpgradeBaseCost = 10;
    [SerializeField] private float tapCostMultiplier = 1.35f;
    [SerializeField] private int tapDamageBonus = 5;

    [Header("Coin Boost")]
    [SerializeField] private int coinUpgradeBaseCost = 25;
    [SerializeField] private float coinCostMultiplier = 1.45f;
    [SerializeField] private float coinMultiplierBonus = 0.25f;

    [Header("Auto-Clicker")]
    [SerializeField] private int autoUpgradeBaseCost = 70;
    [SerializeField] private float autoCostMultiplier = 1.55f;
    [SerializeField] private int autoBaseDamage = 8;
    [SerializeField] private float autoBaseInterval = 1f;
    [SerializeField] private float autoMinInterval = 0.25f;
    [SerializeField] private float autoIntervalStep = 0.1f;

    public event Action<int, int, bool> OnTapUpgradeChanged;
    public event Action<int, int, bool> OnCoinUpgradeChanged;
    public event Action<int, int, bool> OnAutoUpgradeChanged;
    public event Action OnUpgradePurchased;

    private int tapLevel;
    private int tapCost;
    private int coinLevel;
    private int coinCost;
    private int autoLevel;
    private int autoCost;
    private Coroutine autoClickRoutine;

    private void Awake()
    {
        tapCost = tapUpgradeBaseCost;
        coinCost = coinUpgradeBaseCost;
        autoCost = autoUpgradeBaseCost;
    }

    private void OnEnable()
    {
        clicker.OnBalanceChanged += NotifyAll;
    }

    private void OnDisable()
    {
        clicker.OnBalanceChanged -= NotifyAll;

        if (autoClickRoutine != null)
        {
            StopCoroutine(autoClickRoutine);
            autoClickRoutine = null;
        }
    }

    private void Start()
    {
        NotifyAll(clicker.Balance);
    }

    public void BuyTapUpgrade()
    {
        if (!clicker.TrySpendCoins(tapCost)) return;

        tapLevel++;
        clicker.AddTapDamage(tapDamageBonus);
        tapCost = Mathf.CeilToInt(tapCost * tapCostMultiplier);

        OnUpgradePurchased?.Invoke();
        NotifyAll(clicker.Balance);
    }

    public void BuyCoinUpgrade()
    {
        if (!clicker.TrySpendCoins(coinCost)) return;

        coinLevel++;
        clicker.AddCoinMultiplier(coinMultiplierBonus);
        coinCost = Mathf.CeilToInt(coinCost * coinCostMultiplier);

        OnUpgradePurchased?.Invoke();
        NotifyAll(clicker.Balance);
    }

    public void BuyAutoUpgrade()
    {
        if (!clicker.TrySpendCoins(autoCost)) return;

        autoLevel++;
        autoCost = Mathf.CeilToInt(autoCost * autoCostMultiplier);

        if (autoClickRoutine == null)
            autoClickRoutine = StartCoroutine(AutoClickLoop());

        OnUpgradePurchased?.Invoke();
        NotifyAll(clicker.Balance);
    }

    private void NotifyAll(int balance)
    {
        OnTapUpgradeChanged?.Invoke(tapLevel, tapCost, balance >= tapCost);
        OnCoinUpgradeChanged?.Invoke(coinLevel, coinCost, balance >= coinCost);
        OnAutoUpgradeChanged?.Invoke(autoLevel, autoCost, balance >= autoCost);
    }

    private IEnumerator AutoClickLoop()
    {
        float lastInterval = -1f;
        WaitForSeconds wait = null;

        while (autoLevel > 0)
        {
            float interval = Mathf.Max(autoMinInterval, autoBaseInterval - (autoLevel - 1) * autoIntervalStep);
            if (!Mathf.Approximately(interval, lastInterval))
            {
                lastInterval = interval;
                wait = new WaitForSeconds(interval);
            }

            yield return wait;
            clicker.ApplyHit(autoBaseDamage * autoLevel);
        }

        autoClickRoutine = null;
    }
}
