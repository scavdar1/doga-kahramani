using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>1. etkinliğin (Orman) giriş konuşması. Son satırdan sonra panel kapanır ve oyun başlar.</summary>
public class Activity1Intro : MonoBehaviour
{
    public TextMeshProUGUI text;
    public Button nextButton;
    public GameObject telsiz;
    [Tooltip("İsteğe bağlı: son satırda gösterilecek buton")]
    public Button StartButton;

    [Tooltip("Satırlar dil anahtarıdır (ör. a1.intro.0)")]
    public List<string> dialogues = new List<string>();

    [Tooltip("Telsizin göründüğü satır")]
    public int telsizLine = 2;

    private int dialogueIndex = 0;

    void OnEnable() => Loc.Changed += Refresh;
    void OnDisable() => Loc.Changed -= Refresh;

    void Start() => UpdateDialogueText(true);

    public void NextDialogue()
    {
        if (DialogueUtil.TrySkip(text)) return;
        if (dialogues == null || dialogues.Count == 0) { gameObject.SetActive(false); return; }

        if (dialogueIndex < dialogues.Count - 1)
        {
            dialogueIndex++;
            UpdateDialogueText(true);
        }
        else
        {
            gameObject.SetActive(false);   // giriş bitti, oyun başlıyor
        }
    }

    void Refresh() => UpdateDialogueText(false);

    private void UpdateDialogueText(bool animate)
    {
        if (dialogues == null || dialogues.Count == 0 || dialogueIndex >= dialogues.Count) return;
        DialogueUtil.Show(text, Loc.Text(dialogues[dialogueIndex]), animate);

        // Telsiz yalnızca ilgili satırda görünür (eskiden StartButton boş olduğu için hiç görünmüyordu)
        if (telsiz != null) telsiz.SetActive(dialogueIndex == telsizLine);
        if (StartButton != null) StartButton.gameObject.SetActive(dialogueIndex == dialogues.Count - 1);
    }
}
