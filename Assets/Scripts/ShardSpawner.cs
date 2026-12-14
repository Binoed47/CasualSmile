using System;
using UnityEngine;

public class ShardSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClickerController clicker;
    [SerializeField] private ShardManager shardManager;
    [SerializeField] private Shard shardPrefab;
    [SerializeField] private Transform spawnOrigin;

    [Header("Burst Settings")]
    [SerializeField] private int hitShardCount = 2;
    [SerializeField] private int breakShardCount = 10;
    [SerializeField] private float minForce = 3f;
    [SerializeField] private float maxForce = 7f;
    [SerializeField] private float maxTorque = 6f;

    public event Action<int> OnShardsDropped;

    private void OnEnable()
    {
        if (clicker != null)
        {
            clicker.OnEmojiHit += HandleEmojiHit;
            clicker.OnEmojiBroken += HandleEmojiBroken;
        }
    }

    private void OnDisable()
    {
        if (clicker != null)
        {
            clicker.OnEmojiHit -= HandleEmojiHit;
            clicker.OnEmojiBroken -= HandleEmojiBroken;
        }
    }

    private void HandleEmojiHit(int damage, bool isCrit)
    {
        int count = isCrit ? hitShardCount * 2 : hitShardCount;
        SpawnBurst(count);
    }

    private void HandleEmojiBroken()
    {
        SpawnBurst(breakShardCount);
    }

    private void SpawnBurst(int count)
    {
        if (shardPrefab == null)
        {
            return;
        }

        Sprite skin = shardManager != null ? shardManager.CurrentSkinSprite : null;
        Vector3 origin = spawnOrigin != null ? spawnOrigin.position : Vector3.zero;

        for (int i = 0; i < count; i++)
        {
            Shard shard = Instantiate(shardPrefab, origin, Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f)));
            shard.SetSprite(skin);

            float angle = UnityEngine.Random.Range(25f, 155f) * Mathf.Deg2Rad;
            float speed = UnityEngine.Random.Range(minForce, maxForce);
            Vector2 force = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
            float torque = UnityEngine.Random.Range(-maxTorque, maxTorque);
            shard.Launch(force, torque);
        }

        OnShardsDropped?.Invoke(count);
    }
}
