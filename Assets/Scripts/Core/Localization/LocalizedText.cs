using TMPro;
using UnityEngine;

/// <summary>
/// Sabit bir yazıyı (buton etiketi, soru metni vb.) seçili dilde gösterir.
/// Diyalog gibi kodla değişen yazılarda kullanmayın; onlar Loc.Text ile yazılır.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [Tooltip("Dil dosyasındaki anahtar, ör. common.continue")]
    public string key;

    TMP_Text _text;

    void OnEnable()
    {
        Loc.Changed += Apply;
        Apply();
    }

    void OnDisable() => Loc.Changed -= Apply;

    public void SetKey(string newKey)
    {
        key = newKey;
        Apply();
    }

    public void Apply()
    {
        if (string.IsNullOrEmpty(key)) return;
        if (_text == null) _text = GetComponent<TMP_Text>();
        _text.text = Loc.Text(key);
    }
}
