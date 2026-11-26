using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class HotSitSharedData : ISharedData
{
    [Inject]
    private readonly SignalBus _signal;
    private bool _lock;
    private GameStatus _status = GameStatus.UnitSelecting;
    private GameEvent _event = GameEvent.NewTurn;

    bool ISharedData.Lock {
        get => _lock;
        set
        {
            if (_lock == value) return;
            _lock = value;
            _signal.Fire(_status); //в примере сипользовался еще и статус разблокировно и возврщался либо статус заблокирова либо разблокировано
        }
    }

    public Unit CurrentUnit { get; set; }
    public Cell TargetCell { get; set; }

    public GameEvent Event
    {
        get => _event;
        set
        {
            Debug.Log(_event == value ? $"<b>[{nameof(GameEvent)}]</b> : <u>REPEAD</u> event: <b>{value}</b>" : $"<b>[{nameof(GameEvent)}]</b> : new event: <b>{value}</b>");
            _event = value;
            _signal.Fire(value);
        }
    }
    public GameStatus Status
    {
        get => _status;
        set
        {
            Debug.Log(_status == value ? $"<b>[{nameof(GameEvent)}]</b> : <u>REPEAD</u> status: <b>{value}</b>" : $"<b>[{nameof(GameEvent)}]</b> : new status: <b>{value}</b>"); //проверить почему в Статусе выводится сообщене о событи
            _status = value;
            //_signal.Fire(value);
        }
    }

    public ICollection<Cell> Accessibles { get; set; }
        //get 
        //{
            
        //    List<Cell> cells = new List<Cell>();
        //    cells.Add(new Cell());
        //    return cells;
        //}
        //set
        //{
        //    cells = value;
        //}
    //}

    public void Reset()
    {
        //Здесь нужно сбросить выделение клеток. Для этого нужно для каждой ячекеки из списка доступных вызвать метод ResetSelect.

        //CurrentUnit.Cell = null;
        //CurrentUnit = null;
    }
}
