using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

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
    }

    private void Callback()
    {
        //_data.CurrentUnit.Cell.ResetSelect();
        //foreach (var cell in _cells)
        //{
        //    cell.ResetSelect();
        //}

        if (_data.Status == GameStatus.UnitSelecting && _data.CurrentUnit != null)
        {
            _data.CurrentUnit.Cell.SetSelect(_cellSettings.Selected);
            if (_data.TargetCell == null || _data.TargetCell != _data.CurrentUnit.Cell)
            {
                _data.TargetCell = _data.CurrentUnit.Cell;
            }
            else
            {
                _data.TargetCell.ResetSelect();
            }
        }
        else
        {
            Debug.Log("Select unit");
        }
    }

    public void Dispose()
    {
        for (int i = 0, iMax =  _cells.Length; i < iMax; i++)
        {
            _cells[i].OnPointerClickEvent -= OnCellClicked;
        }
    }

    private readonly struct CellNeighbour : IEquatable<CellNeighbour> //реализуем для того, чтобы в словаре можно было находить совпадения по ключам
    {
        private readonly NeighbourType _type;
        private readonly Cell _value;

        public CellNeighbour(NeighbourType type, Cell value) => (_type, _value) = (type, value);

        public bool Equals(CellNeighbour other) => _type == other._type && Equals(_value, other._value); //Здесь не понял для чего мы сравниваем текущую ячейку с переданной? По идее всегда будет false кроме случая, если передать саму себя

        public override bool Equals(object obj) => obj is CellNeighbour other && Equals(other);

        public override int GetHashCode() => unchecked(HashCode.Combine(_type, _value) - 13);
    }
}
