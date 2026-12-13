using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Sağ üstteki dil seçici: küre butonuna basınca Türkçe / English / Deutsch seçenekleri açılır.</summary>
public class LanguageSwitcher : MonoBehaviour
{
    [Serializable]
    public class Option
    {
        public string lang;
        public Button button;
        public Image background;
        public TMP_Text label;
    }

    public Button toggleButton;
    public TMP_Text currentLabel;
    public GameObject menu;
    public Option[] options;

    public Color selectedBackground = new Color(0.23f, 0.65f, 0.36f);
    public Color normalBackground = Color.white;
    public Color selectedText = Color.white;
    public Color normalText = new Color(0.18f, 0.16f, 0.15f);

    void Awake()
    {
        if (toggleButton) toggleButton.onClick.AddListener(() => menu.SetActive(!menu.activeSelf));
        if (options != null)
            foreach (var o in options)
            {
                string lang = o.lang;
                if (o.button) o.button.onClick.AddListener(() =>
                {
                    Loc.SetLanguage(lang);
                    if (menu) menu.SetActive(false);
                });
            }
        if (menu) menu.SetActive(false);
    }

    void OnEnable()
    {
        Loc.Changed += Refresh;
        Refresh();
    }

    void OnDisable() => Loc.Changed -= Refresh;

    void Refresh()
    {
        if (currentLabel) currentLabel.text = Loc.Current.ToUpperInvariant();
        if (options == null) return;
        foreach (var o in options)
        {
            bool selected = o.lang == Loc.Current;
            if (o.background) o.background.color = selected ? selectedBackground : normalBackground;
            if (o.label) o.label.color = selected ? selectedText : normalText;
        }
    }
}
