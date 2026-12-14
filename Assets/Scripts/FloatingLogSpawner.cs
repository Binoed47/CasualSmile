using UnityEngine;

public class FloatingLogSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClickerController clicker;
    [SerializeField] private FloatingText popupPrefab;
    [SerializeField] private RectTransform container;

    [Header("Position")]
    [SerializeField] private Vector2 baseOffset = new Vector2(0f, 110f);
    [SerializeField] private Vector2 spawnJitter = new Vector2(90f, 35f);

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

    private void HandleEmojiHit(int damage, bool isCrit)
    {
        if (popupPrefab == null || container == null)
        {
            return;
        }

        FloatingText popup = Instantiate(popupPrefab, container);
        RectTransform rt = popup.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchoredPosition = baseOffset + new Vector2(
                Random.Range(-spawnJitter.x, spawnJitter.x),
                Random.Range(-spawnJitter.y, spawnJitter.y)
            );
        }

        popup.Setup(damage, isCrit);
    }
}
