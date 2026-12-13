using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>1. etkinliğin bitiş konuşması: rozet verilir, sonra 2. etkinliğe geçilir.</summary>
public class Activity1End : MonoBehaviour
{
    public TextMeshProUGUI text;
    public Button nextButton;
    public GameObject secondActivity;
    public GameObject firstActivity;

    [Tooltip("Satırlar dil anahtarıdır (ör. a1.end.0)")]
    public List<string> dialogues = new List<string>();

    private int dialogueIndex = 0;
    public Animator dialogueAnimator;
    [Tooltip("Rozet animasyonunun oynadığı satır")]
    public int badgeLine = 1;

    void OnEnable() => Loc.Changed += Refresh;
    void OnDisable() => Loc.Changed -= Refresh;

    void Start() => UpdateDialogueText(true);

    public void NextDialogue()
    {
        if (DialogueUtil.TrySkip(text)) return;
        if (dialogues == null || dialogues.Count == 0) return;

        if (dialogueIndex < dialogues.Count - 1)
        {
            dialogueIndex++;
            UpdateDialogueText(true);

            if (dialogueIndex == badgeLine && dialogueAnimator != null)
                dialogueAnimator.Play("ForestBadge", 0, 0.0f);
        }
        else
        {
            if (secondActivity != null) secondActivity.SetActive(true);
            if (firstActivity != null) firstActivity.SetActive(false);
        }
    }

    void Refresh() => UpdateDialogueText(false);

    private void UpdateDialogueText(bool animate)
    {
        if (dialogues == null || dialogues.Count == 0 || dialogueIndex >= dialogues.Count) return;
        DialogueUtil.Show(text, Loc.Text(dialogues[dialogueIndex]), animate);
    }
}
