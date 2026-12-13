using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>6. etkinlik: piramide sürüklenen nüfus kartı.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class PopulationCardDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    public string targetID;
    public bool matched = false;
    public float hoverScale = 1.1f;
    public float dragScale = 1.2f;

    RectTransform rectTransform;
    CanvasGroup canvasGroup;
    Canvas mainCanvas;
    Transform startParent;
    int startSibling;
    Vector3 startLocalPos;
    Vector3 baseScale;
    bool dragging;

    public bool IsDragging => dragging;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        mainCanvas = GetComponentInParent<Canvas>();
        if (mainCanvas != null) mainCanvas = mainCanvas.rootCanvas;
        startParent = transform.parent;
        startSibling = transform.GetSiblingIndex();
        startLocalPos = transform.localPosition;
        baseScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData e) { if (!matched && !dragging) transform.localScale = baseScale * hoverScale; }
    public void OnPointerExit(PointerEventData e) { if (!matched && !dragging) transform.localScale = baseScale; }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (matched || mainCanvas == null) { eventData.pointerDrag = null; return; }
        dragging = true;
        transform.localScale = baseScale * dragScale;
        transform.SetParent(mainCanvas.transform, true);
        transform.SetAsLastSibling();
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
        transform.localPosition = startLocalPos;
        transform.localScale = baseScale;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
    }

    /// <summary>Doğru yuvaya yerleştir; bir daha sürüklenmez.</summary>
    public void PlaceInto(Transform slot)
    {
        matched = true;
        dragging = false;
        transform.SetParent(slot, true);
        transform.localPosition = Vector3.zero;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
        // Dünya boyutunu başlangıçtaki boyuta eşitle
        var parentScale = slot.lossyScale;
        var startWorld = startParent != null ? Vector3.Scale(startParent.lossyScale, baseScale) : baseScale;
        transform.localScale = new Vector3(
            parentScale.x != 0 ? startWorld.x / parentScale.x : 1f,
            parentScale.y != 0 ? startWorld.y / parentScale.y : 1f,
            parentScale.z != 0 ? startWorld.z / parentScale.z : 1f);
    }
}
