using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class EventExtentions
{
    public static void NextTurn(this ISharedData data)
    {
        data.Reset();
        data.CurrentUnit = null;
        data.Status = GameStatus.UnitSelecting;
        data.Event = GameEvent.NewTurn;
    }

    public static void Unselect(this ISharedData data)
    {
        data.Reset();
        data.CurrentUnit = null;
        data.Status = GameStatus.UnitSelecting;
        data.Event = GameEvent.Empty;
    }

    public static void Confirm(this ISharedData data) //Проверить, по заданию, обязательно ли подтверждение и если нет, то убрать его
    {
        data.Reset(); //наверно здесь нужно по другому
        if (!data.CurrentUnit.Moved)
        {
            data.CurrentUnit.Moved = true;
        }
        
        data.Status = GameStatus.Vizualization;
        data.Event = GameEvent.Confirmed;
    }
}
