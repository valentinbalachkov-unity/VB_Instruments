using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MapARSynchronizer : MonoBehaviour
{
    [SerializeField] private ARAnchorManager _arAnchorManager;
    [SerializeField] private ARRaycastManager _arRaycastManager;
    [SerializeField] private ARPlaneManager _arPlaneManager;
    [SerializeField] private Camera _camera;
    private Dictionary<string, GameObject> placedAnchors = new Dictionary<string, GameObject>();
    
    private bool serverDataReceived = false;

    
    public void ClearAll()
    {
        foreach (var obj in placedAnchors)
        {
            Destroy(obj.Value.gameObject);
        }
        placedAnchors.Clear();
    }

    public void OnServerDataReceived(List<GeoObject> newObjects)
    {
        Debug.Log($"Получено {newObjects.Count} объектов с сервера.");
        ARPlane targetPlane = FindBestHorizontalPlane();
        if (targetPlane == null)
        {
            Debug.LogWarning("Не найдена горизонтальная плоскость. Обновление отложено.");
            return;
        }

        UpdateOrCreateObjects(newObjects, targetPlane);
    }
    
   
    
    private void UpdateOrCreateObjects(List<GeoObject> currentObjects, ARPlane targetPlane)
    {
        double deviceLat = GPSDistanceCalculator.userLat;
        double deviceLon = GPSDistanceCalculator.userLng;
        //float heading = _onlineMapController.UserLocation.trueHeading;
        float planeHeightY = targetPlane.transform.position.y;

        HashSet<string> currentObjectIds = new HashSet<string>(currentObjects.Select(obj => obj.id));
        
        foreach (var geoObject in currentObjects)
        {
            // Расчет новой позиции
            Vector3 positionOffset = ConvertGpsToUnityCoords(deviceLat, deviceLon, geoObject.latitude, geoObject.longitude);
            Quaternion headingRotation = Quaternion.Euler(0, 0, 0); //heading
            Vector3 worldGpsPoint = Camera.main.transform.position + (headingRotation * positionOffset);
            Vector3 finalPosition = new Vector3(worldGpsPoint.x, planeHeightY, worldGpsPoint.z);

            if (placedAnchors.TryGetValue(geoObject.id, out GameObject existingAnchor))
            {
                if (GPSDistanceCalculator.CalculateDistance(GPSDistanceCalculator.userLat, GPSDistanceCalculator.userLng, geoObject.latitude,
                        geoObject.longitude) > 100)
                {
                    if (placedAnchors.TryGetValue(geoObject.id, out GameObject anchorToDestroy))
                    {
                        Destroy(anchorToDestroy);
                        placedAnchors.Remove(geoObject.id);
                        Debug.Log($"Объект '{geoObject.id}' удален, так как привысил расстояние в 100 метров.");
                    }
                }
            }
            else
            {
                
                if(GPSDistanceCalculator.CalculateDistance(GPSDistanceCalculator.userLat, GPSDistanceCalculator.userLng, geoObject.latitude,  geoObject.longitude) > 100) continue;
                
                // ОБЪЕКТА НЕТ: Создаем новый
                GameObject anchorGO = new GameObject("Anchor_" + geoObject.id);
                anchorGO.transform.position = finalPosition;
                anchorGO.transform.rotation = Quaternion.Euler(0, 0, 0);//heading
                anchorGO.AddComponent<ARAnchor>();

                if (geoObject.prefab != null)
                {
                    Instantiate(geoObject.prefab, anchorGO.transform);
                }

                // Добавляем новый якорь в словарь
                placedAnchors.Add(geoObject.id, anchorGO);
                Debug.Log($"Объект '{geoObject.id}' создан.");
            }
        }

     
        // Находим ID объектов, которые есть у нас, но которых нет в новом списке от сервера
        List<string> idsToRemove = placedAnchors.Keys.Where(id => !currentObjectIds.Contains(id)).ToList();

        foreach (var id in idsToRemove)
        {
            if (placedAnchors.TryGetValue(id, out GameObject anchorToDestroy))
            {
                Destroy(anchorToDestroy);
                placedAnchors.Remove(id);
                Debug.Log($"Объект '{id}' удален, так как он больше не приходит с сервера.");
            }
        }
    }
    
    private ARPlane FindBestHorizontalPlane()
    {
        foreach (ARPlane plane in _arPlaneManager.trackables)
        {
            if (plane.alignment == PlaneAlignment.HorizontalUp)
            {
                return plane; // Возвращаем первую попавшуюся
            }
        }
        return null;
    }

    

    private Vector3 ConvertGpsToUnityCoords(double deviceLat, double deviceLon, double targetLat, double targetLon)
    {
        const float metersPerLat = 111132.0f;
        float metersPerLon = 111320.0f * Mathf.Cos((float)deviceLat * Mathf.Deg2Rad);
        float z = (float)(targetLat - deviceLat) * metersPerLat;
        float x = (float)(targetLon - deviceLon) * metersPerLon;
        return new Vector3(x, 0, z);
    }
}
