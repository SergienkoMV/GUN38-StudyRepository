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
    Empty = 0,
    NewTurn = 1, //произошла смена игрока
    UnitSelected = 2, //выбран юнит, которым будем ходить
    TargetSelected = 3, //выбрана цель, куда будем ходить
    ActionConfirmed = 4 //подверждено действие, здесь запускается анимациия и по окончанию устанавливается NewTurn

    //Empty = 0,
    //Select = 1,
    //Cancel = 2,
    ////SwitchMode = 3,
    //VizualizationPeriod = 4,
    //NewTurn = 5
}

public enum NeighbourType
{
    forward,
    forwardLeft,
    forwardRight,
    left,
    right,
    backwardLeft,
    backwardRight,
    top
    //ltop,
    //rtop,
    //bottom,
    //lbottom,
    //rbottom
}