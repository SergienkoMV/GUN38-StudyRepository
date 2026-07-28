public enum UnitType
{
    Pawn = 1, //пешка
    Horse = 2,
    Rook = 3, //ладья (башня)
    Bishop = 4, //слон
    Qween = 5,
    King = 6
}

public enum Player
{
    WhitePlayer = 1,
    BlackPlayer = 2
}

public enum GameStatus
{
    Lock = 1,
    Select = 2,
    Move = 3,
    ConfirmMove
}

public enum GameEvent
{
    Empty = 0,
    Select = 1,
    Cancel = 2,
    SwitchMode = 3,
    VizualizationPeriod = 4,
    NewTurn = 5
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