using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Battlefield : IDisposable
{
    private IGameplayCommand _command;
    private readonly CellSettings _cellSettings;
    private readonly ISharedData _data;
    
    private Cell[] _cells;

    public void Dispose()
    {
        throw new NotImplementedException();
    }
}
