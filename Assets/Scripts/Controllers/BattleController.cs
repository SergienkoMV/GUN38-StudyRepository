using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class BattleController : MonoBehaviour
{
    private CellSettings _cellSettings; //Injected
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

    [Inject]
    private void Construct(CellSettings cellSettings)
    {
        _cellSettings = cellSettings;
    }
}
