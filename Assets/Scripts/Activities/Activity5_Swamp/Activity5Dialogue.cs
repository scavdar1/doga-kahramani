using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>5. etkinlik oyun içi diyalogları (yerelleştirilmiş, daktilo efektli).</summary>
public class Activity5Dialogue : MonoBehaviour
{
    [Header("Dialogue Settings")]
    public TextMeshProUGUI text;
    public Button nextButton;
    [Tooltip("Metin ya da yerelleştirme anahtarı (ör. a5.d.0)")]
    public List<string> dialogues = new List<string>();
    private int dialoguesIndex = 0;
    public GameObject dialoguePanel;

    [Header("Eski defter ayarları (defter artık ObservationNotebook bileşeniyle çalışıyor)")]
    public TMP_Dropdown[] notebookDropdowns = new TMP_Dropdown[0];
    public int[] correctAnswers = new int[0];
    public GameObject panelCorrect;
    public GameObject panelWrong;
    public Button buttonClose2;

    bool _opened;

    void Start()
    {
        if (notebookDropdowns == null || notebookDropdowns.Length == 0) return;

        if (panelCorrect != null) panelCorrect.SetActive(false);
        if (panelWrong != null) panelWrong.SetActive(false);
        if (buttonClose2 != null) buttonClose2.interactable = false;
        for (int i = 0; i < notebookDropdowns.Length; i++)
        {
            int index = i;
            if (notebookDropdowns[index] != null)
                notebookDropdowns[index].onValueChanged.AddListener(_ => OnDropdownChanged(index));
        }
    }

    void OnEnable() => Loc.Changed += Refresh;
    void OnDisable() => Loc.Changed -= Refresh;

    void Refresh()
    {
        if (dialoguePanel != null && dialoguePanel.activeInHierarchy) Show(false);
    }

    void Update()
    {
        // Panel her açıldığında ilk satırdan başla
        if (dialoguePanel == null) return;
        if (dialoguePanel.activeInHierarchy)
        {
            if (!_opened) { dialoguesIndex = 0; Show(true); _opened = true; }
        }
        else _opened = false;
    }

    void Show(bool animate)
    {
        if (text != null && dialoguesIndex < dialogues.Count)
            DialogueUtil.Show(text, Loc.Text(dialogues[dialoguesIndex]), animate);
    }

    public void NextDialogue()
    {
        if (DialogueUtil.TrySkip(text)) return;
        if (dialoguesIndex < dialogues.Count - 1)
        {
            dialoguesIndex++;
            Show(true);
        }
        else if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    public void OnDropdownChanged(int index)
    {
        if (notebookDropdowns == null || index >= notebookDropdowns.Length || correctAnswers == null || index >= correctAnswers.Length) return;
        var dd = notebookDropdowns[index];
        if (dd == null) return;
        if (dd.value == 0) { if (panelCorrect) panelCorrect.SetActive(false); if (panelWrong) panelWrong.SetActive(false); }
        else
        {
            bool ok = dd.value == correctAnswers[index];
            if (panelCorrect != null) panelCorrect.SetActive(ok);
            if (panelWrong != null) panelWrong.SetActive(!ok);
        }

        bool all = true;
        for (int i = 0; i < notebookDropdowns.Length; i++)
            if (notebookDropdowns[i] == null || i >= correctAnswers.Length || notebookDropdowns[i].value != correctAnswers[i]) { all = false; break; }
        if (buttonClose2 != null) buttonClose2.interactable = all;
    }
}
