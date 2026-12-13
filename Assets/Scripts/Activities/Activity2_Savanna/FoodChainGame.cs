using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 2. etkinlikteki besin zinciri oyunu (her oyun panelinde bir tane).
/// Kendi sayacını tutar: eskiden iki oyun tek sayacı paylaştığı için 2. oyunda "Devam" ilk eşleşmede açılıyordu.
/// </summary>
public class FoodChainGame : MonoBehaviour
{
    [Header("Geri bildirim kartları")]
    public GameObject correctPanel;
    public GameObject wrongPanel;
    public TMP_Text correctText;
    public TMP_Text wrongText;
    public float correctAutoHide = 2.5f;
    public float wrongAutoHide = 4.5f;

    [Header("Bitiş")]
    [Tooltip("Tüm canlılar yerleşince açılan buton")]
    public Button closeButton;

    int _matched;
    int _required;
    Coroutine _hide;
    string _lastKey;
    TMP_Text _lastText;

    public bool Completed => _required > 0 && _matched >= _required;

    void Awake()
    {
        _required = GetComponentsInChildren<FoodChainDraggable>(true).Length;
        if (closeButton != null) closeButton.interactable = false;
        ClosePanels();
    }

    void OnEnable() => Loc.Changed += Relocalize;
    void OnDisable() => Loc.Changed -= Relocalize;

    void Relocalize()
    {
        if (_lastText != null && _lastText.gameObject.activeInHierarchy && _lastKey != null)
            _lastText.text = Loc.Text(_lastKey);
    }

    /// <summary>FoodChainSlot tarafından çağrılır.</summary>
    public void Report(FoodChainDraggable animal, bool correct)
    {
        if (correct) _matched++;
        string key = correct ? animal.successMessage : animal.failureMessage;
        if (string.IsNullOrEmpty(key)) key = correct ? "a1.nb.correct" : "a1.nb.wrong";
        ShowPanel(correct, key);

        if (Completed && closeButton != null)
        {
            closeButton.interactable = true;
            var pop = closeButton.GetComponent<UIPop>();
            if (pop != null) { pop.enabled = false; pop.enabled = true; }
        }
    }

    void ShowPanel(bool correct, string key)
    {
        ClosePanels();
        var panel = correct ? correctPanel : wrongPanel;
        var text = correct ? correctText : wrongText;
        if (text != null) text.text = Loc.Text(key);
        _lastKey = key;
        _lastText = text;
        if (panel != null) panel.SetActive(true);
        float t = correct ? correctAutoHide : wrongAutoHide;
        if (t > 0f && isActiveAndEnabled) _hide = StartCoroutine(HideAfter(t));
    }

    IEnumerator HideAfter(float t)
    {
        yield return new WaitForSecondsRealtime(t);
        _hide = null;
        ClosePanels();
    }

    public void ClosePanels()
    {
        if (_hide != null) { StopCoroutine(_hide); _hide = null; }
        if (correctPanel != null) correctPanel.SetActive(false);
        if (wrongPanel != null) wrongPanel.SetActive(false);
    }
}
