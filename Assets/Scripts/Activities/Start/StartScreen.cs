using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Başlangıç ekranı: Nora kendini tanıtır, oyuncunun adını alır, rozetleri ve biyomları gösterir.
/// "dialogues" listesindeki her satır bir dil anahtarıdır (ör. start.0); düz metin de yazılabilir.
/// </summary>
public class StartScreen : MonoBehaviour
{
    public Button nextButton;
    public Button backButton;
    public Button StartButton;
    public Button save;
    public TextMeshProUGUI text;
    public List<string> dialogues = new List<string>();
    public int dialogueIndex = 0;
    public TMP_InputField username;
    public Animator badges;
    public Animator bioms;

    [Header("Adım ayarları")]
    [Tooltip("İsim kutusunun gösterildiği diyalog sırası")]
    public int nameStep = 3;
    [Tooltip("Rozet animasyonunun oynadığı diyalog sırası")]
    public int badgesStep = 4;
    [Tooltip("Biyom animasyonunun oynadığı diyalog sırası")]
    public int biomsStep = 6;
    public int maxNameLength = 20;

    bool HasName => username != null && !string.IsNullOrWhiteSpace(username.text);

    void Awake()
    {
        if (username != null)
        {
            username.characterLimit = maxNameLength;
            username.onValueChanged.AddListener(_ => RefreshNameButtons());
            username.onSubmit.AddListener(_ => getUserName());
        }
    }

    void OnEnable() => Loc.Changed += OnLanguageChanged;
    void OnDisable() => Loc.Changed -= OnLanguageChanged;

    void Start()
    {
        if (username != null && !string.IsNullOrEmpty(PlayerData.playername))
            username.text = PlayerData.playername;
        dialogueIndex = Mathf.Clamp(dialogueIndex, 0, Mathf.Max(0, dialogues.Count - 1));
        UpdateDialogueText(true);
    }

    public void NextDiologue()
    {
        if (DialogueUtil.TrySkip(text)) return;          // ilk tıklama yazıyı tamamlar
        Advance();
    }

    void Advance()
    {
        if (dialogueIndex == nameStep)
        {
            if (!HasName) { username?.ActivateInputField(); return; }
            SaveName();
        }
        if (dialogueIndex < dialogues.Count - 1)
        {
            dialogueIndex++;
            UpdateDialogueText(true);
        }
    }

    public void BackDiologue()
    {
        if (DialogueUtil.TrySkip(text)) return;
        if (dialogueIndex > 0)
        {
            dialogueIndex--;
            UpdateDialogueText(true);
        }
    }

    /// <summary>"Onayla" butonu: ismi kaydeder ve devam eder.</summary>
    public void getUserName()
    {
        if (!HasName) return;
        DialogueUtil.TrySkip(text);                       // soru hâlâ yazılıyorsa tamamla
        SaveName();
        if (dialogueIndex == nameStep) Advance();
    }

    void SaveName()
    {
        if (HasName) PlayerData.playername = username.text.Trim();
    }

    void OnLanguageChanged() => UpdateDialogueText(false);

    void UpdateDialogueText(bool stepChanged)
    {
        if (dialogues.Count == 0) return;
        DialogueUtil.Show(text, Loc.Text(dialogues[dialogueIndex]), stepChanged);
        toggleImages(stepChanged);
    }

    public void toggleImages() => toggleImages(true);

    void toggleImages(bool playAnimations)
    {
        bool isNameStep = dialogueIndex == nameStep;
        bool isLast = dialogueIndex == dialogues.Count - 1;

        if (username) username.gameObject.SetActive(isNameStep);
        if (save) save.gameObject.SetActive(isNameStep);
        if (nextButton) nextButton.gameObject.SetActive(!isLast);
        if (backButton) backButton.gameObject.SetActive(!isLast && dialogueIndex > 0);
        if (StartButton) StartButton.gameObject.SetActive(isLast);
        RefreshNameButtons();

        if (!playAnimations) return;
        if (dialogueIndex == badgesStep) PlayState(badges, "badges");
        else if (dialogueIndex == biomsStep) PlayState(bioms, "bioms");
        else PlayState(badges != null ? badges : bioms, "New State", false);

        if (isNameStep && username) username.ActivateInputField();
    }

    void RefreshNameButtons()
    {
        if (dialogueIndex != nameStep) { if (nextButton) nextButton.interactable = true; return; }
        if (nextButton) nextButton.interactable = HasName;
        if (save) save.interactable = HasName;
    }

    static void PlayState(Animator animator, string state, bool restart = true)
    {
        if (animator == null || !animator.isActiveAndEnabled) return;
        int hash = Animator.StringToHash(state);
        if (!animator.HasState(0, hash)) return;
        if (restart) animator.Play(hash, 0, 0f);
        else animator.Play(hash, 0);
    }
}
