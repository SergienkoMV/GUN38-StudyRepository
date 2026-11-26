using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;


//реализует логику подсветки клеток,
//проводит первичную инициализацию, выстраива€ граф пол€ и св€зыва€ клетки с фишками/фигурами,
//кроме того может предоставл€ть API дл€ обнаружени€ соседних клеток (если эта логика не будет реализована внутри класса Cell) 
public class Battlefield : /*MonoBehaviour, */IDisposable
{
    private IGameplayCommand _command;
    private readonly CellSettings _cellSettings;
    private readonly ISharedData _data;
    private readonly Dictionary<CellNeighbour, Cell> _neighbours;
    private Cell[] _cells;
    private SignalBus _signal;

    public event Action<Cell> OnCellClicked;

    public Battlefield(SignalBus signal, ISharedData data, CellSettings cellSettings, Cell[] cells)
    {
        (_data, _cellSettings) = (data, cellSettings);
        _signal = signal;
        _cells = cells;
        _signal.Subscribe<GameEvent>(Callback);

        #region Find and Init
        //_cells = Object.FindObectsOfType<Cell>(); //список всех €чеек уже есть на входе
        _neighbours = new Dictionary<CellNeighbour, Cell> (_cells.Length * 8) ;
        var positions = Array.ConvertAll(_cells, t => t.transform.position); //получаем массив трансформов вместо €чеек.
        var distance = 0f;
        for (int i = 0, iMax = _cells.Length; i < iMax; i++)
        {
            _cells[i].OnPointerClickEvent += OnCellClicked;

            //#if UNITY_EDITOR
            //            _cells[i].OnPointerClickEvent += DebugOnPointerClick; //видимо должен быть реализован отдельный метод
            //#endif

            for (int j = 0, jMax = _cells.Length; j < jMax; j++)
            {
                if (i == j) continue;
                var source = positions[i];
                var destination = positions[j];
                var forward = destination.z.CompareTo(source.z);
                var right = destination.x.CompareTo(source.x);
                var type = (forward, right) switch
                {
                    (1, 1) => NeighbourType.forwardRight,
                    (1, 0) => NeighbourType.forward,
                    (1, -1) => NeighbourType.forwardLeft,
                    (0, 1) => NeighbourType.right,
                    (0, -1) => NeighbourType.left,
                    (-1, 1) => NeighbourType.backwardRight,
                    (-1, 0) => NeighbourType.back,
                    (-1, -1) => NeighbourType.backwardLeft,
                    _ => default
                };

                var key = new CellNeighbour(type, _cells[i]); //создаем экземпл€р структуры и заполн€ем
                var check = _neighbours.TryGetValue(key, out var cell) ? Vector3.Distance(source, cell.transform.position) : float.MaxValue;
                distance = Vector3.Distance(source, destination);
                if (distance < check)
                {
                    _neighbours[key] = _cells[j];
                }
            }

            //здесь выполн€лась прив€зка €чеек к юнитам.
        }

        #endregion
    }

    public void TryGet(Cell source, NeighbourType neighbourtype, out Cell cell)
    {
        var data = new CellNeighbour(neighbourtype, source); //структура CellNeighbour описана в конце класса
        _neighbours.TryGetValue(data, out cell);
    }

    private void Callback()
    {
        //_data.CurrentUnit.Cell.ResetSelect();
        //foreach (var cell in _cells)
        //{
        //    cell.ResetSelect();
        //}

        //ѕровер€ем статус
        //≈сли статус UnitSelecting, все €чейки очищены от выделени€
        //≈сли статус TargetSelecting, €чейка с выбранным юнитом подсвечиваетс€ синим, пустые €чейки, в которые можно походить выдел€ютс€ зеленым, €чейки с юнитами, которых можно атаковать выдел€ютс€ красным
        //≈сли статус ConfirmationAction, выделена клетка выбранна€ дл€ хода подсвечиваетс€ красным
        //≈сли статус Vizualization, все €чейки очищены от выделени€.

        switch (_data.Status)
        {
            case GameStatus.UnitSelecting:
                foreach(Cell cell in _cells) //веро€тно нужно продублировать в Vizualization. «десь так же нужно, дл€ случа€ отмены выбора фигуры
                {
                    cell.ResetSelect();
                }
                break;
            case GameStatus.TargetSelecting:
                _data.CurrentUnit.Cell.SetSelect(_cellSettings.Selected);
                break;
            case GameStatus.ConfirmationAction:
                break;
            case GameStatus.Vizualization:
                break;
        }

        //if (_data.Status == GameStatus.UnitSelecting && _data.CurrentUnit != null)
        //{
        //    _data.CurrentUnit.Cell.SetSelect(_cellSettings.Selected);
        //    if (_data.TargetCell == null || _data.TargetCell != _data.CurrentUnit.Cell)
        //    {
        //        _data.TargetCell = _data.CurrentUnit.Cell;
        //    }
        //    else
        //    {
        //        _data.TargetCell.ResetSelect();
        //    }
        //}
        //else
        //{
        //    Debug.Log("Select unit");
        //}
    }

    public void Dispose()
    {
        for (int i = 0, iMax =  _cells.Length; i < iMax; i++)
        {
            _cells[i].OnPointerClickEvent -= OnCellClicked;
        }
    }

    private readonly struct CellNeighbour : IEquatable<CellNeighbour> //реализуем дл€ того, чтобы в словаре можно было находить совпадени€ по ключам
    {
        private readonly NeighbourType _type;
        private readonly Cell _value;

        public CellNeighbour(NeighbourType type, Cell value) => (_type, _value) = (type, value); //конструктор, принимает на вход тип соседства и €чейку

        public bool Equals(CellNeighbour other) => _type == other._type && Equals(_value, other._value); //«десь не пон€л дл€ чего мы сравниваем текущую €чейку с переданной? ѕо идее всегда будет false кроме случа€, если передать саму себ€

        public override bool Equals(object obj) => obj is CellNeighbour other && Equals(other);

        public override int GetHashCode() => unchecked(HashCode.Combine(_type, _value) - 13);
    }
}
