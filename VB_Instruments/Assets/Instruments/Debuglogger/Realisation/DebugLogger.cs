using Unity.VisualScripting;
using UnityEngine;

public static class DebugLogger
{
    private static bool _isOnDebug;
    public static void SendMessage(string message, Color color)
    {
        if (_isOnDebug)
            Debug.Log($"<color=#{color.ToHexString()}> {message} </color>");
    }
    

    public static void OnOffDebug(bool isOn)
    {
        _isOnDebug = isOn;
    }
}