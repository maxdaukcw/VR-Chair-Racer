using UnityEngine;
using Mirror.Discovery;
using Mirror;
using kcp2k;
using static NetworkMessages;

public class Matchmaker : MonoBehaviour
{
    public NetworkDiscovery discovery;
    public NetworkManager networkManager;
    bool isSearchingForConnections = false;
    bool isServer = false;
    bool isConnected = false;
    float maxTimer = 1f;
    float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ushort port = (ushort)Random.Range(10000, 60000);
        networkManager.GetComponent<KcpTransport>().Port = port;
        
        Debug.LogAssertion(port == networkManager.GetComponent<KcpTransport>().Port);
        Debug.LogError(port);
    }

    // Update is called once per frame
    void Update()
    {
        if (isSearchingForConnections)
        {
            if (timer <= maxTimer)
            {
                timer += Time.deltaTime;
            }
            else
            {
                if (!isServer)
                {
                    isServer = true;
                    discovery.StopDiscovery();
                    networkManager.StartHost();
                    discovery.AdvertiseServer();
                    Debug.Log("Switched to Host Mode");
                }
            }
        }
    }

    void Connect(ServerResponse info)
    {
        Debug.Log("Matchmaker.Connect(" + info.uri + ")");
        isConnected = true;
        discovery.StopDiscovery();
        networkManager.StartClient(info.uri);
    }
    public void ServerFound(ServerResponse info)
    {
        Connect(info);
        //SendConnectionMessage();
        Debug.LogError("Found Connection");
    }

    public void StartDiscovery(bool state = true)
    {
        if (state)
        {
            discovery.StartDiscovery();
        }
        else
        {
            discovery.StopDiscovery();
            networkManager.StopClient();
        }
        isSearchingForConnections = state;
        Debug.Log("Matchmaker.StartDiscovery(" + state + ")");
    }
    private void OnDestroy()
    {
        discovery.StopDiscovery();
        if (isServer)
        {
            networkManager.StopHost();
        }
        else
        {
            if (isConnected)
            {
                networkManager.StopClient();
            }
        }
        networkManager.StopAllCoroutines();
    }

    public bool IsServer()
    {
        return isServer;
    }

    public void SendConnectionMessage(bool connected = true)
    {
        Debug.Log("Matchmaker.SendConnectionMessage(" + connected + ")");
        //SendConnectionRequest(connected);
    }

    public void OnConnectionRequest()//ConnectionRequest message)
    {
        //if (message.isConnected)
        {
            discovery.StopDiscovery();
        }
        //SendPauseRequest(false);
        Debug.LogError("Connection Message Recieved");
    }

    public void DeactivateDiscovery()
    {
        isSearchingForConnections = false;
        isConnected = false;
        isServer = false;
        timer = 0f;
        discovery.StopDiscovery();
        networkManager.StopClient();
        networkManager.StopHost();
    }
}
