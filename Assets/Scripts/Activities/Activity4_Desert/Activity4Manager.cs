using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 4. etkinlik (Çöl – enerji akışı). Konuşma satırları dil anahtarıdır (ör. a4.d1.0).
/// Enerji hesaplama kutuları "10000", "10.000" veya "10 000" yazımlarını kabul eder.
/// Defterler artık ObservationNotebook bileşeniyle yönetiliyor (dropdown alanları boş bırakılabilir).
/// </summary>
public class Activity4Manager : MonoBehaviour
{
    public Animator animator1;
    public Animator animator2;
    public Animator animator3;

    [Header("Dialogue Settings 1")]
    public List<string> dialogues = new List<string>();
    private int _dialogueIndex = 0;
    public TextMeshProUGUI text;
    public GameObject dialoguePanel;

    public GameObject arrow;
    public TMP_Dropdown dropdown1;
    public Button buttonClose;
    public GameObject panelCorrect;
    public GameObject panelWrong;
    public GameObject notebookPanel;
    public GameObject nextPanel;

    [Header("Dialogue Settings 2")]
    public List<string> dialogues2 = new List<string>();
    private int _dialogueIndex2 = 0;
    public TextMeshProUGUI text2;
    public GameObject dialoguePanel2;
    public GameObject fifthActivity;
    public GameObject gamePanel;

    [Header("Enerji hesabı 1")]
    public TMP_InputField inputField1;
    public TMP_InputField inputField2;
    public TMP_InputField inputField3;
    public Button buttonSubmit;
    public Button buttonClose2;
    public GameObject panelCorrect2;
    public GameObject panelWrong2;
    public GameObject notebookPanel2;
    public string[] answers2 = { "10000", "100", "10" };

    [Header("Enerji hesabı 2")]
    public TMP_InputField inputField4;
    public TMP_InputField inputField5;
    public TMP_InputField inputField6;
    public TMP_InputField inputField7;
    public Button buttonSubmit2;
    public Button buttonclose3;
    public GameObject panelCorrect3;
    public GameObject panelWrong3;
    public GameObject notebookPanel3;
    public string[] answers3 = { "10000", "1000", "100" };

    [Header("Eski defter ayarları (kullanılmıyor)")]
    public Button buttonClose4;
    public TMP_Dropdown dropdown2;
    public TMP_Dropdown dropdown3;
    public GameObject panelCorrect4;
    public GameObject panelWrong4;
    public GameObject panelCorrect5;
    public GameObject panelWrong5;

    private bool p1Checked = false;
    private bool p2Checked = false;

    void OnEnable() => Loc.Changed += Refresh;
    void OnDisable() => Loc.Changed -= Refresh;

    void Start()
    {
        if (buttonClose2 != null) buttonClose2.interactable = false;
        if (buttonclose3 != null) buttonclose3.interactable = false;
        if (dropdown1 != null) { if (buttonClose != null) buttonClose.interactable = false; dropdown1.onValueChanged.AddListener(_ => CheckNotebook1()); }
    }

    void Refresh()
    {
        Show(text, dialogues, _dialogueIndex, false);
        Show(text2, dialogues2, _dialogueIndex2, false);
    }

    static void Show(TMP_Text t, List<string> lines, int i, bool animate)
    {
        if (t != null && lines != null && i < lines.Count) DialogueUtil.Show(t, Loc.Text(lines[i]), animate);
    }

    void Update()
    {
        if (dialoguePanel != null)
        {
            if (dialoguePanel.activeInHierarchy) { if (!p1Checked) { _dialogueIndex = 0; Show(text, dialogues, 0, true); p1Checked = true; } }
            else p1Checked = false;
        }
        if (dialoguePanel2 != null)
        {
            if (dialoguePanel2.activeInHierarchy) { if (!p2Checked) { _dialogueIndex2 = 0; Show(text2, dialogues2, 0, true); p2Checked = true; } }
            else p2Checked = false;
        }
    }

