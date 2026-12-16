using TMPro;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private float floatSpeed = 90f;
    [SerializeField] private float duration = 0.75f;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color critColor = new Color(1f, 0.85f, 0.2f);

    private RectTransform rectTransform;
    private float elapsed;
    private Color baseColor;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void Setup(int damage, bool isCrit, Vector2 anchoredPos)
    {
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = anchoredPos;
        }

        if (label == null)
        {
            return;
        }

        label.text = isCrit ? $"CRIT -{damage}!" : $"-{damage}";
        baseColor = isCrit ? critColor : normalColor;
        label.color = baseColor;
        transform.localScale = isCrit ? Vector3.one * 1.25f : Vector3.one;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition += Vector2.up * (floatSpeed * Time.deltaTime);
        }

        if (label != null)
        {
            Color c = baseColor;
            c.a = Mathf.Clamp01(1f - elapsed / duration);
            label.color = c;
        }

        if (elapsed >= duration)
        {
            Destroy(gameObject);
        }
    }
}
