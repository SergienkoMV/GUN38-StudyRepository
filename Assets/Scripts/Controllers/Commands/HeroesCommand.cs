using System;
using UnityEngine;
using Zenject;
//using System.Diagnostics;

public class HeroesCommand : IGameplayCommand, IDisposable
{
    private readonly Cell[] _cells;
    private readonly ITurn _turn;
    private readonly ISharedData _data;
    private readonly Battlefield _battlefield;

    private HeroesCommand(Cell[] cells, ITurn turn, ISharedData data, Battlefield battlefield, SignalBus signal)
    {
        (_cells, _turn, _data, _battlefield) = (cells, turn, data, battlefield);
        foreach (var cell in cells)
        {
            cell.OnClicked += Interact;
        }
        signal.Subscribe<GameEvent>(Callback);
    }

    private void Callback(GameEvent arg)
    {

    }

    public void Interact(Cell cell)
    {
        if (cell == null)
        {
            Log("cell can't be null");
            return;
        }
        var selected = _data.CurrentUnit != null;
        if (selected && cell.Unit == _data.CurrentUnit) //на самом деле это любое повторное нажатие на юнита??? Не на клетку???
        {
            Log("can't double click from once cell");
            return;
        }

        switch (_data.Status)
        {
            case GameStatus.UnitSelecting:
                if (cell.IsEmpty || cell.Unit.Team != _turn.Current)
                {
                    Log("can't select empty cell or enemy unit");
                    break;
                }
                _data.CurrentUnit = cell.Unit;
                _data.Status = GameStatus.TargetSelecting;
                _data.Event = GameEvent.UnitSelected;
                //todo hotfix order
                //Battlefield подсвечивает клетки, которые обнаруживаются здесь в Callback уже после
                FindAvailableCell(true); //пока непонятно что за метод
                break;
            case GameStatus.TargetSelecting:
                if (!_data.Accessibles.Contains(cell))
                {
                    Log("can't select unaccessable cell");
                    break;   
                }
                _data.TargetCell = cell;
                _data.Status = GameStatus.ConfirmationAction;
                _data.Event = GameEvent.TargetSelected;
                break;
        }
    }

    private void FindAvailableCell(bool available)
    {

    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }

    private void Log(string message)
    {
        Debug.Log(message);
    }
}
