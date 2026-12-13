using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

/// <summary>
/// 3. etkinlik (Okyanus): üç konuşma paneli ve hayvan animasyonları.
/// Konuşma satırları dil anahtarıdır (ör. a3.d1.0). Defterler artık ObservationNotebook bileşeniyle yönetiliyor;
/// aşağıdaki defter alanları geriye dönük uyumluluk için duruyor (boş olabilir).
/// </summary>
public class Activity3Manager : MonoBehaviour
{
    [Header("Diyalog 1")]
    public TextMeshProUGUI text;
    public GameObject dialoguePanel;
    public List<string> dialogues = new List<string>();
    private int dialogueIndex = 0;
    public GameObject arrow;

    [Header("Diyalog 2")]
    public TextMeshProUGUI text2;
    public GameObject dialoguePanel2;
    public List<string> dialogues2 = new List<string>();
    private int dialogueIndex2 = 0;
    public GameObject arrow2;
    public Animator animator;

    [Header("Diyalog 3")]
    public TextMeshProUGUI text3;
    public GameObject dialoguePanel3;
    public List<string> dialogues3 = new List<string>();
    private int dialogueIndex3 = 0;
    public GameObject fourthActivity;
    public GameObject gamePanel;

    private bool p1Checked, p2Checked, p3Checked;

    [Header("Eski defter ayarları (kullanılmıyor)")]
    public TMP_Dropdown notebookDropdown;
    public Button buttonClose;
    public GameObject panelCorrect;
    public GameObject panelWrong;
    public TMP_Dropdown notebookDropdown2_1;
    public TMP_Dropdown notebookDropdown2_2;
    public Button buttonClose2;
    public GameObject panelCorrect1;
    public GameObject panelWrong1;
    public GameObject panelCorrect2;
    public GameObject panelWrong2;

    [Header("Animasyonlar")]
    public Animator animator2;
    public Animator animator3;
    public Animator animator4;

    void OnEnable() => Loc.Changed += Refresh;
    void OnDisable() => Loc.Changed -= Refresh;

    void Refresh()
    {
        Show(text, dialogues, dialogueIndex, false);
        Show(text2, dialogues2, dialogueIndex2, false);
        Show(text3, dialogues3, dialogueIndex3, false);
    }

    void Update()
    {
        // Panel her açıldığında ilk satırdan başla
        Track(dialoguePanel, ref p1Checked, ref dialogueIndex, text, dialogues);
        Track(dialoguePanel2, ref p2Checked, ref dialogueIndex2, text2, dialogues2);
        Track(dialoguePanel3, ref p3Checked, ref dialogueIndex3, text3, dialogues3);
    }

    static void Track(GameObject panel, ref bool opened, ref int index, TMP_Text t, List<string> lines)
    {
        if (panel == null) return;
        if (panel.activeInHierarchy)
        {
            if (!opened) { index = 0; Show(t, lines, 0, true); opened = true; }
        }
        else opened = false;
    }

    static void Show(TMP_Text t, List<string> lines, int i, bool animate)
    {
        if (t != null && lines != null && i < lines.Count) DialogueUtil.Show(t, Loc.Text(lines[i]), animate);
    }

    public void NextDialogue()
    {
        if (DialogueUtil.TrySkip(text)) return;
        if (dialogueIndex < dialogues.Count - 1) Show(text, dialogues, ++dialogueIndex, true);
        else
        {
            if (dialoguePanel) dialoguePanel.SetActive(false);
            if (arrow) arrow.SetActive(true);
        }
    }

    public void NextDialogue2()
    {
        if (DialogueUtil.TrySkip(text2)) return;
        if (dialogueIndex2 < dialogues2.Count - 1) Show(text2, dialogues2, ++dialogueIndex2, true);
        else
        {
            if (dialoguePanel2) dialoguePanel2.SetActive(false);
            if (arrow2) arrow2.SetActive(true);
        }
    }

    public void NextDialogue3()
    {
        if (DialogueUtil.TrySkip(text3)) return;
        if (dialogueIndex3 < dialogues3.Count - 1) Show(text3, dialogues3, ++dialogueIndex3, true);
        else
        {
            if (dialoguePanel3) dialoguePanel3.SetActive(false);
            if (gamePanel) gamePanel.SetActive(false);
            if (fourthActivity) fourthActivity.SetActive(true);
        }
    }

    // ---- Animasyonlar (durum yoksa sessizce geçer) ----
    static void Play(Animator a, string state)
    {
        if (a == null || !a.isActiveAndEnabled) return;
        int h = Animator.StringToHash(state);
        if (a.HasState(0, h)) a.Play(h, 0, 0f);
    }

    public void Badge3() => Play(animator4, "Badge3");
    public void PlayAnimation() => Play(animator, "middlefish");
    public void Shark() => Play(animator2, "Shark");
    public void Whale() => Play(animator3, "Whale");

    // ---- Eski defter fonksiyonları: butonlar hâlâ çağırıyor, güvenli hale getirildi ----
    public void notebook1() { }
    public void notebook2() { }
    public void CloseNotebook() { if (dialoguePanel) dialoguePanel.SetActive(false); }
    public void OnFirstDropdownChanged() { }
    public void OnSecondDropdownChanged() { }
}
