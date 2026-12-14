using UnityEngine;

public class AutoClickerVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClickerController clicker;
    [SerializeField] private UpgradeManager upgrades;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Bounce")]
    [SerializeField] private float impulseForce = 4f;

    private bool isUnlocked;

    private void OnEnable()
    {
        if (upgrades != null)
        {
            upgrades.OnAutoUpgradeChanged += HandleAutoChanged;
        }

        if (clicker != null)
        {
            clicker.OnEmojiHit += HandleHit;
        }
    }

    private void OnDisable()
    {
        if (upgrades != null)
        {
            upgrades.OnAutoUpgradeChanged -= HandleAutoChanged;
        }

        if (clicker != null)
        {
            clicker.OnEmojiHit -= HandleHit;
        }
    }

    private void HandleAutoChanged(int level, int cost, bool canAfford)
    {
        isUnlocked = level > 0;
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = isUnlocked;
        }
    }

    private void HandleHit(int damage, bool isCrit)
    {
        if (!isUnlocked || rb == null)
        {
            return;
        }

        Vector2 nudge = Vector2.down * impulseForce + Random.insideUnitCircle * 1.5f;
        rb.AddForce(nudge, ForceMode2D.Impulse);
    }
}
