using System.Collections.Generic;
using UI.UIService.Interfaces;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.UIService.Realization
{
    public class UIRoot : MonoBehaviour, IUIRoot
    {
        public Camera Camera
        {
            get => _camera;
            set
            {
                canvas.worldCamera = value;
                canvas.planeDistance = CanvasPlaneDistance;
                
                _camera = value;
            }
        }

        public Canvas Canvas => canvas;
        public LayerContainer Container => container;
        public Transform PoolContainer => poolContainer;
        public GraphicRaycaster Raycaster => raycaster;
        public EventSystem EventSystem => eventSystem;
        
        public GameObject CellSelector => _cellSelector;

        [SerializeField] private Canvas canvas;
        [SerializeField] private LayerContainer container;
        [SerializeField] private Transform poolContainer;
        [SerializeField] private GraphicRaycaster raycaster;
        [SerializeField] private EventSystem eventSystem;
        [SerializeField] private GameObject _cellSelector;
        [SerializeField] private Image _mockupImage;
        [SerializeField] private Transform[] _goSetNullParrent;
        [SerializeField] private CanvasScaler _canvasScaler;
        public Image MockupImage => _mockupImage;
        
        private PointerEventData _pointerEventData;


        private Camera _camera;
        
        private const float CanvasPlaneDistance = 100f;

        private void Awake()
        {
            foreach (var g in _goSetNullParrent)
            {
                g.SetParent(null);
            }
        }

        public List<RaycastResult> GetRaycastResults(Touch touch)
        {
            _pointerEventData = new PointerEventData(eventSystem)
            {
                position = touch.position
            };
            

            List<RaycastResult> results = new List<RaycastResult>();
            
            
            raycaster.Raycast(_pointerEventData, results);
            
            return results;
        }
        
        public List<RaycastResult> GetRaycastResultsForMouse()
        {
            _pointerEventData = new PointerEventData(eventSystem)
            {
                position = Input.mousePosition // Используем позицию мыши
            };
    
            List<RaycastResult> results = new List<RaycastResult>();
            raycaster.Raycast(_pointerEventData, results);
            return results;
        }
        
        public void ApplySafeArea(RectTransform rectTransform)
        {
            Rect safeArea = Screen.safeArea;
        
            // Получаем разрешение экрана
            float screenWidth = Screen.currentResolution.width;
            float screenHeight = Screen.currentResolution.height;

            // Если безопасная зона занимает весь экран, ничего не делаем
            if (safeArea.width == screenWidth && safeArea.height == screenHeight)
            {
                return;
            }

            // Вычисляем размеры отступов в пикселях
            float bottomPixels = safeArea.y;
            float topPixels = screenHeight - (safeArea.y + safeArea.height - 10);

            // Конвертируем пиксели в юниты Canvas
            Vector2 referenceResolution = _canvasScaler.referenceResolution;
            float bottomUnits = (bottomPixels / screenHeight) * referenceResolution.y;
            float topUnits = (topPixels / screenHeight) * referenceResolution.y;

            // Применяем отступы к RectTransform
            rectTransform.offsetMin = new Vector2(rectTransform.offsetMin.x, bottomUnits);
            rectTransform.offsetMax = new Vector2(rectTransform.offsetMax.x, -topUnits);
        }
    }
}
