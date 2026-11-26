using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField]
    private MeshRenderer _focus;
    [SerializeField]
    private MeshRenderer _select;
    
    private ISharedData _data; //Injected
    private ITurn _turn; //Injected
    private CellSettings _cellSettings; //Injected
    //private IGameplayCommand _command;

    public Unit Unit { get; set; }
    public bool IsEmpty => Unit == null;
    public bool Selected { get; set; }

    public event Action<Cell> OnPointerClickEvent;
    public event Action<Cell> OnClicked;

    public Vector3 Center
    {
        get
        {
            MeshFilter mf = GetComponent<MeshFilter>();
            
            Vector3 pos = new Vector3 (mf.sharedMesh.bounds.center.x, mf.sharedMesh.bounds.max.y, mf.sharedMesh.bounds.center.z);
            return transform.TransformPoint(pos);
        }
    }

    public void SetSelect(Material material)
    {
        
        (_select.enabled, _select.material, Selected) = (true, material, true);
        if (Unit != null)
        {
            //Unit.OnPointerClick(eventData);
        }
        //_data.CurrentUnit = Unit;
        //_data.Event = GameEvent.Select;
    }

    public void SetEnable()
    {
        (_focus.enabled, _focus.material) = (true, _cellSettings.Movable);
    }

    public void ResetSelect()
    {
        (_select.enabled, Selected) = (false, false);
    }

    public void OnPointerEnter(PointerEventData eventData) => _focus.enabled = true; 

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_data.Lock) return; //будет ли использоваться данный статус при игре за одним компом?
        this.OnClicked?.Invoke(this); //Подписка в HeroesCommand, на метод Interact
        //_carrentCell.OnPointerClickEvent(_carrentCell); //нужно реализовать метод у ячейки

        Debug.Log("[Current Event] " + _data.Event); //удалить
        Debug.Log("[Current Status] " + _data.Status); //удалить

        //Перенесно в HeroesCommand
        //switch (_data.Status)
        //{
        //    case GameStatus.UnitSelecting:
        //        if (this.Unit == null || _turn.Current != this.Unit.Team) return;// || (_turn.Current == this.Unit.Team && _data.CurrentUnit != this.Unit)) return; //по идее не должно такого быть, что статус UnitSelecting, но при этом выделен какой-то юнит
        //        _data.CurrentUnit = this.Unit;
        //        _data.Status = GameStatus.TargetSelecting;
        //        _data.Event = GameEvent.UnitSelected;
        //        break;
        //    case GameStatus.TargetSelecting:
        //        if (this.Unit != null)
        //        {
        //            if(_turn.Current == this.Unit.Team) return; //если выбран юнит той же команды. Это исключает возможность рокировки
        //        }
        //        _data.TargetCell = this;
        //        _data.Status = GameStatus.TargetSelecting;
        //        _data.Event = GameEvent.UnitSelected;
        //        break;
        //    case GameStatus.ConfirmationAction:
        //        //Подтверждение выполняется на кнопку из экшенов, а не по клику на ячейку, по этому здесь ничего не происходт. //Возможно здесь уже можно ставить статус Lock.
        //        break;
        //    case GameStatus.Vizualization:
        //        //После подтверждения выполняется автоматическое перемещение фигруы и взаимодействие с полем не предусмотрено.
        //        break;
        //    default:
        //        break;
        //}

        //Debug.Log(_playerData.Event);
        //Debug.Log(_playerData.Status);
        Debug.Log("[Current Unit: ]" + _data.CurrentUnit);
        //OnPointerClickEvent.Invoke(this); //Подписка в BattleController на CellManagerOnCellClicked (подкрашивает ячейку)
    } 

    public void OnPointerExit(PointerEventData eventData) => _focus.enabled = false;

    [Inject]
    private void Construct(ISharedData data, ITurn turn, CellSettings cellSettings/*, IGameplayCommand command*/)
    {
        _data = data;
        _turn = turn;
        _cellSettings = cellSettings;
        //_command = command;
    }
}
