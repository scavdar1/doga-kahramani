using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 1. etkinliğin görev göstergesi: "Üreticileri bul ve rozete sürükle  3 / 11".
/// Göstergeyi ve geri bildirim kartını üstteki mavi şeritte, aktif rozetin olmadığı tarafa yerleştirir.
/// </summary>
public class Activity1HUD : MonoBehaviour
{
    public SequenceManager sequence;
    public RectTransform hud;
    public CanvasGroup hudGroup;
    public TMP_Text taskText;
    public TMP_Text countText;
    public Image progressFill;

    [Tooltip("Bu nesnelerden biri açıkken gösterge gizlenir (ör. giriş konuşması)")]
    public GameObject[] hideWhileActive;

    [Header("Yerleşim")]
    [Tooltip("Geri bildirim kartı da aynı boş alana yerleştirilir")]
    public RectTransform feedbackCard;
    [Tooltip("Şeridin ortasının, tuvalin üst kenarından uzaklığı")]
    public float bandCenterFromTop = 109f;
    public float hudMaxWidth = 700f;
    public float cardMaxWidth = 900f;
    public float zoneHalfWidth = 125f;
    public float sideMargin = 24f;
    [Tooltip("Geri bildirim kartı göstergenin altında bu kadar boşlukla durur")]
    public float cardGap = 12f;

    [Header("Rozet hâlesi")]
    [Tooltip("Aktif rozetin arkasında parlayan hâle (isteğe bağlı)")]
    public UnityEngine.UI.Image zoneHalo;
    public float haloSize = 290f;

    CreatureDropZone _zone;
    int _lastCount = -1, _lastRequired = -1;
    string _lastLang;
    float _shownFill;

    void Update()
    {
        var panel = sequence != null ? sequence.AktifPanel : null;
        var zone = panel != null && panel.activeInHierarchy ? panel.GetComponent<CreatureDropZone>() : null;
        if (hideWhileActive != null)
            foreach (var g in hideWhileActive)
                if (g != null && g.activeInHierarchy) { zone = null; break; }

        float targetAlpha = zone != null ? 1f : 0f;
        if (hudGroup != null)
        {
            hudGroup.alpha = Mathf.MoveTowards(hudGroup.alpha, targetAlpha, Time.unscaledDeltaTime * 5f);
            hudGroup.blocksRaycasts = false;
            hudGroup.interactable = false;
        }
        UpdateHalo(zone);
        if (zone == null) { _zone = null; return; }

        int count = sequence.AnlikSayi;
        int required = Mathf.Max(1, zone.Required);
        if (zone != _zone || count != _lastCount || required != _lastRequired || _lastLang != Loc.Current)
        {
            if (zone != _zone) _shownFill = 0f;
            _zone = zone;
            _lastCount = count;
            _lastRequired = required;
            _lastLang = Loc.Current;
            if (taskText) taskText.text = Loc.Text("a1.task." + zone.objectName);
            if (countText) countText.text = $"{Mathf.Min(count, required)} / {required}";
            Layout(zone);
        }

        if (progressFill)
        {
            float target = Mathf.Clamp01((float)count / required);
            _shownFill = Mathf.MoveTowards(_shownFill, target, Time.unscaledDeltaTime * 2f);
            if (progressFill.type == Image.Type.Filled)
                progressFill.fillAmount = _shownFill;
            else
            {
                // Köşeleri yuvarlak (sliced) çubuk: genişliği çapa ile ayarla
                var r = progressFill.rectTransform;
                r.anchorMin = Vector2.zero;
                r.anchorMax = new Vector2(_shownFill, 1f);
                r.offsetMin = r.offsetMax = Vector2.zero;
                progressFill.enabled = _shownFill > 0.02f;
            }
        }
    }

    void Layout(CreatureDropZone zone)
    {
        var parent = hud != null ? hud.parent as RectTransform : null;
        if (parent == null) return;
        Vector2 local = parent.InverseTransformPoint(zone.transform.position);
        float halfW = parent.rect.width * 0.5f;
        float zoneLeft = local.x - zoneHalfWidth, zoneRight = local.x + zoneHalfWidth;
        float leftSpace = zoneLeft - (-halfW);
        float rightSpace = halfW - zoneRight;
        bool useRight = rightSpace >= leftSpace;
        float spaceMin = useRight ? zoneRight : -halfW;
        float spaceMax = useRight ? halfW : zoneLeft;
        float centerX = (spaceMin + spaceMax) * 0.5f;
        float avail = (spaceMax - spaceMin) - sideMargin * 2f;
        float y = parent.rect.height * 0.5f - bandCenterFromTop;

        Place(hud, centerX, y, Mathf.Min(hudMaxWidth, avail));
        if (feedbackCard != null)
        {
            // Kart göstergenin hemen altında: ikisi de aynı anda okunabilir
            float cardY = y - hud.sizeDelta.y * 0.5f - cardGap - feedbackCard.sizeDelta.y * 0.5f;
            Place(feedbackCard, centerX, cardY, Mathf.Min(cardMaxWidth, avail));
        }
    }

    void UpdateHalo(CreatureDropZone zone)
    {
        if (zoneHalo == null) return;
        var c = zoneHalo.color;
        float targetA = zone != null ? (zone.IsHovered ? 0.95f : 0.45f + 0.2f * Mathf.Sin(Time.unscaledTime * 3f)) : 0f;
        c.a = Mathf.MoveTowards(c.a, targetA, Time.unscaledDeltaTime * 3f);
        zoneHalo.color = c;
        zoneHalo.raycastTarget = false;
        if (zone == null) return;
        var rtH = zoneHalo.rectTransform;
        var parent = rtH.parent as RectTransform;
        if (parent == null) return;
        Vector2 local = parent.InverseTransformPoint(zone.transform.position);
        rtH.anchorMin = rtH.anchorMax = new Vector2(0.5f, 0.5f);
        rtH.anchoredPosition = local;
        float s = haloSize * (zone.IsHovered ? 1.25f : 1f);
        rtH.sizeDelta = Vector2.MoveTowards(rtH.sizeDelta, new Vector2(s, s), Time.unscaledDeltaTime * 600f);
    }

    static void Place(RectTransform rt, float x, float y, float width)
    {
        if (rt == null) return;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(width, rt.sizeDelta.y);
    }
}
