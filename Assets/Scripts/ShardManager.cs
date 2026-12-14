using System;
using UnityEngine;

public class ShardManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClickerController clicker;

    [Header("Earning")]
    [SerializeField] private float shardsPerClick = 0.5f;

    [Header("Skins")]
    [SerializeField] private Sprite[] skinSprites;
    [SerializeField] private int[] skinCosts = { 0, 50, 150, 350, 750, 1500 };
    [SerializeField] private float[] skinCoinMultipliers = { 1f, 2f, 2.5f, 3f, 6f, 10f };

    public event Action<float> OnShardsChanged;
    public event Action OnShopUpdated;
    public event Action OnShopPurchased;

    public float Shards => shards;
    public int SelectedSkinIndex => selectedSkinIndex;

    public float CurrentCoinMultiplier
    {
        get
        {
            if (skinCoinMultipliers == null || skinCoinMultipliers.Length == 0) return 1f;
            return skinCoinMultipliers[Mathf.Clamp(selectedSkinIndex, 0, skinCoinMultipliers.Length - 1)];
        }
    }

    public Sprite CurrentSkinSprite
    {
        get
        {
            if (skinSprites == null || skinSprites.Length == 0) return null;
            return skinSprites[Mathf.Clamp(selectedSkinIndex, 0, skinSprites.Length - 1)];
        }
    }

    private float shards;
    private int selectedSkinIndex;
    private bool[] unlockedSkins;

    private void Awake()
    {
        int count = skinSprites != null && skinSprites.Length > 0 ? skinSprites.Length : skinCosts.Length;
        unlockedSkins = new bool[count];
        if (count > 0)
        {
            unlockedSkins[0] = true;
        }
    }

    private void OnEnable()
    {
        if (clicker != null)
        {
            clicker.OnEmojiHit += HandleEmojiHit;
        }
    }

    private void OnDisable()
    {
        if (clicker != null)
        {
            clicker.OnEmojiHit -= HandleEmojiHit;
        }
    }

    private void Start()
    {
        OnShardsChanged?.Invoke(shards);
        OnShopUpdated?.Invoke();
    }

    public int GetSkinCount()
    {
        return unlockedSkins != null ? unlockedSkins.Length : 0;
    }

    public bool IsUnlocked(int index)
    {
        return unlockedSkins != null && index >= 0 && index < unlockedSkins.Length && unlockedSkins[index];
    }

    public int GetCost(int index)
    {
        if (skinCosts == null || index < 0 || index >= skinCosts.Length) return 0;
        return skinCosts[index];
    }

    public float GetMultiplier(int index)
    {
        if (skinCoinMultipliers == null || index < 0 || index >= skinCoinMultipliers.Length) return 1f;
        return skinCoinMultipliers[index];
    }

    public Sprite GetSkinSprite(int index)
    {
        if (skinSprites == null || index < 0 || index >= skinSprites.Length) return null;
        return skinSprites[index];
    }

    public void SelectOrBuySkin(int index)
    {
        if (unlockedSkins == null || index < 0 || index >= unlockedSkins.Length)
        {
            return;
        }

        if (unlockedSkins[index])
        {
            selectedSkinIndex = index;
            OnShopUpdated?.Invoke();
            return;
        }

        int cost = GetCost(index);
        if (shards < cost)
        {
            return;
        }

        shards -= cost;
        unlockedSkins[index] = true;
        selectedSkinIndex = index;

        OnShardsChanged?.Invoke(shards);
        OnShopPurchased?.Invoke();
        OnShopUpdated?.Invoke();
    }

    private void HandleEmojiHit(int damage, bool isCrit)
    {
        if (shardsPerClick <= 0f) return;

        shards += shardsPerClick;
        OnShardsChanged?.Invoke(shards);
        OnShopUpdated?.Invoke();
    }
}