    public void NextDialogue()
    {
        if (DialogueUtil.TrySkip(text)) return;
        if (_dialogueIndex < dialogues.Count - 1) Show(text, dialogues, ++_dialogueIndex, true);
        else
        {
            if (dialoguePanel) dialoguePanel.SetActive(false);
            if (arrow != null) arrow.SetActive(true);
        }
    }

    public void NextDialogue2()
    {
        if (DialogueUtil.TrySkip(text2)) return;
        if (_dialogueIndex2 < dialogues2.Count - 1) Show(text2, dialogues2, ++_dialogueIndex2, true);
        else
        {
            if (dialoguePanel2) dialoguePanel2.SetActive(false);
            if (gamePanel) gamePanel.SetActive(false);
            if (fifthActivity) fifthActivity.SetActive(true);
        }
    }

    // ---------- Enerji hesapları ----------
    static string Normalize(TMP_InputField f)
    {
        if (f == null) return "";
        var s = f.text.Replace("​", "").Replace(".", "").Replace(",", "").Replace(" ", "").Trim();
        return s.TrimStart('0').Length == 0 && s.Length > 0 ? "0" : s.TrimStart('0');
    }

    static bool Matches(TMP_InputField[] fields, string[] answers)
    {
        for (int i = 0; i < fields.Length; i++)
            if (i >= answers.Length || Normalize(fields[i]) != answers[i]) return false;
        return true;
    }

    static void ShowResult(bool ok, Button next, GameObject correct, GameObject wrong)
    {
        if (next != null) next.interactable = ok || next.interactable;
        if (correct != null) correct.SetActive(ok);
        if (wrong != null) wrong.SetActive(!ok);
    }

    public void CheckInputFields2()
    {
        bool ok = Matches(new[] { inputField1, inputField2, inputField3 }, answers2);
        ShowResult(ok, buttonClose2, panelCorrect2, panelWrong2);
    }

    public void CheckInputFields3()
    {
        bool ok = Matches(new[] { inputField4, inputField5, inputField6 }, answers3);
        ShowResult(ok, buttonclose3, panelCorrect3, panelWrong3);
    }

    // ---------- Animasyonlar ----------
    static void Play(Animator a, string state)
    {
        if (a == null || !a.isActiveAndEnabled) return;
        int h = Animator.StringToHash(state);
        if (a.HasState(0, h)) a.Play(h, 0, 0f);
    }

    public void PlayAnim1() => Play(animator1, "energy1");

    public void PlayAnim2()
    {
        Play(animator2, "energy2");
        Invoke(nameof(OpenNextPanel), 2.0f);
    }

    public void OpenNextPanel() { if (nextPanel != null) nextPanel.SetActive(true); }

    public void PlayAnim3()
    {
        Play(animator3, "energy3");
        Invoke(nameof(EnableInputFields3), 2.0f);
    }

    private void EnableInputFields3()
    {
        foreach (var f in new[] { inputField4, inputField5, inputField6, inputField7 })
            if (f != null) f.gameObject.SetActive(true);
        if (buttonSubmit2 != null) buttonSubmit2.gameObject.SetActive(true);
        if (buttonclose3 != null) buttonclose3.gameObject.SetActive(true);
    }

    // ---------- Defter/kapatma (butonlar çağırıyor) ----------
    public void CheckNotebook1()
    {
        if (dropdown1 == null) return;
        bool ok = dropdown1.value == 1;
        if (buttonClose != null) buttonClose.interactable = ok;
        if (panelCorrect != null) panelCorrect.SetActive(ok);
        if (panelWrong != null) panelWrong.SetActive(!ok);
    }

    public void CheckNotebook2() { }
    public void OnDropdown2Changed() { }
    public void OnDropdown3Changed() { }

    public void CloseNotebookPanel() { if (notebookPanel != null) notebookPanel.SetActive(false); }
    public void CloseNotebookPanel2() { if (notebookPanel2 != null) notebookPanel2.SetActive(false); }
    public void CloseNotebookPanel3() { if (notebookPanel3 != null) notebookPanel3.SetActive(false); }
}
