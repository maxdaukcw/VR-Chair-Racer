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
        NetworkClient.OnConnectedEvent += OnConnectionEstablished;

        // Register all Message Types
        NetworkServer.RegisterHandler<PauseRequest>(OnPauseRequest);
        NetworkClient.RegisterHandler<PauseOrder>(OnPauseOrder);
        NetworkServer.RegisterHandler<HighscoreRequest>(OnHighscoreRequest);
        NetworkClient.RegisterHandler<HighscoreOrder>(OnHighscoreOrder);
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
        isSearchingForConnections = false;
        networkManager.StartClient(info.uri);
    }
    public void ServerFound(ServerResponse info)
    {
        Connect(info);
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
        NetworkClient.OnConnectedEvent -= OnConnectionEstablished;
    }

    public bool IsServer()
    {
        return isServer;
    }

    public void OnConnectionEstablished()
    {
        SendStartMessage(true);  
    }

    public void SendStartMessage(bool connected = true)
    {
        Debug.LogError("Matchmaker.SendStartMessage(" + connected + ")");
        SendStartRequest(connected);
    }

    public void OnStartRequest(StartRequest message)
    {
        if (message.isReady)
        {
            discovery.StopDiscovery();
        }
        //SendPauseRequest(false);
        Debug.LogError("Start Message Recieved");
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
