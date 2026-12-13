using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>2. etkinlikte besin zincirindeki bir basamak (bırakma alanı).</summary>
public class FoodChainSlot : MonoBehaviour, IDropHandler
{
    [Tooltip("Bu basamağa ait canlının categoryID değeri")]
    public string requiredID;
    [Tooltip("Eski yapı; artık FoodChainGame kullanılıyor (boş bırakılabilir)")]
    public Activity2Manager myManager;

    FoodChainGame _game;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;
        var animal = eventData.pointerDrag.GetComponent<FoodChainDraggable>();
        if (animal == null || !animal.enabled) return;
        if (_game == null) _game = GetComponentInParent<FoodChainGame>();

        bool alreadyFilled = GetComponentInChildren<FoodChainDraggable>() != null;
        if (animal.categoryID == requiredID && !alreadyFilled)
        {
            animal.PlaceInto(transform);
            if (_game != null) _game.Report(animal, true);
            else if (myManager != null) myManager.ShowFeedback(true);
        }
        else
        {
            animal.ReturnToStart();
            if (_game != null) _game.Report(animal, false);
            else if (myManager != null) myManager.ShowFeedback(false);
        }
    }
}
