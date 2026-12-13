using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>5. etkinlik: besin piramidinin bir basamağı (bırakma bölgesi).</summary>
public class PyramidLevelZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    public string objectName;
    [Tooltip("Yerleşen canlılar arasındaki yatay boşluk")]
    public float itemSpacing = 125f;
    [Tooltip("Canlıların bölge merkezine göre dikey kayması")]
    public float itemYOffset = 0f;
    public Color highlight = new Color(1f, 1f, 1f, 0.35f);

    Activity5Manager activityManager;
    Image image;
    Color baseColor;

    void Awake()
    {
        image = GetComponent<Image>();
        if (image != null) baseColor = image.color;
    }

    void Start()
    {
        activityManager = FindFirstObjectByType<Activity5Manager>(FindObjectsInactive.Include);
    }

    static PyramidCreatureDrag Dragged(PointerEventData e) =>
        e != null && e.pointerDrag != null ? e.pointerDrag.GetComponent<PyramidCreatureDrag>() : null;

    public void OnPointerEnter(PointerEventData e)
    {
        var d = Dragged(e);
        if (image != null && d != null && d.IsDragging)
            image.color = new Color(Mathf.Max(baseColor.r, highlight.r), Mathf.Max(baseColor.g, highlight.g), Mathf.Max(baseColor.b, highlight.b), Mathf.Clamp01(baseColor.a + highlight.a));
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
        if (activityManager == null) activityManager = FindFirstObjectByType<Activity5Manager>(FindObjectsInactive.Include);

        if (dragged.targetID == objectName)
        {
            dragged.PlaceInto(transform);
            Arrange();
            if (activityManager != null) activityManager.ShowResult(dragged.creatureIndex, true);
        }
        else
        {
            dragged.result = "false";
            dragged.ReturnToStart();
            if (activityManager != null) activityManager.ShowResult(dragged.creatureIndex, false);
        }
    }

    /// <summary>Yerleşen canlıları basamağın ortasında yan yana dizer.</summary>
    public void Arrange()
    {
        var items = new List<PyramidCreatureDrag>();
        foreach (Transform c in transform)
        {
            var d = c.GetComponent<PyramidCreatureDrag>();
            if (d != null && d.matched) items.Add(d);
        }
        for (int i = 0; i < items.Count; i++)
        {
            float x = (i - (items.Count - 1) * 0.5f) * itemSpacing;
            items[i].MoveTo(new Vector3(x, itemYOffset, 0f));
        }
    }
}
