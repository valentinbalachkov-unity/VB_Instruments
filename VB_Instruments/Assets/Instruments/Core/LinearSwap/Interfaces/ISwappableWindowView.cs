using System;
using UI.UIService.Interfaces;

namespace Core.LinearSwap.Scripts.Interfaces
{
    public interface ISwappableWindowView : IUIWindow
    {
        public event EventHandler NextButtonPressed;
    }
}