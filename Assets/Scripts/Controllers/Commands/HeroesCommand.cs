using ModestTree;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
//using System.Diagnostics;


//интерфейс, описывающий метод void Interact(Cell cell), реализация которого должна обрабатывать взаимодействие игрока с игровым полем и регистрировать действия 
//допускается в рамках ТЗ: это может делать напрямую команда
//Здесь происходит инициализация поля. Для каждой клетки определяются соседи и их направления.

public class HeroesCommand : IGameplayCommand, IDisposable
{
    private readonly Cell[] _cells;
    private readonly ITurn _turn;
    private readonly ISharedData _data;
    private readonly Battlefield _battlefield;
    private CellSettings _cellSettings;
    private List<Cell> _cellsForMove = new List<Cell>();
    private List<Cell> _cellsForAttake = new List<Cell>();
    public List<Cell> CellsForMove { get => _cellsForMove; }

    private HeroesCommand(Cell[] cells, ITurn turn, ISharedData data, Battlefield battlefield, SignalBus signal, CellSettings cellSettings)
    {
        (_cells, _turn, _data, _battlefield, _cellSettings) = (cells, turn, data, battlefield, cellSettings);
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
                    return;
                }


                //cell.SetSelect();

                //todo hotfix order
                //Battlefield подсвечивает клетки, которые обнаруживаются здесь в Callback уже после
                _data.CurrentUnit = cell.Unit;
                FindAvailableCell(true); //пока непонятно что за метод
                if (_cellsForMove.IsEmpty())
                {
                    _data.CurrentUnit = null;
                    Debug.Log("There is not cells for move");
                }
                else
                {
                    _data.Status = GameStatus.TargetSelecting;
                    _data.Event = GameEvent.UnitSelected;
                }
                break;
            case GameStatus.TargetSelecting:
                //if (!_data.Accessibles.Contains(cell)) //Проверяем, что выбранная ячейка есть среди доступных
                if (!CellsForMove.Contains(cell))
                {
                    Debug.Log("can't select unaccessable cell");
                    break;   
                }

                if (cell.Unit != null)
                {
                    //todo сделать проверку фигур для рокировки
                    if (_turn.Current == cell.Unit.Team) return; //если выбран юнит той же команды. Это исключает возможность рокировки
                }

                if (CellsForMove.Contains(cell))
                {
                    Debug.Log("Ячейка есть среди допустимых");
                    _data.TargetCell = cell;
                    //нужно снять выделение, со всех ячеек, кроме целевой.
                    foreach (Cell curCell in CellsForMove)
                    {
                        if (curCell != cell)
                        {
                            curCell.ResetSelect();
                        }
                    }
                }
                else
                {
                    Debug.Log("You can't move there");
                    return;
                }

                _data.Status = GameStatus.ConfirmationAction;
                _data.Event = GameEvent.TargetSelected;
                ClearCellList();

                break;

