using System;
using System.Collections;
using UnityEngine;
using Zenject;


//блокирует управление на время визуализации хода, а также занимается визуализацией хода и обработкой результатов 
public class PlayerController : MonoBehaviour
{
    //private SignalBus _signal; //Injected
    private ISharedData _data; //Injected

    private GameStatus _previouseStatus;

    private void Start()
    {
        
    }

    private void StartPlay(GameEvent arg)
    {
        switch (arg)
        {
            //case GameEvent.NewTurn:
            //case GameEvent.SelectUnit:
            //case GameEvent.SelectTarget:
            //    return;
            case GameEvent.Confirmed:
                //_previouseStatus = _data.Status;
                Debug.Log("Движ");
                StartCoroutine(Visualization());
                break;
            default:
                return;
        }
    }

    private IEnumerator Visualization()
    {
        //todo дождаться следующего хода, чтобы запускать новые оповещения постфактум. Непонятно почему так.
        yield return null;
        _data.Status = GameStatus.Lock;
        var movingUnit = _data.CurrentUnit;
        //switch (_previouseStatus)
        //{

        //case GameStatus.ConfirmationAction:
        //    if (destination.Visual != null)
        //    {
        //        destination.Visual.StartAnimation(AnimationTriggerType.Move));
        //        StartCoroutine(OnMove(destination, _data.TargetCell));
        //        yield break;
        //    }
        //    destination.transform.position = _data.TargetCell.Center;
        //    NewBind(_data.TargetCell, destination);
        //    OnEndPlay();
        //    break;
        //case GameStatus.Vizualization: //здесь предполагалось, что может быть перемещение, а может быть атака. У нас нет такого разделения

        //default:
        //    throw new ArgumentOutOfRangeException();
        //}
        if (movingUnit.Visual != null)
        {
            //Если у юнита есть анимация, здесь можем ее вызвать
            //movingUnit.Visual.StartAnimation(AnimationTriggerType.Move));
            StartCoroutine(OnMove(movingUnit, _data.TargetCell));
            yield break;
        }
        else
        {
            movingUnit.transform.position = _data.TargetCell.transform.position;
            NewBind(_data.TargetCell, movingUnit);
            OnEndPlay();
        }

        //break;

    }

    private IEnumerator OnMove(Unit movingUnit, Cell cell)
    {
        var source = movingUnit.transform;
        var start = source.position;
        var end = cell.Center; //свойство не реализовано
        var time = Vector3.Distance(start, end) / movingUnit.MoveSpeed;
        var delta = 0f;
        while(delta < time)
        {
            source.position = Vector3.Lerp(start, end, delta/time);
            delta += Time.deltaTime;
            yield return null;
        }
        NewBind(cell, movingUnit);
        OnEndPlay();
    }

    private void NewBind(Cell cell, Unit unit)
    {
        if (!cell.IsEmpty && cell.Unit.Team != unit.Team)
        {
            //если ячейка занята, нужно "съесть" фигуру, которая стоит в целевой ячейке и выполнить отвязку.
            DestroyUnit(cell.Unit);
            //Debug.LogError("Rebind busy cell ", cell);
        }
        
        cell.Unit = unit;
        unit.Cell.Unit = null;
        //unit.Cell = null;
        unit.Cell = cell;

    }
    private void OnEndPlay()
    {
        //передать ход
        //if (_previouseStatus is GameStatus.Vizualization) 
        //{
            
        //}
        _data.NextTurn();
    }

    private void DestroyUnit(Unit unit)
    {
        //todo реализовать перемещение в битые фигуры. Как вариант запустить particle effect
        unit.gameObject.active = false;
    }

    [Inject]
    private void Construct(SignalBus signal, ISharedData data)
    {
        //_signal = signal;
        Debug.Log("asd");
        _data = data;
        signal.Subscribe<GameEvent>(StartPlay);
    }
}
