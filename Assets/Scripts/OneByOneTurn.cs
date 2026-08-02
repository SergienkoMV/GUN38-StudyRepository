using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OneByOneTurn : ITurn 
{
    private Team _current = Team.WhitePlayer;

    OneByOneTurn(List<Team> teams)
    {

    }

    public Team Current { get => _current; set => _current = value; }
}
