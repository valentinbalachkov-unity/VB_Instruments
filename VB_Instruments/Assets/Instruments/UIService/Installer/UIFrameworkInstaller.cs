using Zenject;
using IUIRoot = UI.UIService.Interfaces.IUIRoot;
using IUIService = UI.UIService.Interfaces.IUIService;
using UIRoot = UI.UIService.Realization.UIRoot;

namespace UI.UIService.Installer 
{
    public class UIFrameworkInstaller : Installer<UIFrameworkInstaller>
    {
        public override void InstallBindings()
        {
            Container
                .Bind<IUIRoot>()
                .To<UIRoot>()
                .FromComponentInNewPrefabResource(nameof(UIRoot))
                .AsSingle();

            Container
                .Bind<IUIService>()
                .To<Realization.UIService>()
                .AsSingle();
        }
    }
}
