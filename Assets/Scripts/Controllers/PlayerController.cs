using IngameDebugConsole;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class PlayerController : MonoBehaviour
{
    private SignalBus _signal; //Injected
    private ISharedData _data; //Injected

    private GameStatus _previouseStatus;

    private void StartPlay(GameEvent arg)
    {
        switch (arg)
        {
            //case GameEvent.NewTurn:
            //case GameEvent.SelectUnit:
            //case GameEvent.SelectTarget:
            //    return;
            case GameEvent.ActionConfirmed:
                _previouseStatus = _data.Status;
                StartCoroutine(Visualization());
                break;
            default:
                return;
        }
    }

    private IEnumerator Visualization()
    {
        //todo дождатьс€ следующего хода, чтобы запускать новые оповещени€ постфактум. Ќепон€тно почему так.
        yield return null;
        _data.Status = GameStatus.Lock;
        var destination = _data.CurrentUnit;
        switch (_previouseStatus)
        {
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
            case GameStatus.Vizualization: //здесь предполагалось, что может быть перемещение, а может быть атака. ” нас нет такого разделени€

            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private IEnumerator OnMove(Unit destination, Cell cell)
    {
        var source = destination.transform;
        var start = source.position;
        var end = cell.Center.position; //свойство не реализовано
        var time = Vector3.Distance(start, end) / destination.MoveSpeed;
        var delta = 0f;
        while(delta < time)
        {
            source.position = Vector3.Lerp(start, end, delta/time);
            delta += Time.deltaTime;
            yield return null;
        }
        NewBind(cell, destination);
        OnEndPlay();
    }

    private void NewBind(Cell cell, Unit unit)
    {
        if (!cell.IsEmpty)
        {
            Debug.LogError("Rebind busy cell ", cell);
        }
        cell.Unit = unit;
        unit.Cell.Unit = null;
        unit.Cell = null;
    }
    private void OnEndPlay()
    {
        //передать ход
        if (_previouseStatus is GameStatus.Vizualization) 
        {
            _data.NextTurn();
        }
    }

    [Inject]
    private void Construct(SignalBus signal, ISharedData data)
    {
        _signal = signal;
        _data = data;
        signal.Subscribe<GameEvent>(StartPlay);
    }
}
