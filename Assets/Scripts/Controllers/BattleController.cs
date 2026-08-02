using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class BattleController : MonoBehaviour
{
    private CellSettings _cellSettings; //Injected
    private InputControls.InputMapActions _controls;
    private ISharedData _data;
    public event Action<Cell> OnCellClicked;

    private Cell[] _cells;

    private void Awake()
    {
        _cells = FindObjectsOfType<Cell>();
        OnCellClicked += CellManagerOnCellClicked;
        
        for (int i = 0, iMax = _cells.Length; i < iMax; i++)
        {
            _cells[i].OnPointerClickEvent += OnCellClicked;
        }
    }

    private void CellManagerOnCellClicked(Cell cell)
    {
        cell.SetSelect(_cellSettings.Selected);
    }

    private void OnConfirm(InputAction.CallbackContext obj)
    {
        switch (_data.Status)
        {
            case GameStatus.UnitSelecting:
            case GameStatus.TargetSelecting:
                return;
            case GameStatus.ConfirmationAction:
                _data.Confirm();
                break;
            case GameStatus.Vizualization:
                break;
        }
    }
    private void OnCancel(InputAction.CallbackContext obj)
    {
        switch (_data.Status)
        {
            case GameStatus.UnitSelecting:
                return;
            case GameStatus.TargetSelecting:
                _data.Unselect();
                break;
            case GameStatus.ConfirmationAction:
            case GameStatus.Vizualization:
                break;
        }
    }

    [Inject]
    private void Construct(CellSettings cellSettings, ISharedData data, InputControls.InputMapActions controls)
    {
        _cellSettings = cellSettings;
        _controls = controls;
        _data = data;

        _controls.Confirm.started += OnConfirm;
        _controls.Cancel.started += OnCancel;
    }

    private void OnDestroy()
    {
        _controls.Confirm.started -= OnConfirm;
        _controls.Cancel.started -= OnCancel;
    }
}
