using UnityEngine;

public class AutoClickerVisual : MonoBehaviour
{
    [SerializeField] private ClickerController clicker;
    [SerializeField] private UpgradeManager upgrades;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float impulseForce = 4f;

    private bool isUnlocked;

    private void OnEnable()
    {
        upgrades.OnAutoUpgradeChanged += HandleAutoChanged;
        clicker.OnEmojiHit += HandleHit;
    }

    private void OnDisable()
    {
        upgrades.OnAutoUpgradeChanged -= HandleAutoChanged;
        clicker.OnEmojiHit -= HandleHit;
    }

    private void HandleAutoChanged(int level, int cost, bool canAfford)
    {
        isUnlocked = level > 0;
        spriteRenderer.enabled = isUnlocked;
    }

    private void HandleHit(int damage, bool isCrit)
    {
        if (!isUnlocked) return;

        Vector2 nudge = Vector2.down * impulseForce + Random.insideUnitCircle * 1.5f;
        rb.AddForce(nudge, ForceMode2D.Impulse);
    }
}
