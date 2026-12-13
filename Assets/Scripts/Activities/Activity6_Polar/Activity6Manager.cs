using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 6. etkinlik (Kutup): nüfus sayılarını besin piramidinin basamaklarına eşleştirme.
/// Diyaloglar yerelleştirilmiş ve daktilo efektli; doğru eşleşmeler bir kez sayılır.
/// </summary>
public class Activity6Manager : MonoBehaviour
{
    public TextMeshProUGUI text;
    public Button nextButton;
    [Tooltip("Metin ya da yerelleştirme anahtarı (ör. a6.d.0)")]
    public List<string> dialogues = new List<string>();
    private int dialogueIndex = 0;
    public GameObject dialoguePanel;
    public GameObject gamePanel;
    [Tooltip("Bu satıra gelindiğinde oyun paneli (piramit) açılır.")]
    public int openGameAtLine = 2;

    public static Activity6Manager instance;

    public GameObject correctPanel;
    public GameObject wrongPanel;
    public GameObject noraEndPanel;
    [Tooltip("Sonuç kartı bu kadar saniye sonra kendiliğinden kapanır (0 = kapanmaz).")]
    public float resultAutoHide = 3f;

    private int correctCount = 0;
    private int goal = 5;

    [Header("Eski defter ayarları (defter artık ObservationNotebook bileşeniyle çalışıyor)")]
    public TMP_Dropdown[] dropdowns = new TMP_Dropdown[0];
    public int[] correctAnswers = new int[0];
    public GameObject panelCorrect;
    public GameObject panelWrong;
    public Button finalButton;

    bool _opened;
    Coroutine _hide;

    void Awake()
    {
        if (instance == null) instance = this;
        var drags = FindObjectsByType<PopulationCardDrag>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (drags.Length > 0) goal = drags.Length;
    }

    void Start()
    {
        if (gamePanel != null) gamePanel.SetActive(false);

        if (dropdowns != null && dropdowns.Length > 0)
        {
            if (panelCorrect != null) panelCorrect.SetActive(false);
            if (panelWrong != null) panelWrong.SetActive(false);
            if (finalButton != null) finalButton.interactable = false;
            for (int i = 0; i < dropdowns.Length; i++)
            {
                int index = i;
                if (dropdowns[index] != null) dropdowns[index].onValueChanged.AddListener(_ => HandleSelection(index));
            }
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
        if (dialoguePanel == null) return;
        if (dialoguePanel.activeInHierarchy)
        {
            if (!_opened) { dialogueIndex = 0; Show(true); _opened = true; }
        }
        else _opened = false;
    }

    void Show(bool animate)
    {
        if (text != null && dialogueIndex < dialogues.Count)
            DialogueUtil.Show(text, Loc.Text(dialogues[dialogueIndex]), animate);
    }

    public void NextDialogues()
    {
        if (DialogueUtil.TrySkip(text)) return;
        dialogueIndex++;
        if (dialogueIndex == openGameAtLine && gamePanel != null) gamePanel.SetActive(true);

        if (dialogueIndex < dialogues.Count) Show(true);
        else if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    public void UpdateDialogueContent() => Show(false);

    public void ShowResult(bool isCorrect)
    {
        if (isCorrect)
        {
            correctCount++;
            if (correctCount >= goal) { OpenEndPanel(); return; }
            if (correctPanel != null) correctPanel.SetActive(true);
            if (wrongPanel != null) wrongPanel.SetActive(false);
        }
        else
        {
            if (wrongPanel != null) wrongPanel.SetActive(true);
            if (correctPanel != null) correctPanel.SetActive(false);
        }
        if (_hide != null) StopCoroutine(_hide);
        if (resultAutoHide > 0f && isActiveAndEnabled) _hide = StartCoroutine(HideLater());
    }

    IEnumerator HideLater()
    {
        yield return new WaitForSeconds(resultAutoHide);
        if (correctPanel != null) correctPanel.SetActive(false);
        if (wrongPanel != null) wrongPanel.SetActive(false);
        _hide = null;
    }

    private void OpenEndPanel()
    {
        if (noraEndPanel != null) noraEndPanel.SetActive(true);
        if (correctPanel != null) correctPanel.SetActive(false);
        if (wrongPanel != null) wrongPanel.SetActive(false);
    }

    void HandleSelection(int index)
    {
        if (dropdowns == null || index >= dropdowns.Length || correctAnswers == null || index >= correctAnswers.Length) return;
        var dd = dropdowns[index];
        if (dd == null) return;
        bool ok = dd.value == correctAnswers[index];
        if (panelCorrect != null) panelCorrect.SetActive(dd.value != 0 && ok);
        if (panelWrong != null) panelWrong.SetActive(dd.value != 0 && !ok);

        bool all = true;
        for (int i = 0; i < dropdowns.Length; i++)
            if (dropdowns[i] == null || i >= correctAnswers.Length || dropdowns[i].value != correctAnswers[i]) { all = false; break; }
        if (finalButton != null) finalButton.interactable = all;
    }
}
