using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TCPConnectionManager : MonoBehaviour
{
    public Action<List<string>> OnServerMessage;
    
    private List<string> _serverMessages = new();
    public List<string> ServerMessages => _serverMessages;

    [SerializeField] private TCPServerRequest _tcpServerRequest;

    private TcpClient _socketConnection;
    private bool _isMessage;
    private DateTime _exitTime;
  

    private string _currentIp;
    private string _currentPort;

    private const int SECONDS_FOR_RECONNECT = 30;

    public void ConnectToTcpServer(string ip, string port)
    {
        try
        {
            _currentIp = ip;
            _currentPort = port;
            
            Task.Run(Reader);
            _tcpServerRequest.StartSendPackage();
        }
        catch (Exception e)
        {
            Debug.Log("On client connect exception " + e);
        }
    }
    

    private void OnApplicationFocus(bool hasFocus)
    {

        if (hasFocus)
        {
            Reconnect();
        }
        else
        {
            _exitTime = DateTime.Now;
            
            _tcpServerRequest.StopSendPackage();
        }
    }

    public void Reconnect()
    {
        var time = DateTime.Now - _exitTime;

        if (time.TotalSeconds >= SECONDS_FOR_RECONNECT)
        {
            DisconnectTcp();
        }
        else
        {
            ConnectToTcpServer(_currentIp, _currentPort);
        }
    }
    

    public void DisconnectTcp()
    {
        _tcpServerRequest.StopSendPackage();
        _tcpServerRequest.SendDisconnectPackage();
        

        if (_socketConnection.Connected)
        {
            _socketConnection.GetStream().Close();
            _socketConnection.Close();
            _socketConnection = null;
        }
    }

    private void Update()
    {
        if (!_isMessage) return;

        _isMessage = false;
        OnServerMessage?.Invoke(_serverMessages);
    }
    
    
    private async UniTask Reader()
    {
        
        try
        {
            _socketConnection = new TcpClient(_currentIp, int.Parse(_currentPort));
        }
        catch (Exception e)
        {
            DebugLogger.SendMessage(e.Message, Color.red);
            return;
        }
        
        
        List<Byte> bytes = new();
     
        var delimiter = "\\*";

        try
        {
            while (true)
            {
                NetworkStream stream = _socketConnection.GetStream();

                Byte[] bufferSecond = new Byte[1024];
                int n;

                while ((n = stream.Read(bufferSecond, 0, bufferSecond.Length)) != 0)
                {
                    var bufferMess = Encoding.UTF8.GetString(bufferSecond.ToList().GetRange(0, n).ToArray());

                    if (bufferMess.Contains(delimiter))
                    {
                        var bMessSplit = bufferMess.Split(delimiter);

                        string message;
                        
                        for (int i = 0; i <= bMessSplit.Length - 1; i++)
                        {
                            if (i == bMessSplit.Length - 1)
                            {
                                if(bMessSplit[i] != "")
                                {
                                    bytes.AddRange(Encoding.UTF8.GetBytes(bMessSplit[i]));
                                }
                                break;
                            }

                            int index;
                            
                            bytes.AddRange(Encoding.UTF8.GetBytes(bMessSplit[i]));
                            message = Encoding.UTF8.GetString(bytes.ToArray());

                            if ((index = message.IndexOf("{")) != -1)
                            {
                                if (index > 0)
                                {
                                    message = message.Remove(0, index - 1);
                                }
                                
                                bytes.Clear();
                                var bMessSplit2 = message.Split(delimiter);
                                
                                _serverMessages.Add(bMessSplit2[0]);
                                
                                if (bMessSplit2.Length > 1)
                                {
                                    _serverMessages.Add(bMessSplit2[1]);
                                }
                                
                                _tcpServerRequest.lastRequestTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                                _isMessage = true;
                            }
                            else
                            {
                                bytes.Clear();
                            }
                            
                        }
                    }
                    else
                    {
                        bytes.AddRange(bufferSecond.ToList().GetRange(0, n));
                    }
                }

                UniTask.Yield();
            }
        }
        catch
        {
            DisconnectTcp();
        }
    }
    
    
    public void SendPackage(string clientMessage)
    {
        try
        {
            if (_socketConnection == null || !_socketConnection.Connected)
            {
                return;
            }

            NetworkStream stream = _socketConnection.GetStream();

            if (stream.CanWrite)
            {
                byte[] clientMessageAsByteArray = Encoding.UTF8.GetBytes(clientMessage);
                stream.Write(clientMessageAsByteArray, 0, clientMessageAsByteArray.Length);
            }
        }
        catch
        {
            DisconnectTcp();
            Debug.Log("Socket exception:");
        }
    }
}