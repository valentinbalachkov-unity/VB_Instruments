using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Newtonsoft.Json;
using UnityEngine;


public partial class TCPServerRequest : MonoBehaviour
{
    [HideInInspector] public long lastRequestTime;

    [SerializeField] private TCPConnectionManager tcpConnectionManager;
    [SerializeField] private List<RequestNotificationCheckData> _requestNotificationList = new();

    private const float PACKAGE_SEND_DELAY = 0.2f;
    private BigInteger _packageCount;
    private List<SocketRequestData> _currentMessages = new();

    private bool _canSend;

    private readonly List<GuidCallback> _messagesCallbacks = new();

    private Dictionary<string, TimeRequestData> _timeRequestData = new();


    private List<TCPMessageType> _timeRequestExpulsion = new()
    {
        TCPMessageType.Disconnect,
    };

    private void OnDestroy()
    {
        tcpConnectionManager.OnServerMessage = null;
    }

    public void AddMessageListener(TCPMessageType messageType, Action<int, string> callback)
    {
        _messagesCallbacks.Add(new GuidCallback(messageType, callback));
    }

    public void RemoveMessageListener(TCPMessageType messageType, Action<int, string> callback)
    {
        var callbacksList = _messagesCallbacks
            .Where(x => x.TcpMessageType == messageType && x.callback.Method == callback.Method).ToList();

        if (callbacksList.Count <= 0) return;

        foreach (var item in callbacksList)
        {
            _messagesCallbacks.Remove(item);
        }
    }

    public void StartSendPackage()
    {
        tcpConnectionManager.OnServerMessage = null;
        tcpConnectionManager.OnServerMessage += ServerMessage;


        _canSend = true;

        StopAllCoroutines();

        StartCoroutine(PackageSenderCoroutine());
        StartCoroutine(CheckTimeRequestCoroutine());
    }

    public void AddMessageToPackage(TCPMessageType requestType, IServerRequest requestMessage = null)
    {
        string uid = Guid.NewGuid().ToString();

        var request = requestMessage != null
            ? new SocketRequestData(uid, requestType, requestMessage)
            : new SocketRequestData(uid, requestType);

        if (!_timeRequestExpulsion.Contains(requestType))
        {
            _timeRequestData.Add(uid, new TimeRequestData()
            {
                type = requestType,
                sendTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            });
        }


        _currentMessages.Add(request);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            StopAllCoroutines();
        }
    }

    public void StopSendPackage()
    {
        _canSend = false;
    }

    public void SetSendFlag()
    {
        _canSend = true;
    }

    public void SendDisconnectPackage()
    {
        StopAllCoroutines();
        _timeRequestData.Clear();
        _currentMessages.Clear();

        AddMessageToPackage(TCPMessageType.Disconnect);

        TCPPackageSendData package = new TCPPackageSendData()
        {
            packageNumber = _packageCount,
            data = _currentMessages.ToArray()
        };

        var serializedObject = JsonConvert.SerializeObject(package);

        var mes = serializedObject + "\\*";

        tcpConnectionManager.SendPackage(mes);

        _packageCount++;

        _currentMessages.Clear();
    }

    private void SendPackage()
    {
        if (!_canSend)
        {
            return;
        }

        TCPPackageSendData package = new TCPPackageSendData()
        {
            packageNumber = _packageCount,
            data = _currentMessages.ToArray()
        };

        var serializedObject = JsonConvert.SerializeObject(package);

        var mes = serializedObject + "\\*";

        tcpConnectionManager.SendPackage(mes);

        _packageCount++;

        _currentMessages.Clear();
    }
    
    private void ServerMessage(List<string> messageList)
    {
        List<string> l = new(messageList);

        foreach (var message in l)
        {
            var jsonData = new TCPPackageMessageData();

            jsonData = JsonConvert.DeserializeObject<TCPPackageMessageData>(message);

            foreach (var value in jsonData.data)
            {
                if (value.uuid != null && _timeRequestData.ContainsKey(value.uuid))
                {
                    _timeRequestData.Remove(value.uuid);
                }
                else
                {
                    var data = _requestNotificationList.FirstOrDefault(x => x.notification == value.messageType);
                    if (data != null)
                    {
                        var listToRemove = _timeRequestData.Where(x => x.Value.type == data.type).ToList();
                        foreach (var item in listToRemove)
                        {
                            _timeRequestData.Remove(item.Key);
                        }
                    }
                }


                foreach (var data in jsonData.data)
                {
                    var callbacks = _messagesCallbacks.Where(x => x.TcpMessageType == data.messageType).ToList();

                    foreach (var callback in callbacks)
                    {
                        callback.callback?.Invoke(data.statusCode, data.data == null ? "" : data.data.ToString());
                    }
                }


                tcpConnectionManager.ServerMessages.Remove(message);
            }

            SetSendFlag();
        }
    }

    private IEnumerator CheckTimeRequestCoroutine()
    {
        List<string> timeOutGuidList = new();
        int checkTime = 7000;
        int checkTimeLastRequest = 30000;
        while (true)
        {
            yield return new WaitForSeconds(1f);

            var currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            if (lastRequestTime != 0 && currentTime - lastRequestTime > checkTimeLastRequest)
            {
                yield break;
            }

            foreach (var item in _timeRequestData)
            {
                DebugLogger.SendMessage(
                    $"ВРЕМЯ ДЛЯ ЗАПРОСА {item.Value.type}: {currentTime - item.Value.sendTime} МС",
                    Color.orange);
                if (currentTime - item.Value.sendTime > checkTime)
                {
                    DebugLogger.SendMessage($"No request from server {item.Value.type}", Color.red);
                    timeOutGuidList.Add(item.Key);
                }
            }

            if (timeOutGuidList.Count > 0)
            {
                _timeRequestData.Clear();

                timeOutGuidList.Clear();
            }
        }
    }


    private IEnumerator PackageSenderCoroutine()
    {
        SendPackage();
        yield return new WaitForSeconds(PACKAGE_SEND_DELAY);
        StartCoroutine(PackageSenderCoroutine());
    }
}

[Serializable]
public class TimeRequestData
{
    public long sendTime;
    public TCPServerRequest.TCPMessageType type;
}

[Serializable]
public class RequestNotificationCheckData
{
    public TCPServerRequest.TCPMessageType type;
    public TCPServerRequest.TCPMessageType notification;
}