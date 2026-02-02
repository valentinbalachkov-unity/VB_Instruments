using System;
using UIWindow = UI.UIService.Realization.UIWindow;

namespace UI.UIService.Interfaces 
{
    public interface IUIService
    {
        T Show<T>(int layer = 0, bool disableCamera = true) where T : UIWindow;
        void Hide<T>(Action onEnd = null, bool disableCamera = true) where T : UIWindow;
        void HideAll(Action onEnd = null);
        T Get<T>() where T : UIWindow;
        void LoadWindows(string root);
        void DeleteWindows();
    }
}