            case GameStatus.ConfirmationAction:
                //Подтверждение выполняется на кнопку из экшенов, а не по клику на ячейку, по этому здесь ничего не происходт. //Возможно здесь уже можно ставить статус Lock.
                break;
            case GameStatus.Vizualization:
                //После подтверждения выполняется автоматическое перемещение фигруы и взаимодействие с полем не предусмотрено.
                break;
            default:
                break;



        }
    }

    public void ClearCellList()
    {
        _cellsForMove.Clear();
        _cellsForAttake.Clear();
    }

    private void FindAvailableCell(bool available)
    {
        Cell movecell;
        byte length = _data.CurrentUnit.Cell.Unit.Settings.Length;
        NeighbourType[] _typeArray = Enum.GetValues(typeof(NeighbourType)).Cast<NeighbourType>().Where(v => (_data.CurrentUnit.Settings.Sides & v) == v).ToArray();
        switch (_data.CurrentUnit.UnitType)
        {
            case UnitType.Pawn:
                //получить инфу, как ходит фигура
                //по правилу хождени получить список клеток

                var (moveSide, attackSideLeft, attackSideRight) = _data.CurrentUnit.Team == Team.WhitePlayer ? (NeighbourType.forward, NeighbourType.forwardLeft, NeighbourType.forwardRight) : (NeighbourType.back, NeighbourType.backwardLeft, NeighbourType.backwardRight);
                
                _battlefield.TryGet(_data.CurrentUnit.Cell, moveSide, out movecell);
                _cellsForMove.Add(movecell);
                if (!_data.CurrentUnit.Moved)
                {
                    _battlefield.TryGet(movecell, moveSide, out movecell);
                    _cellsForMove.Add(movecell);
                }
                _battlefield.TryGet(_data.CurrentUnit.Cell, attackSideLeft, out movecell);
                _cellsForAttake.Add(movecell);
                _battlefield.TryGet(_data.CurrentUnit.Cell, attackSideRight, out movecell);
                _cellsForAttake.Add(movecell);


                for (int i = 0; i < _cellsForMove.Count(); i++) 
                {
                    if (_cellsForMove[i].IsEmpty)
                    {
                        _cellsForMove[i].SetSelect(_cellSettings.Movable);
                    }
                    else
                    {
                        _cellsForMove.Remove(_cellsForMove[i]);
                        i--;
                    }
                }
                for (int i = 0; i < _cellsForAttake.Count(); i++ )
                {
                    if (!_cellsForAttake[i].IsEmpty)
                    {
                        _cellsForAttake[i].SetSelect(_cellSettings.Attakable);
                        _cellsForMove.Add(_cellsForAttake[i]);
                }
                    else
                    {
                            
                        _cellsForAttake.Remove(_cellsForAttake[i]);
                        i--;
                    }
                }
                break;
            case UnitType.Horse:
                //NeighbourType[] _typeArray = Enum.GetValues(typeof(NeighbourType)).Cast<NeighbourType>().Where(v => (_data.CurrentUnit.Settings.Sides & v) == v).ToArray();
                foreach (NeighbourType type in _typeArray)
                {
                    movecell = _data.CurrentUnit.Cell;
                    for (byte i = 0; i < length; i++)
                    {
                        //наверно нужно переделать метод, чтобы в сигнатуре movecell пристустовало 1 раз.
                        _battlefield.TryGet(movecell, type, out movecell);
                        if (movecell == null)
                        {
                            i = length;
                            continue;
                        }
                    }
                    if (movecell != null)
                    {
                        Cell tempCell;
                        if (type == NeighbourType.forward || type == NeighbourType.back)
                        {
                            
                            _battlefield.TryGet(movecell, NeighbourType.right, out tempCell);
                            if (tempCell != null)
                            {
                                _cellsForMove.Add(tempCell);
                            }
                            _battlefield.TryGet(movecell, NeighbourType.left, out movecell);
                            if (movecell != null)
                            {
                                _cellsForMove.Add(movecell);
                            }
                        }
                        else
                        {
                            _battlefield.TryGet(movecell, NeighbourType.forward, out tempCell);
                            if (tempCell != null)
                            {
                                _cellsForMove.Add(tempCell);
                            }
                            _battlefield.TryGet(movecell, NeighbourType.back, out movecell);
                            if (movecell != null)
                            {
                                _cellsForMove.Add(movecell);
                            }
                        }


                        if (movecell != null)
                        {
                            if (movecell.Unit != null)
                            {
                                if (movecell.Unit.Team != _turn.Current)
                                {
                                    _cellsForAttake.Add(movecell);
                                    _cellsForMove.Add(movecell);
                                }
                            }
                            else
                            {
                                _cellsForMove.Add(movecell);
                            }
                        }

                    }


                        //else if (movecell.Unit != null)
                        //{
                        //    if (movecell.Unit.Team != _turn.Current)
                        //    {
                        //        _cellsForAttake.Add(movecell);
                        //        _cellsForMove.Add(movecell);
                        //    }
                        //    i = length;
                        //    continue;
                        //}
                        //else
                        //{
                        //    _cellsForMove.Add(movecell);
                        //}
                }

                //Для описания общего алгоритма, можно сделать настройку для фигур, которая определяет, на какое расстояние они могут ходить,
                //в каких направлениях они могут ходить и сделать исключение для коня и пешки (все остальные ходят по сути по одной логике).
                //Для короля также нужно сделать проверку, что в соседней клетке нет чужого короля.
                //_data.Accessibles = _cellsForMove.ToList();
                //}
                //Если игрок черный, то найти клетку с другой стороны.
                //foreach (Cell cell in _cellsForMove)
                for (int i = 0; i < _cellsForMove.Count; i++)
                {
                    Cell cell = _cellsForMove[i];
                    if (cell.Unit != null)
                    {
                        if (cell.Unit.Team != _turn.Current)
                        {
                            _cellsForAttake.Add(cell);
                        }
                        else
                        {
                            _cellsForMove.Remove(cell);
                            i--;
                        }
                    }
                }

                break;
            default:
                //todo сделать считывание расстояния из настройки
                

                //todo сделать считывание направлений из настройки
                //NeighbourType[] _typeArray = new NeighbourType[] { NeighbourType.forward, NeighbourType.left, NeighbourType.right, NeighbourType.back};
                

                foreach (NeighbourType type in _typeArray)
                {
                    movecell = _data.CurrentUnit.Cell;
                    for (byte i = 0; i < length; i++)
                    {
                        //наверно нужно переделать метод, чтобы в сигнатуре movecell пристустовало 1 раз.
                        _battlefield.TryGet(movecell, type, out movecell);
                        if (movecell == null)
                        {
                            i = length;
                            continue;
                        } 
                        else if(movecell.Unit != null)
                        {
                            if (movecell.Unit.Team != _turn.Current)
                            {
                                _cellsForAttake.Add(movecell);
                                _cellsForMove.Add(movecell);
                            }
                            i = length;
                            continue;
                        }
                        else
                        {
                            _cellsForMove.Add(movecell);
                        }                       
                    }
                }
                break;
        }
        foreach (Cell cell in _cellsForMove)
        {
            cell.SetSelect(_cellSettings.Movable);
        }
        foreach (Cell cell in _cellsForAttake)
        {
            cell.SetSelect(_cellSettings.Attakable);
        }
        //List<Cell> cells = (_data.Accessibles).ToList<Cell>();
        //Предположительная реализация
        //Метод вызывается, когда выбрана фигура
        //Для фигуры считывается 
        //foreach (Cell cell in cells)
        //{
        //    cell.SetEnable();
        //}
    }

    public void Dispose()
    {
        //throw new NotImplementedException();
    }

    private void Log(string message)
    {
        Debug.Log(message);
    }
}
