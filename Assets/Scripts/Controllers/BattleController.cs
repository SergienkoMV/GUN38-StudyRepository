using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class BattleController : MonoBehaviour
{
    private CellSettings _cellSettings; //Injected
    private InputControls _controls; //Injected
    private ISharedData _data; //Injected
    private Cell[] _cells; //Injected
    [Inject]
    private IGameplayCommand _command;

    public event Action<Cell> OnCellClicked;

    //[Inject]
    //private HeroesCommand _command;

    //public BattleController(IGameplayCommand command)
    //{
    //    _command = command;
    //}

    private void Awake()
    {
        //_cells = FindObjectsOfType<Cell>();
        //OnCellClicked += CellManagerOnCellClicked;
        
        //for (int i = 0, iMax = _cells.Length; i < iMax; i++)
        //{
        //    _cells[i].OnPointerClickEvent += OnCellClicked;
        //}
        Debug.Log("Событие: " + _data.Event + ", status: " + _data.Status);
    }

    //private void CellManagerOnCellClicked(Cell cell)
    //{
    //    cell.SetSelect(_cellSettings.Selected);
    //}

    private void OnConfirm(InputAction.CallbackContext obj) //это то что происходит по нажатию на кнопку Confirm, созданную в InputManager
    {
        Debug.Log("OnConfirm");
        switch (_data.Status)
        {
            case GameStatus.UnitSelecting:
            case GameStatus.TargetSelecting:
                return;
            case GameStatus.ConfirmationAction:
                _data.Confirm();
                break;
            case GameStatus.Vizualization:
                //обрабатывается в классе PlayerController - анимация перемещения
                break;
        }
    }

    private void OnCancel(InputAction.CallbackContext obj) //это то что происходит по нажатию на кнопку Cancel, созданную в InputManager
    {
        Debug.Log("Is cancel");
        switch (_data.Status)
        {
            case GameStatus.UnitSelecting:
                return;
            case GameStatus.TargetSelecting:
                _data.Status = GameStatus.UnitSelecting;
                _data.Event = GameEvent.Empty;
                _data.Unselect(); //Сейчас в BattleField происходит очшение ячеек при установке статуса UnitSelecting
                _command.ClearCellList();
                break;
            case GameStatus.ConfirmationAction:
                _data.Status = GameStatus.TargetSelecting;
                _data.Event = GameEvent.UnitSelected;
                _command.Interact(_data.CurrentUnit.Cell); 
                //отменить 
                break;
            case GameStatus.Vizualization:
                //обрабатывается в классе PlayerController - анимация перемещения
                break;
        }
    }

    [Inject]
    private void Construct(/*IGameplayCommand command, Battlefield battlefield,*/ CellSettings cellSettings, ISharedData data, InputControls controls, Cell[] cells/*, HeroesCommand command*/)
    {
        //_battlefield.OnCellClicked += _command.Interact //метод судя по всему был перенесен в HeroesCommand
        _cellSettings = cellSettings;
        _controls = controls;
        _data = data;
        _cells = cells;
        //_command = command;
        


        _controls.InputMap.Confirm.started += OnConfirm;
        _controls.InputMap.Cancel.started += OnCancel;
    }

    private void OnDestroy()
    {
        _controls.InputMap.Confirm.started -= OnConfirm;
        _controls.InputMap.Cancel.started -= OnCancel;
    }
}
