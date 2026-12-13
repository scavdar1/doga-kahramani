using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Açılır listenin (TMP_Dropdown) seçeneklerini seçili dilde gösterir. Seçili değer korunur.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Dropdown))]
public class LocalizedDropdown : MonoBehaviour
{
    [Tooltip("Seçeneklerin dil anahtarları, sırasıyla. İlki genelde 'Seçiniz' olur.")]
    public string[] optionKeys;

    TMP_Dropdown _dropdown;

    void OnEnable()
    {
        Loc.Changed += Apply;
        Apply();
    }

    void OnDisable() => Loc.Changed -= Apply;

    public void Apply()
    {
        if (optionKeys == null || optionKeys.Length == 0) return;
        if (_dropdown == null) _dropdown = GetComponent<TMP_Dropdown>();
        int value = _dropdown.value;
        var list = new List<TMP_Dropdown.OptionData>(optionKeys.Length);
        foreach (var k in optionKeys) list.Add(new TMP_Dropdown.OptionData(Loc.Text(k)));
        _dropdown.options = list;
        _dropdown.SetValueWithoutNotify(Mathf.Clamp(value, 0, list.Count - 1));
        _dropdown.RefreshShownValue();
    }
}
