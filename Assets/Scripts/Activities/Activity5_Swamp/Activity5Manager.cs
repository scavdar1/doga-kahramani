using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Bu sınıf her bir canlının bilgisini tutar.
// Metin alanları doğrudan metin ya da yerelleştirme anahtarı (ör. "a5.c0.info") olabilir.
[System.Serializable]
public class CreatureData
{
    public string creatureName;            // Sadece Editor'de karışıklık olmasın diye
    [TextArea(3, 10)] public string description;   // Telsiz ipucu
    public Sprite creatureIcon;            // Canlının resmi
    [TextArea(2, 5)] public string successText;    // Doğru eşleşme mesajı
    [TextArea(2, 5)] public string failureText;    // Yanlış eşleşme mesajı
}

/// <summary>
/// 5. etkinlik (Bataklık): canlıları besin piramidine sürükleme oyunu.
/// Doğru yerleştirilen canlılar sayılır; hedef sahnedeki sürüklenebilir canlı sayısıdır.
/// </summary>
public class Activity5Manager : MonoBehaviour
{
    [Header("Sonuç Panelleri")]
    public GameObject successPanel;
    public GameObject failPanel;
    public TextMeshProUGUI successResultText;
    public TextMeshProUGUI failResultText;
    [Tooltip("Sonuç kartı bu kadar saniye sonra kendiliğinden kapanır (0 = kapanmaz).")]
    public float resultAutoHide = 5f;

    [Header("Oyun Takibi")]
    public int totalCorrect = 0;
    [Tooltip("Sahnede PyramidCreatureDrag bulunamazsa kullanılacak hedef sayı.")]
    public int goal = 12;
    public GameObject finishButton;

    [Header("Oyun Sonu Ayarları")]
    public GameObject allCompletedPanel; // Tüm canlılar yerleşince açılacak panel

    [Header("UI Elemanları")]
    public GameObject infoPanel;
    public TextMeshProUGUI descriptionText;
    public Image animalIcon;
    public string infoPromptKey = "a5.info.prompt";

    [Header("Veri Listesi")]
    public CreatureData[] allCreatures;

    int _goal;
    int _infoIndex = -1;
    int _resultIndex = -1;
    bool _resultSuccess;
    Coroutine _hide;

    public int Goal => _goal > 0 ? _goal : goal;

    void Awake()
    {
        var drags = FindObjectsByType<PyramidCreatureDrag>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        _goal = drags.Length > 0 ? drags.Length : goal;
        totalCorrect = 0;
        RefreshInfo();
    }

    void OnEnable() => Loc.Changed += Relocalize;
    void OnDisable() => Loc.Changed -= Relocalize;

    void Relocalize()
    {
        RefreshInfo();
        if (_resultIndex >= 0)
        {
            var c = Creature(_resultIndex);
            if (c == null) return;
            if (_resultSuccess && successResultText != null) successResultText.text = Loc.Text(c.successText);
            if (!_resultSuccess && failResultText != null) failResultText.text = Loc.Text(c.failureText);
        }
    }

    CreatureData Creature(int i) => allCreatures != null && i >= 0 && i < allCreatures.Length ? allCreatures[i] : null;

    void RefreshInfo()
    {
        var c = Creature(_infoIndex);
        if (descriptionText != null)
            descriptionText.text = c != null ? Loc.Text(c.description) : Loc.Text(infoPromptKey);
        if (animalIcon != null)
        {
            animalIcon.enabled = c != null && c.creatureIcon != null;
            if (c != null && c.creatureIcon != null) animalIcon.sprite = c.creatureIcon;
        }
    }

    public void ShowInfo(int index)
    {
        if (Creature(index) == null) { Debug.LogWarning("[Activity5Manager] Geçersiz canlı numarası: " + index); return; }
        if (infoPanel != null && !infoPanel.activeSelf) infoPanel.SetActive(true);
        _infoIndex = index;
        RefreshInfo();
    }

    public void ClosePanel()
    {
        if (infoPanel != null) infoPanel.SetActive(false);
    }

    public void ShowResult(int index, bool isSuccess)
    {
        var c = Creature(index);
        _resultIndex = index;
        _resultSuccess = isSuccess;

        if (successPanel != null) successPanel.SetActive(isSuccess);
        if (failPanel != null) failPanel.SetActive(!isSuccess);
        if (c != null)
        {
            if (isSuccess && successResultText != null) successResultText.text = Loc.Text(c.successText);
            if (!isSuccess && failResultText != null) failResultText.text = Loc.Text(c.failureText);
        }

        if (isSuccess)
        {
            totalCorrect++;
            if (totalCorrect >= Goal)
            {
                if (allCompletedPanel != null)
                {
                    allCompletedPanel.SetActive(true);
                    if (successPanel != null) successPanel.SetActive(false); // konuşma balonuyla çakışmasın
                }
                if (finishButton != null) finishButton.SetActive(true);
            }
        }

        if (_hide != null) StopCoroutine(_hide);
        if (resultAutoHide > 0f && isActiveAndEnabled) _hide = StartCoroutine(HideLater());
    }

    IEnumerator HideLater()
    {
        yield return new WaitForSeconds(resultAutoHide);
        if (successPanel != null) successPanel.SetActive(false);
        if (failPanel != null) failPanel.SetActive(false);
        _hide = null;
    }
}
