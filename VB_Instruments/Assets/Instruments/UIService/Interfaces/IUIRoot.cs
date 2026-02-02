using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using LayerContainer = UI.UIService.Realization.LayerContainer;

namespace UI.UIService.Interfaces
{
    public interface IUIRoot
    {
        
        Camera Camera { set; }
        LayerContainer Container { get; }
        Transform PoolContainer { get; }

        GraphicRaycaster Raycaster { get; }
        EventSystem EventSystem { get; }
        public GameObject CellSelector { get; }
        public Canvas Canvas { get; }
        public List<RaycastResult> GetRaycastResultsForMouse();

        public List<RaycastResult> GetRaycastResults(Touch touch);
        public void ApplySafeArea(RectTransform rectTransform);
    }
}