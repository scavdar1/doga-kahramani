using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>2. etkinlikte besin zincirine sürüklenen canlı.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class FoodChainDraggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    public string categoryID;
    [Tooltip("Doğru yerleşince gösterilecek mesaj (dil anahtarı veya metin)")]
    [TextArea] public string successMessage;
    [Tooltip("Yanlış yere bırakılınca gösterilecek mesaj (dil anahtarı veya metin)")]
    [TextArea] public string failureMessage;
    public float hoverScale = 1.08f;

    Vector3 initialPosition;
    Transform initialParent;
    int initialSibling;
    Vector3 initialScale;
    CanvasGroup canvasGroup;
    RectTransform rectTransform;
    Canvas mainCanvas;
    bool dragging;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
        mainCanvas = GetComponentInParent<Canvas>();
        initialPosition = transform.position;
        initialParent = transform.parent;
        initialSibling = transform.GetSiblingIndex();
        initialScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (!dragging && !e.dragging) transform.localScale = initialScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData e)
    {
        if (!dragging) transform.localScale = initialScale;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        dragging = true;
        var game = GetComponentInParent<FoodChainGame>();
        if (game != null) game.ClosePanels();
        transform.SetParent(mainCanvas.transform);
        transform.SetAsLastSibling();
        transform.localScale = initialScale;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.9f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)mainCanvas.transform, eventData.position,
                eventData.pressEventCamera, out Vector3 worldPoint))
            rectTransform.position = worldPoint;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        dragging = false;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
        if (transform.parent == mainCanvas.transform) ReturnToStart();
    }

    /// <summary>Doğru basamağa yerleştirir ve bir daha sürüklenemez yapar.</summary>
    public void PlaceInto(Transform slot)
    {
        transform.SetParent(slot);
        transform.localPosition = Vector3.zero;
        transform.localScale = initialScale;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = false;
        dragging = false;
        enabled = false;
    }

    public void ReturnToStart()
    {
        transform.SetParent(initialParent);
        transform.SetSiblingIndex(Mathf.Min(initialSibling, initialParent.childCount - 1));
        transform.position = initialPosition;
        transform.localScale = initialScale;
    }
}
