using System;
using UnityEngine;
using UnityEngine.UI;

public class ClickerController : MonoBehaviour
{
    [SerializeField] private Image emojiImage;
    [SerializeField] private Image crackImage;
    [SerializeField] private Button emojiButton;
    [SerializeField] private ShardManager shardManager;

    [SerializeField] private Sprite[] emojiSprites;
    [SerializeField] private Sprite[] crackSprites;

    [SerializeField] private int baseMaxHp = 100;
    [SerializeField] private int hpStepPerEmoji = 50;
    [SerializeField] private int tapDamage = 10;
    [SerializeField] private float critChance = 0.15f;
    [SerializeField] private float critMultiplier = 2f;
    [SerializeField] private int coinsPerHit = 1;
    [SerializeField] private int coinsPerBreak = 25;

    public event Action<int, int> OnHealthChanged;
    public event Action<int> OnBalanceChanged;
    public event Action<int, bool> OnEmojiHit;
    public event Action OnEmojiBroken;

    public int Balance => balance;

    private int currentEmojiIndex;
    private int maxHp;
    private int currentHp;
    private int balance;
    private float coinMultiplier = 1f;

    private void OnEnable()
    {
        emojiButton.onClick.AddListener(HandleEmojiClick);
    }

    private void OnDisable()
    {
        emojiButton.onClick.RemoveListener(HandleEmojiClick);
    }

    private void Start()
    {
        maxHp = baseMaxHp;
        currentHp = maxHp;

        if (emojiSprites.Length > 0)
            emojiImage.sprite = emojiSprites[0];

        crackImage.enabled = false;

        OnHealthChanged?.Invoke(currentHp, maxHp);
        OnBalanceChanged?.Invoke(balance);
    }

    private void HandleEmojiClick()
    {
        ApplyHit(tapDamage);
    }

    public bool TrySpendCoins(int amount)
    {
        if (amount < 0 || balance < amount)
            return false;

        balance -= amount;
        OnBalanceChanged?.Invoke(balance);
        return true;
    }

    public void AddTapDamage(int amount)
    {
        tapDamage += amount;
    }

    public void AddCoinMultiplier(float bonus)
    {
        coinMultiplier += bonus;
    }

    public void ApplyHit(int baseDamage)
    {
        int damage = CalculateDamage(baseDamage, out bool isCrit);
        currentHp = Mathf.Max(0, currentHp - damage);
        float totalMultiplier = coinMultiplier * shardManager.CurrentCoinMultiplier;
        balance += Mathf.RoundToInt(coinsPerHit * totalMultiplier);

        OnEmojiHit?.Invoke(damage, isCrit);

        if (currentHp <= 0)
        {
            balance += Mathf.RoundToInt(coinsPerBreak * totalMultiplier);
            OnBalanceChanged?.Invoke(balance);
            OnEmojiBroken?.Invoke();
            SpawnNextEmoji();
        }
        else
        {
            UpdateCrackOverlay();
            OnHealthChanged?.Invoke(currentHp, maxHp);
            OnBalanceChanged?.Invoke(balance);
        }
    }

    private int CalculateDamage(int baseDamage, out bool isCrit)
    {
        isCrit = UnityEngine.Random.value < critChance;
        return isCrit ? Mathf.RoundToInt(baseDamage * critMultiplier) : baseDamage;
    }

    private void UpdateCrackOverlay()
    {
        if (crackSprites.Length == 0 || currentHp >= maxHp)
        {
            crackImage.enabled = false;
            return;
        }

        float damageRatio = 1f - (float)currentHp / maxHp;
        int stageIndex = Mathf.Clamp(Mathf.FloorToInt(damageRatio * crackSprites.Length), 0, crackSprites.Length - 1);

        crackImage.sprite = crackSprites[stageIndex];
        crackImage.enabled = crackImage.sprite != null;
    }

    private void SpawnNextEmoji()
    {
        if (emojiSprites.Length > 0)
        {
            currentEmojiIndex = (currentEmojiIndex + 1) % emojiSprites.Length;
            emojiImage.sprite = emojiSprites[currentEmojiIndex];
        }

        maxHp += hpStepPerEmoji;
        currentHp = maxHp;

        UpdateCrackOverlay();
        OnHealthChanged?.Invoke(currentHp, maxHp);
    }
}
