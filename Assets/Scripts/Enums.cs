public enum UnitType
{
    Pawn = 1, //пешка
    Horse = 2,
    Rook = 3, //ладья (башня)
    Bishop = 4, //слон
    Qween = 5,
    King = 6
}

public enum Team
{
    WhitePlayer = 1,
    BlackPlayer = 2
}

public enum GameStatus
{
    Lock = 0,
    UnitSelecting = 1, // выбираем юнита, которым будем ходить
    TargetSelecting = 2, //выбираем цель для перемещения юнита
    ConfirmationAction = 3, //подтверждаем ход
    Vizualization = 4 //выполняем перемещение
    //Lock = 1,
    //Select = 2,
    //Move = 3,
    //ConfirmMove
}

public enum GameEvent
{
    //Предположительно нужно переделать на:
    //0. Пусто - такое не должно в общем случае возникать
    //1. Select (или Click) - когда нажимаем мышкой на поле / юнита, в зависимости от статуса будет по разному обрабатываться
    //2. Cancel - когда нажимаем Esc. Отменяет выбор юнита или действия, если требуется подтверждение
    //3. Confirm - когда нажимаем Enter (Confirm в экшенах).
    //4. Visualization - наверно как событие не нужно, после Confirm все блокируется, пока не будет выполнена визуализация, по окончанию меняется игрок
    //5. NewTurn - ход перешел другому игроку
    //Empty = 0,
    //NewTurn = 1, //произошла смена игрока
    //UnitSelected = 2, //выбран юнит, которым будем ходить
    //TargetSelected = 3, //выбрана цель, куда будем ходить
    //ActionConfirmed = 4 //подверждено действие, здесь запускается анимациия и по окончанию устанавливается NewTurn

    Empty = 0,
    UnitSelected = 1,
    Cancel = 2,
    TargetSelected = 3,
    //SwitchMode = 3,
    Confirmed = 4,
    NewTurn = 5
}

[System.Flags]
public enum NeighbourType
{
    forward = 1 << 0,
    forwardLeft = 1 << 1,
    forwardRight = 1 << 2,
    left = 1 << 3,
    right = 1 << 4,
    back = 1 << 5,
    backwardLeft = 1 << 6,
    backwardRight = 1 << 7
}