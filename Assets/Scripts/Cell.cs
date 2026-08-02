using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField]
    private MeshRenderer _focus;
    [SerializeField]
    private MeshRenderer _select;
    //private ISharedData _data;

    public Unit Unit { get; set; }
    public bool IsEmpty => Unit == null;
    public bool Selected { get; set; }
    public event Action<Cell> OnPointerClickEvent;
    public event Action<Cell> OnClicked;

    public Transform Center { get; }

    public void SetSelect(Material material)
    {
        
        (_select.enabled, _select.material, Selected) = (true, material, true);
        if (Unit != null)
        {
            //Unit.OnPointerClick(eventData);
        }
        //_data.CurrentUnit = Unit;
        //_data.Event = GameEvent.Select;
    }

    public void ResetSelect()
    {
        (_select.enabled, Selected) = (false, false);
    }

    public void OnPointerEnter(PointerEventData eventData) => _focus.enabled = true; 

    public void OnPointerClick(PointerEventData eventData) => OnPointerClickEvent.Invoke(this);

    public void OnPointerExit(PointerEventData eventData) => _focus.enabled = false;

    //[Inject]
    //private void Construct(ISharedData data)
    //{
    //    _data = data;
    //}
}
