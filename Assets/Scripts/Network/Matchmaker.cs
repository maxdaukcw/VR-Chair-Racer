using UnityEngine;
using Mirror.Discovery;
using Mirror;
using kcp2k;
using static NetworkMessages;
using TMPro;

public class Matchmaker : MonoBehaviour
{
    // GameObjects
    public TextMeshProUGUI lobbyMessageText;

    // Connection Logic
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
        /*ushort port = (ushort)Random.Range(10000, 60000);
        networkManager.GetComponent<KcpTransport>().Port = port;*/

        // Register all Message Types
        NetworkServer.RegisterHandler<StartRequest>(OnStartRequest);
        NetworkServer.RegisterHandler<PauseRequest>(OnPauseRequest);
        NetworkClient.RegisterHandler<PauseOrder>(OnPauseOrder);
        NetworkServer.RegisterHandler<HighscoreRequest>(OnHighscoreRequest);
        NetworkClient.RegisterHandler<HighscoreOrder>(OnHighscoreOrder);
        NetworkServer.RegisterHandler<AcceleratorStateRequest>(OnAcceleratorStateRequest);
        NetworkClient.RegisterHandler<AcceleratorStateOrder>(OnAcceleratorStateOrder);

        // Register Matchmaker at NetworkMessages
        NetworkMessages.SetMatchmaker(this);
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
                discovery.StopDiscovery();
                isSearchingForConnections = false;
                lobbyMessageText.text = "No match found.\nYou can host your own or try to connect manually";
                    /*
                    isServer = true;
                    networkManager.StartHost();
                    discovery.AdvertiseServer();
                    Debug.Log("Switched to Host Mode");*/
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
            DeactivateDiscovery();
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
   
    public void StartMPMatch()
    {
        GameObject.FindFirstObjectByType<ConnectionListener>().DeactivateConnectionListener();
        discovery.StopDiscovery();
        Debug.Log("Start Message Recieved");
    }

    public void DeactivateDiscovery()
    {
        isConnected = false;
        isServer = false;
        timer = 0f;
        discovery.StopDiscovery();
        networkManager.StopClient();
        networkManager.StopHost();
    }

    public void StartHost()
    {
        isServer = true;
        networkManager.networkAddress = NetworkMessages.GetLocalIPAddress();
        networkManager.StartHost();
        discovery.AdvertiseServer();
        Debug.Log("Started in Host Mode");
    }

    public void TryConnectingViaIP(string ip)
    {
        networkManager.networkAddress = ip;
        networkManager.StartClient();
    }
}
