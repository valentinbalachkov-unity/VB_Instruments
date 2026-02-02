using System;

public partial class TCPServerRequest
{
    [Serializable]
    public enum TCPMessageType
    {
        None = 0,
        
        Disconnect = 1000,
       
        GetPing_1110 = 1110,
    }
}