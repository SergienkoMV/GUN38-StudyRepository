using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    private InputControls _controls;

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

        Container.Bind<ISharedData>().To<HotSitSharedData>().AsSingle();
    }
}