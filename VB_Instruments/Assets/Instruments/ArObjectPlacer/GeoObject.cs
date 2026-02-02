using UnityEngine;

[System.Serializable]
public class GeoObject
{
    public string id;
    public float latitude;
    public float longitude;
    public GameObject prefab; // Префаб для этого конкретного объекта
    public int typeId;
}