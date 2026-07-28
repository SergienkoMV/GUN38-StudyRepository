using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField]
    private MeshRenderer _focus;
    [SerializeField]
    private MeshRenderer _select;

    public Unit Unit { get; set; }
    public bool IsEmpty => Unit == null;
    public bool Selected { get; set; }
    public event Action<Cell> OnPointerClickEvent;
    public void SetSelect(Material material) => (_select.enabled, _select.material, Selected) = (true, material, true);
    public void ResetSelect() => (_select.enabled, Selected) = (false, false);

    public void OnPointerEnter(PointerEventData eventData) => _focus.enabled = true;

    public void OnPointerClick(PointerEventData eventData) => OnPointerClickEvent.Invoke(this);

    public void OnPointerExit(PointerEventData eventData) => _focus.enabled = false;
}
