using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>5. etkinlik: piramide sürüklenen canlı.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class PyramidCreatureDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    public int creatureIndex;
    public string targetID;
    public bool matched = false;
    public string result;

    [Header("Görünüm")]
    public float hoverScale = 1.1f;
    public float dragScale = 1.2f;
    [Tooltip("Piramide yerleşince alacağı boyut (1 = aynı).")]
    public float placedScale = 0.9f;

    RectTransform rectTransform;
    CanvasGroup canvasGroup;
    Canvas mainCanvas;
    Transform startParent;
    int startSibling;
    Vector2 startAnchored;
    Vector3 baseScale;
    bool dragging;
    Coroutine move;

    public bool IsDragging => dragging;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        mainCanvas = GetComponentInParent<Canvas>();
        if (mainCanvas != null) mainCanvas = mainCanvas.rootCanvas;
        startParent = transform.parent;
        startSibling = transform.GetSiblingIndex();
        startAnchored = rectTransform.anchoredPosition;
        baseScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (!matched && !dragging) transform.localScale = baseScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData e)
    {
        if (!matched && !dragging) transform.localScale = baseScale;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (matched || mainCanvas == null) { eventData.pointerDrag = null; return; }
        dragging = true;
        if (move != null) { StopCoroutine(move); move = null; }
        transform.SetParent(mainCanvas.transform, true);
        transform.SetAsLastSibling();
        transform.localScale = baseScale * dragScale;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.9f;
        Follow(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragging) Follow(eventData);
    }

    void Follow(PointerEventData e)
    {
        var canvasRect = (RectTransform)mainCanvas.transform;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasRect, e.position, e.pressEventCamera, out var world))
            transform.position = world;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        dragging = false;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
        if (!matched) ReturnToStart();
    }

    public void ReturnToStart()
    {
        dragging = false;
        matched = false;
        transform.SetParent(startParent, false);
        transform.SetSiblingIndex(Mathf.Min(startSibling, startParent.childCount - 1));
        transform.localRotation = Quaternion.identity;
        rectTransform.anchoredPosition = startAnchored;
        transform.localScale = baseScale;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
    }

    /// <summary>Doğru bölgeye bırakıldı: bölgeye taşı, bir daha sürüklenmesin.</summary>
    public void PlaceInto(Transform zone)
    {
        matched = true;
        result = "true";
        dragging = false;
        transform.SetParent(zone, true);
        transform.rotation = zone.root.rotation;   // eğik bölgede de dik dursun
        transform.localScale = baseScale * placedScale;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
    }

    public void MoveTo(Vector3 localPos)
    {
        if (move != null) StopCoroutine(move);
        if (isActiveAndEnabled) move = StartCoroutine(MoveRoutine(localPos));
        else transform.localPosition = localPos;
    }

    IEnumerator MoveRoutine(Vector3 target)
    {
        Vector3 from = transform.localPosition;
        for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / 0.18f)
        {
            transform.localPosition = Vector3.Lerp(from, target, 1f - (1f - t) * (1f - t));
            yield return null;
        }
        transform.localPosition = target;
        move = null;
    }
}
