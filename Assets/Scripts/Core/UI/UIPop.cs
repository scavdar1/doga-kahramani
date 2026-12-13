using System.Collections;
using UnityEngine;

/// <summary>Panel açıldığında hafif bir "büyüyerek belirme" animasyonu oynatır.</summary>
[DisallowMultipleComponent]
public class UIPop : MonoBehaviour
{
    public float duration = 0.22f;
    [Range(0.5f, 1f)] public float startScale = 0.85f;

    Vector3 _baseScale;
    bool _hasBase;
    CanvasGroup _group;

    void Awake() => CaptureBase();

    void CaptureBase()
    {
        if (_hasBase) return;
        _baseScale = transform.localScale;
        _hasBase = true;
        _group = GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        CaptureBase();
        StopAllCoroutines();
        StartCoroutine(Play());
    }

    void OnDisable()
    {
        if (_hasBase) transform.localScale = _baseScale;
        if (_group) _group.alpha = 1f;
    }

    IEnumerator Play()
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / duration);
            // easeOutBack
            const float c1 = 1.70158f, c3 = c1 + 1f;
            float e = 1f + c3 * Mathf.Pow(p - 1f, 3f) + c1 * Mathf.Pow(p - 1f, 2f);
            transform.localScale = _baseScale * Mathf.LerpUnclamped(startScale, 1f, e);
            if (_group) _group.alpha = Mathf.Clamp01(p * 2f);
            yield return null;
        }
        transform.localScale = _baseScale;
        if (_group) _group.alpha = 1f;
    }
}
