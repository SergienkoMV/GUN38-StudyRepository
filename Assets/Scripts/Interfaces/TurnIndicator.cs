using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TurnIndicator : MonoBehaviour
{
    private ITurn _turn; //Injected

    private (Team team, Image icon, Image arrow) _leftPlayer;
    private (Team team, Image icon, Image arrow) _rightPlayer;

    [SerializeField]
    private Image _leftIcon;
    [SerializeField]
    private Image _leftArrow;

    [SerializeField, Space(15f)]
    private Image _rightIcon;
    [SerializeField]
    private Image _rightArrow;

    [SerializeField, Space(15f), Range(.1f, 2f)]
    private float _diableScale = .7f;
    [SerializeField, Range(0f, 1f)]
    private float _disableAlpha = .3f;

    private ISharedData _data;

    private void Start()
    {
        SetupIcon();
    }

    private void Callback(GameEvent arg)
    {
        switch (arg)
        {

            case GameEvent.NewTurn:
                if (_data.Lock)
                {
                    _data.Lock = false;
                }
                //if (_data.Status is not GameStatus.Lock)
                //{
                //    Debug.LogError("Game dosn't lock. Turn is cann't be changing");
                //    return;
                //}
                //todo sync
                _turn.Next();
                Debug.Log("_turn = " + _turn.Current);
                break;
            default:
                return;
        }
        SetupIcon();
    }

    private void SetupIcon()
    {
        var (enable, disable) = _leftPlayer.team == _turn.Current ? (_leftPlayer, _rightPlayer) : (_rightPlayer, _leftPlayer);
        enable.arrow.enabled = true;
        enable.icon.transform.localScale = Vector3.one;
        //enable.icon.color.a = 1f; //new Color(1f, 1f, 1f, 1f);
        Color ec = enable.icon.color;
        ec.a = 1f;

        disable.arrow.enabled = false;
        disable.icon.transform.localScale = Vector3.one * _diableScale;
        //disable.icon.color = new Color(1f, 1f, 1f, _disableAlpha);
        Color dc = disable.icon.color;
        dc.a = _disableAlpha;
    }

    [Inject]
    private void Construct(SignalBus signal, ITurn turn, TurnPanelSettings Settings, ISharedData data)
    {
        _turn = turn;
        signal.Subscribe<GameEvent>(Callback);
        _data = data;

        //Initialization
        //todo пока просто два первый сеттинга автоматом
        //var (left, right) = (Settings[Team.WhitePlayer], Settings[Team.BlackPlayer]); //18^54
        _leftPlayer = (Team.WhitePlayer/*left.Team*/, _leftIcon, _leftArrow);
        _rightPlayer = (Team.BlackPlayer/*right.Team*/, _rightIcon, _rightArrow);
    }
}
