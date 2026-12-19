using System.Collections;
using UnityEngine;

public class EmojiFeedback : MonoBehaviour
{
    [SerializeField] private ClickerController clicker;
    [SerializeField] private Animator emojiAnimator;
    [SerializeField] private RectTransform shakeTarget;

    [SerializeField] private string hitTrigger = "Hit";
    [SerializeField] private string spawnTrigger = "Spawn";

    [SerializeField] private float lowHpThreshold = 0.2f;
    [SerializeField] private float shakeDuration = 0.14f;
    [SerializeField] private float shakeMagnitude = 12f;

    private Coroutine shakeRoutine;
    private Vector2 originalPosition;

    private void Awake()
    {
        originalPosition = shakeTarget.anchoredPosition;
    }

    private void OnEnable()
    {
        clicker.OnEmojiHit += HandleEmojiHit;
        clicker.OnEmojiBroken += HandleEmojiBroken;
        clicker.OnHealthChanged += HandleHealthChanged;
    }

    private void OnDisable()
    {
        clicker.OnEmojiHit -= HandleEmojiHit;
        clicker.OnEmojiBroken -= HandleEmojiBroken;
        clicker.OnHealthChanged -= HandleHealthChanged;

        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }

        shakeTarget.anchoredPosition = originalPosition;
    }

    private void HandleEmojiHit(int damage, bool isCrit)
    {
        emojiAnimator.SetTrigger(hitTrigger);
    }

    private void HandleEmojiBroken()
    {
        emojiAnimator.SetTrigger(spawnTrigger);
    }

    private void HandleHealthChanged(int currentHp, int maxHp)
    {
        if (currentHp <= 0 || maxHp <= 0) return;

        if ((float)currentHp / maxHp <= lowHpThreshold)
        {
            if (shakeRoutine != null)
                StopCoroutine(shakeRoutine);

            shakeRoutine = StartCoroutine(ShakeRoutine());
        }
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            float strength = shakeMagnitude * (1f - elapsed / shakeDuration);
            shakeTarget.anchoredPosition = originalPosition + Random.insideUnitCircle * strength;
            elapsed += Time.deltaTime;
            yield return null;
        }

        shakeTarget.anchoredPosition = originalPosition;
        shakeRoutine = null;
    }
}
