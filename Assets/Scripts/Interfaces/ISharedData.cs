using System.Collections.Generic;
using UnityEngine;

public interface ISharedData /*: MonoBehaviour*/
{
    bool Lock { get; set; }
    GameEvent Event { get; set; }
    GameStatus Status { get; set; } //подумать, может быть можем оставить либо статус, либо событие
    Unit CurrentUnit { get; set; }
    Cell TargetCell { get; set; }

    public ICollection<Cell> Accessibles { get; }

    void Reset();
}
