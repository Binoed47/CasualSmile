using System;
using UnityEngine;

public class ShardManager : MonoBehaviour
{
    [SerializeField] private ClickerController clicker;
    [SerializeField] private float shardsPerClick = 0.5f;

    [SerializeField] private Sprite[] skinSprites;
    [SerializeField] private int[] skinCosts = { 0, 50, 150, 350, 750, 1500 };
    [SerializeField] private float[] skinCoinMultipliers = { 1f, 2f, 2.5f, 3f, 6f, 10f };

    public event Action<float> OnShardsChanged;
    public event Action OnShopUpdated;
    public event Action OnShopPurchased;

    public float Shards => shards;
    public int SelectedSkinIndex => selectedSkinIndex;

    public float CurrentCoinMultiplier =>
        skinCoinMultipliers[Mathf.Clamp(selectedSkinIndex, 0, skinCoinMultipliers.Length - 1)];

    public Sprite CurrentSkinSprite =>
        skinSprites[Mathf.Clamp(selectedSkinIndex, 0, skinSprites.Length - 1)];

    private float shards;
    private int selectedSkinIndex;
    private bool[] unlockedSkins;

    private void Awake()
    {
        unlockedSkins = new bool[skinSprites.Length];
        if (unlockedSkins.Length > 0)
            unlockedSkins[0] = true;
    }

    private void OnEnable()
    {
        clicker.OnEmojiHit += HandleEmojiHit;
    }

    private void OnDisable()
    {
        clicker.OnEmojiHit -= HandleEmojiHit;
    }

    private void Start()
    {
        OnShardsChanged?.Invoke(shards);
        OnShopUpdated?.Invoke();
    }

    public bool IsUnlocked(int index) => unlockedSkins[index];
    public int GetCost(int index) => skinCosts[index];
    public float GetMultiplier(int index) => skinCoinMultipliers[index];
    public Sprite GetSkinSprite(int index) => skinSprites[index];

    public void SelectOrBuySkin(int index)
    {
        if (unlockedSkins[index])
        {
            selectedSkinIndex = index;
            OnShopUpdated?.Invoke();
            return;
        }

        int cost = skinCosts[index];
        if (shards < cost) return;

        shards -= cost;
        unlockedSkins[index] = true;
        selectedSkinIndex = index;

        OnShardsChanged?.Invoke(shards);
        OnShopPurchased?.Invoke();
        OnShopUpdated?.Invoke();
    }

    private void HandleEmojiHit(int damage, bool isCrit)
    {
        shards += shardsPerClick;
        OnShardsChanged?.Invoke(shards);
        OnShopUpdated?.Invoke();
    }
}
