using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>6. etkinlik: piramitteki nüfus yuvası.</summary>
public class PopulationSlot : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    public string objectName;
    public Color highlight = new Color(1f, 1f, 1f, 0.9f);

    Activity6Manager manager;
    Image image;
    Color baseColor;

    void Awake()
    {
        image = GetComponent<Image>();
        if (image != null) baseColor = image.color;
    }

    Activity6Manager Manager()
    {
        if (manager == null) manager = Activity6Manager.instance != null ? Activity6Manager.instance : FindFirstObjectByType<Activity6Manager>(FindObjectsInactive.Include);
        return manager;
    }

    static PopulationCardDrag Dragged(PointerEventData e) =>
        e != null && e.pointerDrag != null ? e.pointerDrag.GetComponent<PopulationCardDrag>() : null;

    public void OnPointerEnter(PointerEventData e)
    {
        var d = Dragged(e);
        if (image != null && d != null && d.IsDragging) image.color = highlight;
    }

    public void OnPointerExit(PointerEventData e)
    {
        if (image != null) image.color = baseColor;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (image != null) image.color = baseColor;
        var dragged = Dragged(eventData);
        if (dragged == null || dragged.matched || !dragged.IsDragging) return;

        // Yuva doluysa ikinci kartı kabul etme
        if (GetComponentInChildren<PopulationCardDrag>() != null) { dragged.ReturnToStart(); return; }

        bool ok = dragged.targetID == objectName;
        if (ok) dragged.PlaceInto(transform);
        else dragged.ReturnToStart();

        var m = Manager();
        if (m != null) m.ShowResult(ok);
        else Debug.LogError("[PopulationSlot] Sahnede Activity6Manager bulunamadı.");
    }
}
