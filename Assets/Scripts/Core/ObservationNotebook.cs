using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gözlem defteri: açılır listelerden doğru cevaplar seçilince "Devam" butonu açılır.
/// correctAnswers[i], dropdowns[i] için doğru seçeneğin sırasıdır (0 = "Seçiniz").
/// </summary>
public class ObservationNotebook : MonoBehaviour
{
    [Header("Dropdown Ayarları")]
    public TMP_Dropdown[] dropdowns;
    public int[] correctAnswers;

    [Header("Bildirim Panelleri")]
    public GameObject truePanel;
    public GameObject falsePanel;
    [Tooltip("Doğru bildirimi bu kadar saniye sonra kendiliğinden kapanır (0 = kapanmaz)")]
    public float trueAutoHide = 2f;

    [Header("Final Kontrol")]
    public Button finalButton;

    Coroutine _hide;

    void Awake()
    {
        if (truePanel != null) truePanel.SetActive(false);
        if (falsePanel != null) falsePanel.SetActive(false);
        if (finalButton != null) finalButton.interactable = false;
    }

    void Start()
    {
        if (dropdowns == null) return;
        for (int i = 0; i < dropdowns.Length; i++)
        {
            int index = i;
            if (dropdowns[index] != null)
                dropdowns[index].onValueChanged.AddListener(_ => HandleDropdownChange(index));
        }
    }

    public void HandleDropdownChange(int index)
    {
        if (index >= correctAnswers.Length || dropdowns[index] == null) return;
        if (dropdowns[index].value == 0) { ClosePanels(); CheckAllAnswers(); return; }   // "Seçiniz"
        ShowFeedback(dropdowns[index].value == correctAnswers[index]);
        CheckAllAnswers();
    }

    private void ShowFeedback(bool correct)
    {
        if (_hide != null) { StopCoroutine(_hide); _hide = null; }
        if (truePanel != null) truePanel.SetActive(false);
        if (falsePanel != null) falsePanel.SetActive(false);
        var panel = correct ? truePanel : falsePanel;
        if (panel != null) panel.SetActive(true);
        if (correct && trueAutoHide > 0f && isActiveAndEnabled) _hide = StartCoroutine(HideTrue());
    }

    IEnumerator HideTrue()
    {
        yield return new WaitForSecondsRealtime(trueAutoHide);
        _hide = null;
        if (truePanel != null) truePanel.SetActive(false);
    }

    private void CheckAllAnswers()
    {
        bool all = dropdowns != null && dropdowns.Length > 0;
        for (int i = 0; all && i < dropdowns.Length; i++)
            if (dropdowns[i] == null || i >= correctAnswers.Length || dropdowns[i].value != correctAnswers[i])
                all = false;
        if (finalButton != null) finalButton.interactable = all;
    }

    /// <summary>Bildirim panellerindeki "Kapat" butonu.</summary>
    public void ClosePanels()
    {
        if (_hide != null) { StopCoroutine(_hide); _hide = null; }
        if (truePanel != null) truePanel.SetActive(false);
        if (falsePanel != null) falsePanel.SetActive(false);
    }
}
