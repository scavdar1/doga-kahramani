using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 1. etkinlikte sürüklenen canlılar. Doğru kategoriye bırakılınca rozete doğru uçarak kaybolur
/// ve bir daha sürüklenemez (eskiden aynı canlı tekrar sürüklenip iki kez sayılabiliyordu).
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class CreatureDrag : MonoBehaviour, IDragHandler, IEndDragHandler, IBeginDragHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Geri Bildirim (dil anahtarı veya düz metin)")]
    [TextArea(3, 10)] public string dogruMesaj;
    [TextArea(3, 10)] public string yanlisMesaj;

    public RectTransform rt;
    public bool matched = false;
    [Tooltip("Doğru bırakma alanının objectName değeri (producer, herbivores, ...)")]
    public string targetObject = "";
    public string result = "eslesmedi";

    [Header("Scale Settings")]
    [Tooltip("autoDragScale kapalıysa sürüklerken kullanılacak ölçek çarpanı")]
    public float dragScale = 0.5f;
    [Tooltip("Açıkken sürüklenen nesne en fazla dragMaxSize piksel olacak şekilde küçültülür")]
    public bool autoDragScale = true;
    public float dragMaxSize = 320f;
    [Tooltip("Fare üzerine gelince büyüme oranı")]
    public float hoverScale = 1.06f;

    [Header("Görsel")]
    [Tooltip("Canlının altındaki zemin gölgesi (isteğe bağlı)")]
    public GameObject zeminGolgesi;

    Canvas canvas;
    CanvasGroup cg;
    Vector2 startPostion;
    Vector3 originalScale;
    Transform startParent;
    int startSibling;
    bool dragging;
    bool initialized;

    void Awake() => Init();

    void Init()
    {
        if (initialized) return;
        initialized = true;
        rt = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        cg = GetComponent<CanvasGroup>();
        originalScale = transform.localScale;
        startPostion = rt.anchoredPosition;
        startParent = transform.parent;
        startSibling = transform.GetSiblingIndex();
    }

    float EffectiveDragScale()
    {
        if (!autoDragScale) return dragScale;
        var size = rt.rect.size;
        float visual = Mathf.Max(size.x * Mathf.Abs(originalScale.x), size.y * Mathf.Abs(originalScale.y));
        if (visual <= 1f) return 1f;
        return Mathf.Clamp(dragMaxSize / visual, 0.2f, 1f);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Init();
        if (matched || dragging || eventData.dragging) return;
        transform.localScale = originalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (matched || dragging) return;
        transform.localScale = originalScale;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Init();
        if (matched) return;
        dragging = true;
        cg.blocksRaycasts = false;               // altındaki bırakma alanı algılansın
        transform.SetAsLastSibling();            // sürüklenen canlı her şeyin önünde görünsün
        transform.localScale = originalScale * EffectiveDragScale();
        if (zeminGolgesi) zeminGolgesi.SetActive(false);

        // Küçülen büyük nesneler (ağaçlar) imlecin altında kalsın
        var parentRect = rt.parent as RectTransform;
        if (parentRect != null && rt.anchorMin == rt.anchorMax &&
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, eventData.position, eventData.pressEventCamera, out var local))
        {
            Vector2 anchorRef = Vector2.Scale(parentRect.rect.size, rt.anchorMin - parentRect.pivot);
            rt.anchoredPosition = local - anchorRef;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        float scale = canvas != null ? canvas.scaleFactor : 1f;
        rt.anchoredPosition += eventData.delta / scale;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging) return;                   // doğru eşleşmede MarkMatched zaten bitirdi
        dragging = false;
        cg.blocksRaycasts = true;
        transform.localScale = originalScale;
        if (!matched) basaDon();
    }

    /// <summary>Canlıyı başladığı yere ve katmana geri götürür.</summary>
    public void basaDon()
    {
        Init();
        if (matched) return;
        if (transform.parent != startParent) transform.SetParent(startParent, false);
        rt.anchoredPosition = startPostion;
        transform.localScale = originalScale;
        transform.SetSiblingIndex(Mathf.Min(startSibling, transform.parent.childCount - 1));
        if (zeminGolgesi) zeminGolgesi.SetActive(true);
    }

    /// <summary>Doğru bırakıldı: rozete doğru küçülerek uçar ve gizlenir.</summary>
    public void MarkMatched(Transform zone)
    {
        Init();
        matched = true;
        result = "true";
        dragging = false;
        cg.blocksRaycasts = false;
        if (zeminGolgesi) zeminGolgesi.SetActive(false);
        StartCoroutine(FlyInto(zone));
    }

    IEnumerator FlyInto(Transform zone)
    {
        Vector3 from = transform.position;
        Vector3 to = zone != null ? zone.position : from;
        Vector3 s0 = transform.localScale;
        float t = 0f, duration = 0.3f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / duration);
            transform.position = Vector3.Lerp(from, to, p);
            transform.localScale = Vector3.Lerp(s0, s0 * 0.15f, p);
            cg.alpha = 1f - p;
            yield return null;
        }
        // Yerinde gizlenir (katman sırası bozulmasın diye ebeveyn değiştirilmez)
        transform.localScale = originalScale;
        rt.anchoredPosition = startPostion;
        cg.alpha = 1f;
        enabled = false;
        gameObject.SetActive(false);
    }
}
