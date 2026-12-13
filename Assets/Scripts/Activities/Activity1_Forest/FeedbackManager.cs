using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>1. etkinlikte canlı bırakılınca çıkan doğru/yanlış geri bildirim kartı.</summary>
public class FeedbackManager : MonoBehaviour
{
    public GameObject feedbackPaneli;
    public TextMeshProUGUI mesajText;

    [Header("Görsel Ayarları")]
    public Image feedbackResmi;
    public Sprite dogruSprite;
    public Sprite yanlisSprite;

    [Header("Stil")]
    [Tooltip("Kartın renkli çerçevesi (isteğe bağlı)")]
    public Graphic vurguCercevesi;
    public Color dogruRenk = new Color(0.18f, 0.62f, 0.34f);
    public Color yanlisRenk = new Color(0.88f, 0.34f, 0.23f);

    [Header("Otomatik kapanma (saniye, 0 = kapanmaz)")]
    public float dogruKapanma = 2.6f;
    public float yanlisKapanma = 6f;

    Coroutine _hide;
    string _lastMessage;

    void OnEnable() => Loc.Changed += RefreshLanguage;
    void OnDisable() => Loc.Changed -= RefreshLanguage;

    void RefreshLanguage()
    {
        if (Gorunuyor && mesajText != null && _lastMessage != null) mesajText.text = Loc.Text(_lastMessage);
    }

    public bool Gorunuyor => feedbackPaneli != null && feedbackPaneli.activeSelf;

    public void FeedbackGoster(string mesaj, bool dogruMu)
    {
        if (feedbackPaneli == null) return;
        feedbackPaneli.SetActive(false);          // açılış animasyonu tekrar oynasın
        feedbackPaneli.SetActive(true);
        _lastMessage = mesaj;
        if (mesajText != null) mesajText.text = Loc.Text(mesaj);
        if (feedbackResmi != null) feedbackResmi.sprite = dogruMu ? dogruSprite : yanlisSprite;
        if (vurguCercevesi != null) vurguCercevesi.color = dogruMu ? dogruRenk : yanlisRenk;

        if (_hide != null) StopCoroutine(_hide);
        float sure = dogruMu ? dogruKapanma : yanlisKapanma;
        _hide = sure > 0f ? StartCoroutine(HideAfter(sure)) : null;
    }

    IEnumerator HideAfter(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        _hide = null;
        PaneliKapat();
    }

    public void PaneliKapat()
    {
        if (_hide != null) { StopCoroutine(_hide); _hide = null; }
        if (feedbackPaneli != null) feedbackPaneli.SetActive(false);
    }
}
