public interface ITurn
{

    public Team Current { get; set; }

    public void Next()
    {
        Current = Current == Team.WhitePlayer ? Team.BlackPlayer : Team.WhitePlayer;
    }
}
