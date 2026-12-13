using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

/// <summary>
/// 2. etkinliğin (Savana) giriş konuşması. "dialogues" satırları dil anahtarıdır (ör. a2.speech.0).
/// Not: Sürükle-bırak oyunları artık FoodChainGame, defterler ObservationNotebook ile yönetiliyor;
/// aşağıdaki eski alanlar geriye dönük uyumluluk için duruyor.
/// </summary>
public class Activity2Manager : MonoBehaviour
{
    public TextMeshProUGUI text;
    public Button nextButton;
    public List<string> dialogues = new List<string>();
    private int dialogueIndex = 0;
    public GameObject dialoguePanel;
    public GameObject arrow;

    [Header("Eski: UI Panelleri (kullanılmıyor)")]
    public GameObject correctPanel;
    public GameObject wrongPanel;
    public Button closeButton;
    public int totalRequiredMatches = 4;
    public GameObject truePanel;
    public GameObject falsePanel;
    public TMP_Dropdown[] dropdowns;
    public int[] correctAnswers;
    public Button FinalButton;

    private int correctMatchCount = 0;

    void OnEnable() => Loc.Changed += Refresh;
    void OnDisable() => Loc.Changed -= Refresh;

    void Start()
    {
        UpdateDialogueContent(true);
        if (dropdowns == null) return;
        for (int i = 0; i < dropdowns.Length; i++)
        {
            int index = i;
            if (dropdowns[index] != null)
                dropdowns[index].onValueChanged.AddListener(_ => HandleSelection(index));
        }
    }

    public void NextDialogues()
    {
        if (DialogueUtil.TrySkip(text)) return;
        dialogueIndex++;
        if (dialogueIndex < dialogues.Count)
        {
            UpdateDialogueContent(true);
        }
        else if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
            if (arrow != null) arrow.SetActive(true);
        }
    }

    void Refresh() => UpdateDialogueContent(false);

    public void UpdateDialogueContent() => UpdateDialogueContent(true);

    void UpdateDialogueContent(bool animate)
    {
        if (text != null && dialogueIndex < dialogues.Count)
            DialogueUtil.Show(text, Loc.Text(dialogues[dialogueIndex]), animate);
    }

    // ---- Eski API (geriye dönük uyumluluk) ----
    public void ShowFeedback(bool isCorrect)
    {
        if (isCorrect) correctMatchCount++;
        if (correctPanel != null) correctPanel.SetActive(isCorrect);
        if (wrongPanel != null) wrongPanel.SetActive(!isCorrect);
        if (isCorrect && correctMatchCount >= totalRequiredMatches && closeButton != null)
            closeButton.interactable = true;
    }

    public void ClosePanels()
    {
        if (correctPanel != null) correctPanel.SetActive(false);
        if (wrongPanel != null) wrongPanel.SetActive(false);
        if (truePanel != null) truePanel.SetActive(false);
        if (falsePanel != null) falsePanel.SetActive(false);
    }

    public void HandleSelection(int index)
    {
        if (dropdowns == null || correctAnswers == null || index >= correctAnswers.Length) return;
        bool ok = dropdowns[index].value == correctAnswers[index];
        if (truePanel != null) truePanel.SetActive(ok);
        if (falsePanel != null) falsePanel.SetActive(!ok);
        bool all = true;
        for (int i = 0; i < dropdowns.Length; i++)
            if (dropdowns[i].value != correctAnswers[i]) { all = false; break; }
        if (FinalButton != null) FinalButton.interactable = all;
    }
}
