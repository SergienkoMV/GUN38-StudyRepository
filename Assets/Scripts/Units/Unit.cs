using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Unit : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private UnitType _unitType;
    [SerializeField]
    private Player _player;
    private Cell[] _cells;

    public Cell Cell { get; set; }

    private void Start()
    {
        SetUnitColor(_player);
        SetNearestCell();
    }

    private void SetUnitColor(Player player)
    {
        Renderer renderer = GetComponentInChildren<Renderer>();
        if (_player == Player.WhitePlayer)
        {
            renderer.material.color = Color.white;
        }
        else
        {
            renderer.material.color = Color.black;
        }
    }

    private void SetNearestCell()
    {
        _cells = FindObjectsOfType<Cell>();
        float distance = 0f;
        float previouseDistanse = 1000f;
        for (int i = 0, iMax = _cells.Length; i < iMax; i++)
        {
            distance = (this.transform.position - _cells[i].transform.position).magnitude;
            if (Cell == null || previouseDistanse > distance)
            {
                Cell = _cells[i];
                previouseDistanse = distance;
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData) => Cell.OnPointerClick(eventData);
}
