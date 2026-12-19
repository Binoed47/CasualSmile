using UnityEngine;

public class ShardSpawner : MonoBehaviour
{
    [SerializeField] private ClickerController clicker;
    [SerializeField] private ShardManager shardManager;
    [SerializeField] private Shard shardPrefab;
    [SerializeField] private Transform spawnOrigin;

    [SerializeField] private int hitShardCount = 2;
    [SerializeField] private int breakShardCount = 10;
    [SerializeField] private float minForce = 3f;
    [SerializeField] private float maxForce = 7f;
    [SerializeField] private float maxTorque = 6f;

    private void OnEnable()
    {
        clicker.OnEmojiHit += HandleEmojiHit;
        clicker.OnEmojiBroken += HandleEmojiBroken;
    }

    private void OnDisable()
    {
        clicker.OnEmojiHit -= HandleEmojiHit;
        clicker.OnEmojiBroken -= HandleEmojiBroken;
    }

    private void HandleEmojiHit(int damage, bool isCrit)
    {
        SpawnBurst(isCrit ? hitShardCount * 2 : hitShardCount);
    }

    private void HandleEmojiBroken()
    {
        SpawnBurst(breakShardCount);
    }

    private void SpawnBurst(int count)
    {
        Sprite skin = shardManager.CurrentSkinSprite;
        Vector3 origin = spawnOrigin.position;

        for (int i = 0; i < count; i++)
        {
            Shard shard = Instantiate(shardPrefab, origin, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
            shard.SetSprite(skin);

            float angle = Random.Range(25f, 155f) * Mathf.Deg2Rad;
            float speed = Random.Range(minForce, maxForce);
            Vector2 force = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
            shard.Launch(force, Random.Range(-maxTorque, maxTorque));
        }
    }
}
