using UnityEngine;

public class FloatingLogSpawner : MonoBehaviour
{
    [SerializeField] private ClickerController clicker;
    [SerializeField] private FloatingText popupPrefab;
    [SerializeField] private RectTransform container;

    [SerializeField] private Vector2 baseOffset = new Vector2(0f, 110f);
    [SerializeField] private Vector2 spawnJitter = new Vector2(90f, 35f);

    private void OnEnable()
    {
        clicker.OnEmojiHit += HandleEmojiHit;
    }

    private void OnDisable()
    {
        clicker.OnEmojiHit -= HandleEmojiHit;
    }

    private void HandleEmojiHit(int damage, bool isCrit)
    {
        FloatingText popup = Instantiate(popupPrefab, container);
        Vector2 pos = baseOffset + new Vector2(
            Random.Range(-spawnJitter.x, spawnJitter.x),
            Random.Range(-spawnJitter.y, spawnJitter.y)
        );
        popup.Setup(damage, isCrit, pos);
    }
}
