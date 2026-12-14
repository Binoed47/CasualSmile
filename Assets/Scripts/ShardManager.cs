using System;
using UnityEngine;

public class ShardManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ShardSpawner spawner;

    [Header("Skins")]
    [SerializeField] private Sprite[] skinSprites;
    [SerializeField] private int[] skinCosts = { 0, 25, 60, 120, 250, 500 };

    public event Action<int> OnShardsChanged;
    public event Action OnShopUpdated;
    public event Action OnShopPurchased;

    public int Shards => shards;
    public int SelectedSkinIndex => selectedSkinIndex;

    public Sprite CurrentSkinSprite
    {
        get
        {
            if (skinSprites == null || skinSprites.Length == 0) return null;
            return skinSprites[Mathf.Clamp(selectedSkinIndex, 0, skinSprites.Length - 1)];
        }
    }

    private int shards;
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
        if (spawner != null)
        {
            spawner.OnShardsDropped += HandleShardsDropped;
        }
    }

    private void OnDisable()
    {
        if (spawner != null)
        {
            spawner.OnShardsDropped -= HandleShardsDropped;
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

    private void HandleShardsDropped(int amount)
    {
        if (amount <= 0) return;

        shards += amount;
        OnShardsChanged?.Invoke(shards);
        OnShopUpdated?.Invoke();
    }
}
