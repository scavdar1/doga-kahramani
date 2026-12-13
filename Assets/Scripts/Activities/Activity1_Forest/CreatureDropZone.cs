using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>1. etkinlikteki kategori rozetleri (Üreticiler, Otçullar, ...). Canlılar buraya bırakılır.</summary>
public class CreatureDropZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Tooltip("Bu kategoride bulunması gereken toplam canlı sayısı")]
    public int buHücreIcinToplamEslesme = 3;
    [Tooltip("Kategori kimliği; canlıların targetObject değeriyle aynı olmalı")]
    public string objectName = "";

    [Header("İpucu")]
    [Tooltip("Aktif rozet hafifçe nabız gibi atar")]
    public bool pulse = true;

    Vector3 baseScale;
    bool hasBase;
    float hoverAmount;
    SequenceManager sequence;
    FeedbackManager feedback;

    public int Required => buHücreIcinToplamEslesme;
    /// <summary>Bir canlı sürüklenirken imleç rozetin üzerinde mi?</summary>
    public bool IsHovered { get; private set; }

    void Awake()
    {
        baseScale = transform.localScale;
        hasBase = true;
    }

    void Update()
    {
        if (!hasBase) return;
        hoverAmount = Mathf.MoveTowards(hoverAmount, IsHovered ? 1f : 0f, Time.unscaledDeltaTime * 6f);
        float wave = pulse ? 0.045f * Mathf.Sin(Time.unscaledTime * 4f) : 0f;
        transform.localScale = baseScale * (1f + wave * (1f - hoverAmount) + 0.18f * hoverAmount);
    }

    void OnDisable()
    {
        IsHovered = false;
        hoverAmount = 0f;
        if (hasBase) transform.localScale = baseScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        IsHovered = eventData.dragging && eventData.pointerDrag != null && eventData.pointerDrag.GetComponent<CreatureDrag>() != null;
    }

    public void OnPointerExit(PointerEventData eventData) => IsHovered = false;

    public void OnDrop(PointerEventData eventData)
    {
        IsHovered = false;
        if (eventData.pointerDrag == null) return;
        var dragged = eventData.pointerDrag.GetComponent<CreatureDrag>();
        if (dragged == null || dragged.matched) return;

        if (sequence == null) sequence = FindFirstObjectByType<SequenceManager>();
        if (feedback == null) feedback = FindFirstObjectByType<FeedbackManager>();

        if (dragged.targetObject == objectName)
        {
            dragged.MarkMatched(transform);
            if (feedback != null) feedback.FeedbackGoster(dragged.dogruMesaj, true);
            if (sequence != null) sequence.EslesmeOldu(buHücreIcinToplamEslesme);   // sadece doğruysa sayılır
        }
        else
        {
            dragged.result = "false";
            dragged.basaDon();
            if (feedback != null) feedback.FeedbackGoster(dragged.yanlisMesaj, false);
        }
    }
}
