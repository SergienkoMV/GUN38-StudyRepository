using UnityEngine;

public class ISharedData : MonoBehaviour
{
    bool Lock { get; set; }
    GameEvent Event { get; set; }
    GameStatus Status { get; set; }
    public Unit CurrentUnit { get; set; }
    Cell TargetCell { get; set; }
}
