using System;
using UI.UIService.Interfaces;

namespace Core.Controllers.Scripts.Interfaces
{
    public interface IWindowController<TView> : IDisposable 
        where TView : IUIWindow
    {
        
    }
}
