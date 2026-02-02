using System;

public class GuidCallback
{
    public TCPServerRequest.TCPMessageType TcpMessageType;
    public Action<int, string> callback;
    
    public GuidCallback(TCPServerRequest.TCPMessageType jsonRequest, Action<int, string> callback)
    {
        TcpMessageType = jsonRequest;
        this.callback = callback;
    }
}