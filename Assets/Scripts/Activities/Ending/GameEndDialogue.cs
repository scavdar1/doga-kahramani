using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Oyun sonu (Doğa Kahramanı) konuşmaları: yerelleştirilmiş, ileri/geri.</summary>
public class GameEndDialogue : MonoBehaviour
{
    [Header("UI Elemanları")]
    public TextMeshProUGUI dialogueText;
    public GameObject dialoguePanel;
    [Tooltip("Son satırda gizlenecek 'ileri' butonu (isteğe bağlı)")]
    public GameObject nextButton;
    [Tooltip("İlk satırda gizlenecek 'geri' butonu (isteğe bağlı)")]
    public GameObject backButton;

    [Header("İçerik")]
    [TextArea(3, 10)]
    [Tooltip("Metin ya da yerelleştirme anahtarı; {isim} oyuncunun adıyla değişir")]
    public List<string> dialogues = new List<string>();

    private int index = 0;
    bool _opened;

    void OnEnable() => Loc.Changed += Refresh;
    void OnDisable() => Loc.Changed -= Refresh;
    void Refresh() => UpdateUI(false);

    void Start()
    {
        index = 0;
        UpdateUI(false);
    }

    void Update()
    {
        bool open = dialoguePanel == null ? isActiveAndEnabled : dialoguePanel.activeInHierarchy;
        if (open && !_opened) { index = 0; UpdateUI(true); }
        _opened = open;
    }

    public void NextDialogue()
    {
        if (DialogueUtil.TrySkip(dialogueText)) return;
        if (index < dialogues.Count - 1) { index++; UpdateUI(true); }
    }

    public void BackDialogue()
    {
        if (DialogueUtil.TrySkip(dialogueText)) return;
        if (index > 0) { index--; UpdateUI(true); }
    }

    void UpdateUI(bool animate)
    {
        if (dialogueText != null && index < dialogues.Count)
            DialogueUtil.Show(dialogueText, Loc.Text(dialogues[index]), animate);
        if (nextButton != null) nextButton.SetActive(index < dialogues.Count - 1);
        if (backButton != null) backButton.SetActive(index > 0);
    }
}
