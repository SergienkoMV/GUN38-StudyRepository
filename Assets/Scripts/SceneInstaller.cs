using System.Linq;
using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    private InputControls _controls;

    [SerializeField]
    private BattleController _battleController;
    [SerializeField]
    private CellSettings _cellSettings;

    private Camera _camera;
    private TurnPanelSettings _turnPanelSettings;
    private UnitGameSettings _unitGameSettings;
    private AnimationSettings _animationSettings;


    public override void InstallBindings()
    {
        SignalBusInstaller.Install(Container); 
        Container.DeclareSignal<GameEvent>();
        //Container.DeclareSignal<GameStatus>(); //я не объявляю данного события, но на него возникает ошибка, если убрать декларирование

        _controls = new InputControls();
        _controls.InputMap.Enable();
        Container.BindInstance(_controls).AsSingle();

        Container.BindInstance(FindObjectsOfType<Cell>()); //попытаться понять, для чего нам это?
        Container.BindInterfacesAndSelfTo<Battlefield>().AsSingle(); //регистрирует и интерфейсы, и конкретный тип. Непонятно для чего нам интерфейсы, возможно из-за IDisposal, но пока непонятно

        //Container.BindInstance(_camera).AsSingle(); //пока не нужна, так как мы не ориентируем надписи в сторону камеры
        Container.BindInstance(_turnPanelSettings).AsSingle();
        Container.BindInstance(_unitGameSettings).AsSingle();
        Container.BindInstance(_cellSettings).AsSingle();
        //Container.BindInstance(_animationSettings).AsSingle();

        Container.BindInstance(FindObjectOfType<TurnIndicator>()).AsSingle();
        //Container.BindInstance(FindObjectOfType<InteractIndicator>()).AsSingle();

        var units = FindObjectsOfType<Unit>();
        Container.BindInstance(units).AsSingle();
        //var cells = FindObjectsOfType<Cell>(); //уже складываем ячейки выше
        //Container.BindInstance(cells).AsSingle();

        //Local gameplay
        var teams = units.Select(t => t.Team).Distinct().ToList();
        teams.Sort();
        Container.Bind<ITurn>().To<OneByOneTurn>().AsSingle().WithArguments(teams); //можно было сделать bind для team и он передался бы в конструкторв OneByOne автоматически
        Container.Bind<ISharedData>().To<HotSitSharedData>().AsSingle();
        Container.BindInterfacesTo<HeroesCommand>().AsSingle();
        //Container.BindInstance(_battleController).AsSingle();
    }

    public override void Start()
    {
        var data = Container.Resolve<ISharedData>();
    }

    private void OnDisable()
    {
        _controls.InputMap.Disable();
    }

    private void OnDestroy()
    {
        //_controls.Game.Restart.started -= OnRestartPerformed;
        //_controls.Game.Restart.performed -= OnRestartPerformed;
        //_controls.Game.Restart.canceled -= OnRestartPerformed;
        _controls.Dispose();
    }
}