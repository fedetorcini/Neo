using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Menu option in GBA style: a ▶ cursor marks the selected entry instead of a highlighted button.</summary>
public sealed class NeoGbaChoice : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    public Graphic cursor;

    void OnEnable() => Show(EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject);

    public void OnSelect(BaseEventData eventData) => Show(true);

    public void OnDeselect(BaseEventData eventData) => Show(false);

    public void OnPointerEnter(PointerEventData eventData)
    {
        Selectable selectable = GetComponent<Selectable>();
        if (selectable != null && selectable.IsInteractable() && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    void Show(bool visible)
    {
        if (cursor != null) cursor.enabled = visible;
    }
}
