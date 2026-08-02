using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class Unit : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private UnitType _unitType;
    [SerializeField]
    private Team _team;
    [SerializeField]
    private float _speed;

    private Cell[] _cells;
    private CellSettings _cellSettings; //Injected
    private ISharedData _data; //Injected
    public event Action OnMoveEndCallback;

    public Cell Cell { get; set; }
    public Team Team { get => _team; set => _team = value; }
    public float MoveSpeed { get => _speed; }

    public VisualUnit Visual { get; private set; }

    private void Awake()
    {
        Visual = GetComponent<VisualUnit>();
    }

    private void Start()
    {
        SetUnitColor(_team);
        SetNearestCell();

    }

    private void SetUnitColor(Team team)
    {
        Renderer renderer = GetComponentInChildren<Renderer>();
        if (_team == Team.WhitePlayer)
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
        //_cells = FindObjectsOfType<Cell>();
        float distance = 0f;
        float previouseDistanse = 1000f;
        for (int i = 0, iMax = _cells.Length; i < iMax; i++)
        {
            distance = (this.transform.position - _cells[i].transform.position).magnitude;
            //Debug.Log(this.name + "Distance: " + distance);
            if (Cell == null || previouseDistanse > distance)
            {
                Cell = _cells[i];
                previouseDistanse = distance;
            }
        }
        Cell.Unit = this;
        //Debug.Log("Cell: " + Cell + " Unit: " + Cell.Unit);
    }

    public void Move(Cell cell)
    {
        
        StartCoroutine(OnMove(cell));
    }

    // перемещает юнита с равномерной скоростью на указанную клетку и запоминает её
    private IEnumerator OnMove(Cell cell)
    {
        var source = transform;
        var start = source.position;
        var end = cell.transform.position;
        var time = Vector3.Distance(start, end) / _speed;
        var delta = 0f;
        while (delta < time)
        {
            source.position = Vector3.Lerp(start, end, delta / time);
            delta += Time.deltaTime;
            yield return null;
        }
        Cell = cell;
        OnMoveEndCallback?.Invoke();
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        Cell.OnPointerEnter(eventData);
    }

    //public void OnPointerClick(PointerEventData eventData) => Cell.OnPointerClick(eventData);
    public void OnPointerClick(PointerEventData eventData)
    {
        //_carrentCell.OnPointerClickEvent(_carrentCell); //нужно реализовать метод у ячейки

        Debug.Log("[Current Event] " + _data.Event); //удалить
        Debug.Log("[Current Status] " + _data.Status); //удалить



        if (_data.Lock) return; //будет ли использоваться данный статус при игре за одним компом?

        if (_data.CurrentUnit == null)
        {
            _data.CurrentUnit = this;
            _data.Status = GameStatus.Lock;
            _data.Event = GameEvent.NewTurn;

        }
        else if (_data.CurrentUnit == this)
        {
            _data.CurrentUnit = null;
            _data.Status = GameStatus.UnitSelecting;
            _data.Event = GameEvent.Empty; //возможно будет переводить ход на другого игрока, тогда надо будет дополнительный статус добавить
            
            
        }
        //Debug.Log(_playerData.Event);
        //Debug.Log(_playerData.Status);
        Debug.Log("[Current Unit: ]" + _data.CurrentUnit);
        Cell.OnPointerClick(eventData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Cell.OnPointerExit(eventData);
    }

    [Inject]
    private void Construct(CellSettings cellSettings, ISharedData data, Cell[] cells/*, UnitGameSettings settings*/)
    {
        _cellSettings = cellSettings;
        _data = data;
        _cells = cells;
        //Settings = settings;
    }
}
