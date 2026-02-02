using System;
using System.Numerics;
using Newtonsoft.Json;
using UnityEngine;

[Serializable]
public class SocketRequestData
{
    public SocketRequestData(string uuid, TCPServerRequest.TCPMessageType type)
    {
        _type = type;
        _data = null;
        _uuid = uuid;
    }
    
    public SocketRequestData(string uuid, TCPServerRequest.TCPMessageType type, object data) : this(uuid, type)
    {
        _uuid = uuid;
        _data = data;
    }
    
    [SerializeField] [JsonProperty("t")] public TCPServerRequest.TCPMessageType _type;
    
    [SerializeField] [JsonProperty("u")] private string _uuid;
    
    [JsonProperty("d")] public object _data;
}

[Serializable]
public class TCPMessage
{
    [JsonProperty("t")] [SerializeField]
    public TCPServerRequest.TCPMessageType messageType;

    [JsonProperty("u")] [SerializeField]
    public string uuid;

    [JsonProperty("s")] [SerializeField]
    public int statusCode; //1 - ok, 2 - внутренняя ошибка, 3 - неверный формат входных данных

    [JsonProperty("d")] [SerializeField]
    public object data;
}

[Serializable]
public class TCPPackageSendData
{
    [JsonProperty("q")] [SerializeField]
    public BigInteger packageNumber;
    
    // [JsonProperty("h")] [SerializeField]
    // public string tcpHash;

    [JsonProperty("p")] [SerializeField]
    public SocketRequestData[] data;
}

[Serializable]
public class TCPPackageMessageData
{
    [JsonProperty("q")] [SerializeField]
    public int packageNumber;

    [JsonProperty("p")] [SerializeField]
    public TCPMessage[] data;
}