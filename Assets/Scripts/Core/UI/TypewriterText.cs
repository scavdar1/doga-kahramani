using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>Konuşma balonlarında yazının harf harf belirmesini sağlar.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Text))]
public class TypewriterText : MonoBehaviour
{
    [Tooltip("Saniyede gösterilecek harf sayısı. 0 = efekt kapalı.")]
    public float charsPerSecond = 45f;

    TMP_Text _text;
    Coroutine _routine;

    public bool IsTyping { get; private set; }

    TMP_Text Text => _text != null ? _text : (_text = GetComponent<TMP_Text>());

    public void Show(string value, bool animate = true)
    {
        if (_routine != null) StopCoroutine(_routine);
        _routine = null;
        Text.text = value;
        if (!animate || charsPerSecond <= 0f || !isActiveAndEnabled)
        {
            Complete();
            return;
        }
        _routine = StartCoroutine(TypeRoutine());
    }

    IEnumerator TypeRoutine()
    {
        IsTyping = true;
        Text.maxVisibleCharacters = 0;
        Text.ForceMeshUpdate();
        int total = Text.textInfo.characterCount;
        float shown = 0f;
        while (shown < total)
        {
            shown += Time.unscaledDeltaTime * charsPerSecond;
            Text.maxVisibleCharacters = Mathf.Min((int)shown, total);
            yield return null;
        }
        _routine = null;
        Complete();
    }

    /// <summary>Yazıyı anında tamamlar.</summary>
    public void Complete()
    {
        if (_routine != null) StopCoroutine(_routine);
        _routine = null;
        Text.maxVisibleCharacters = 99999;
        IsTyping = false;
    }

    void OnDisable() => Complete();
}

/// <summary>Diyalog script'lerinin ortak yardımcıları.</summary>
public static class DialogueUtil
{
    /// <summary>Metni gösterir; yazıda TypewriterText varsa harf harf yazar.</summary>
    public static void Show(TMP_Text target, string value, bool animate = true)
    {
        if (target == null) return;
        var tw = target.GetComponent<TypewriterText>();
        if (tw != null) tw.Show(value, animate);
        else target.text = value;
    }

    /// <summary>Yazı hâlâ yazılıyorsa tamamlar ve true döner (bu tıklama "ileri" sayılmaz).</summary>
    public static bool TrySkip(TMP_Text target)
    {
        if (target == null) return false;
        var tw = target.GetComponent<TypewriterText>();
        if (tw != null && tw.IsTyping)
        {
            tw.Complete();
            return true;
        }
        return false;
    }
}
