using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Oyunun dil sistemi. Metinler Assets/Resources/Localization/{tr,en,de}.json dosyalarındadır.
/// Kullanım: Loc.Text("anahtar")  ->  seçili dildeki metni döndürür ({isim} oyuncu adıyla değiştirilir).
/// Anahtar bulunamazsa verilen metnin kendisi döner; böylece eski düz metinler de çalışmaya devam eder.
/// </summary>
public static class Loc
{
    public static readonly string[] Languages = { "tr", "en", "de" };
    public const string DefaultLanguage = "tr";
    const string PrefKey = "dk_language";

    static Dictionary<string, string> _table;
    static Dictionary<string, string> _fallback;

    static string _current = DefaultLanguage;

    /// <summary>Seçili dil kodu (tr / en / de). Kayıtlı tercih ilk erişimde yüklenir.</summary>
    public static string Current
    {
        get { EnsureLoaded(); return _current; }
        private set => _current = value;
    }

    /// <summary>Dil değiştiğinde tetiklenir; ekrandaki metinler kendini yeniler.</summary>
    public static event Action Changed;

    [Serializable] class Entry { public string k; public string v; }
    [Serializable] class Table { public Entry[] entries; }

    static void EnsureLoaded()
    {
        if (_table != null) return;
        string saved = PlayerPrefs.GetString(PrefKey, DefaultLanguage);
        Load(Array.IndexOf(Languages, saved) >= 0 ? saved : DefaultLanguage);
    }

    static Dictionary<string, string> Read(string lang)
    {
        var dict = new Dictionary<string, string>();
        var asset = Resources.Load<TextAsset>("Localization/" + lang);
        if (asset == null)
        {
            Debug.LogWarning($"[Loc] Dil dosyası bulunamadı: Resources/Localization/{lang}.json");
            return dict;
        }
        var table = JsonUtility.FromJson<Table>(asset.text);
        if (table?.entries != null)
            foreach (var e in table.entries)
                if (!string.IsNullOrEmpty(e.k)) dict[e.k] = e.v;
        return dict;
    }

    static void Load(string lang)
    {
        Current = lang;
        _table = Read(lang);
        _fallback = lang == DefaultLanguage ? _table : Read(DefaultLanguage);
    }

    /// <summary>Dili değiştirir, tercihi kaydeder ve tüm metinleri yeniler.</summary>
    public static void SetLanguage(string lang)
    {
        if (Array.IndexOf(Languages, lang) < 0) return;
        Load(lang);
        PlayerPrefs.SetString(PrefKey, lang);
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    /// <summary>Dil dosyalarını yeniden okur (Editor'de JSON düzenledikten sonra işe yarar).</summary>
    public static void Reload()
    {
        _table = null;
        EnsureLoaded();
        Changed?.Invoke();
    }

    public static bool Has(string key)
    {
        EnsureLoaded();
        return !string.IsNullOrEmpty(key) && (_table.ContainsKey(key) || _fallback.ContainsKey(key));
    }

    /// <summary>Anahtarın ham çevirisi. Bulunamazsa anahtarın kendisini döndürür.</summary>
    public static string Get(string key)
    {
        EnsureLoaded();
        if (string.IsNullOrEmpty(key)) return string.Empty;
        if (_table.TryGetValue(key, out var v) && !string.IsNullOrEmpty(v)) return v;
        if (_fallback.TryGetValue(key, out v)) return v;
        return key;
    }

    /// <summary>Çeviri + {isim} yer tutucusunun doldurulması. Ekrana yazılacak metinler için bunu kullanın.</summary>
    public static string Text(string keyOrText) => Format(Get(keyOrText));

    public static string Format(string s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        return s.Replace("{isim}", PlayerData.DisplayName).Replace("{name}", PlayerData.DisplayName);
    }

#if UNITY_EDITOR
    // "Enter Play Mode Options" ile alan yeniden yüklenmese bile temiz başlamak için
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        _table = null;
        _fallback = null;
        Changed = null;
    }
#endif
}
