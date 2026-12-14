using System.Collections;
using UnityEngine;

public class EmojiFeedback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClickerController clicker;
    [SerializeField] private Animator emojiAnimator;
    [SerializeField] private RectTransform shakeTarget;

    [Header("Animator Triggers")]
    [SerializeField] private string hitTrigger = "Hit";
    [SerializeField] private string spawnTrigger = "Spawn";

    [Header("Low HP Shake")]
    [SerializeField] private float lowHpThreshold = 0.2f;
    [SerializeField] private float shakeDuration = 0.14f;
    [SerializeField] private float shakeMagnitude = 12f;

    private Coroutine shakeRoutine;
    private Vector2 originalPosition;
    private bool hasSavedPosition;

    private void Awake()
    {
        if (shakeTarget != null)
        {
            originalPosition = shakeTarget.anchoredPosition;
            hasSavedPosition = true;
        }
    }

    private void OnEnable()
    {
        if (clicker != null)
        {
            clicker.OnEmojiHit += HandleEmojiHit;
            clicker.OnEmojiBroken += HandleEmojiBroken;
            clicker.OnHealthChanged += HandleHealthChanged;
        }
    }

    private void OnDisable()
    {
        if (clicker != null)
        {
            clicker.OnEmojiHit -= HandleEmojiHit;
            clicker.OnEmojiBroken -= HandleEmojiBroken;
            clicker.OnHealthChanged -= HandleHealthChanged;
        }

        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }

        if (shakeTarget != null && hasSavedPosition)
        {
            shakeTarget.anchoredPosition = originalPosition;
        }
    }

    private void HandleEmojiHit(int damage, bool isCrit)
    {
        if (emojiAnimator != null && !string.IsNullOrEmpty(hitTrigger))
        {
            emojiAnimator.SetTrigger(hitTrigger);
        }
    }

    private void HandleEmojiBroken()
    {
        if (emojiAnimator != null && !string.IsNullOrEmpty(spawnTrigger))
        {
            emojiAnimator.SetTrigger(spawnTrigger);
        }
    }

    private void HandleHealthChanged(int currentHp, int maxHp)
    {
        if (maxHp <= 0 || currentHp <= 0)
        {
            return;
        }

        float ratio = (float)currentHp / maxHp;
        if (ratio <= lowHpThreshold)
        {
            TriggerShake();
        }
    }

    private void TriggerShake()
    {
        if (shakeTarget == null)
        {
            return;
        }

        if (!hasSavedPosition)
        {
            originalPosition = shakeTarget.anchoredPosition;
            hasSavedPosition = true;
        }

        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
        }

        shakeRoutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            float strength = shakeMagnitude * (1f - elapsed / shakeDuration);
            Vector2 offset = Random.insideUnitCircle * strength;
            shakeTarget.anchoredPosition = originalPosition + offset;
            elapsed += Time.deltaTime;
            yield return null;
        }

        shakeTarget.anchoredPosition = originalPosition;
        shakeRoutine = null;
    }
}
