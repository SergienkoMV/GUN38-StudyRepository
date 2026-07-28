using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    private InputControls _controls;

    [SerializeField]
    private BattleController _battleController;
    [SerializeField]
    private CellSettings _cellSettings;
    
    public override void InstallBindings()
    {
        SignalBusInstaller.Install(Container);
        Container.DeclareSignal<GameEvent>();

        _controls = new InputControls();
        _controls.InputMap.Enable();
        Container.BindInstance(_controls.InputMap).AsSingle();

        Container.BindInstance(_cellSettings).AsSingle();
        Container.BindInstance(_battleController).AsSingle();

        Container.Bind<ISharedData>().To<HotSitSharedData>().AsSingle();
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