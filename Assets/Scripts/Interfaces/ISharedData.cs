using System.Collections.Generic;
using UnityEngine;

public interface ISharedData /*: MonoBehaviour*/
{
    bool Lock { get; set; }
    GameEvent Event { get; set; }
    GameStatus Status { get; set; }
    Unit CurrentUnit { get; set; }
    Cell TargetCell { get; set; }

    ICollection<Cell> Accessibles { get; }

    void Reset();
}
