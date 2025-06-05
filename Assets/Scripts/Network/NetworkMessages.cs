using Mirror;
using UnityEngine;

public static class NetworkMessages
{
    /*public struct ConnectionRequest : NetworkMessage
    {
        public bool isConnected;
    }

    public struct PauseRequest : NetworkMessage
    {
        public bool state;
    }

    public struct PauseOrder : NetworkMessage
    {
        public bool state;
    }

    public struct HighscoreRequest : NetworkMessage
    {
        public bool valid;
        public string name;
        public float time;
    }

    public struct HighscoreOrder : NetworkMessage
    {
        public bool valid;
        public string name;
        public float time;
    }

    public static void SendConnectionRequest(bool connected = true)
    {
        ConnectionRequest message = new ConnectionRequest()
        {
            isConnected = connected
        };
        Debug.Log("Message: "+message.isConnected+" ready");
        NetworkClient.Send(message);
        Debug.LogError("Connection Request Sent");
    }

    public static void SendPauseRequest(bool state = true)
    {
        PauseRequest message = new PauseRequest()
        {
            state = state,
        };
        NetworkClient.Send(message);
        Debug.LogError("Pause Request Sent");
    }

    private static void SendPauseOrder(bool state = true)
    {
        PauseOrder message = new PauseOrder()
        {
            state = state,
        };
        NetworkServer.SendToAll(message);
        Debug.LogError("Pause Order Sent");
    }
    public static void OnPauseRequest(PauseRequest request)
    {
        SendPauseOrder(request.state);
    }

    public static void SendHighscoreRequest(string name, bool valid, float timer)
    {
        HighscoreRequest message = new HighscoreRequest()
        {
            valid = true,
            name = name,
            time = timer,
        };
        NetworkClient.Send(message);
        Debug.LogError("Highscore Request Sent");
    }

    private static void SendHighscoreOrder(string name, bool valid, float timer)
    {
        HighscoreOrder message = new HighscoreOrder()
        {
            valid = true,
            name = name,
            time = timer,
        };
        NetworkServer.SendToAll(message);
        Debug.LogError("Highscore Order Sent");
    }

    public static void OnHighscoreRequest(HighscoreRequest request)
    {
        SendHighscoreOrder(request.name, request.valid, request.time);
    }*/
}
