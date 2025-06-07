using Mirror;
using UnityEngine;

public static class NetworkMessages
{
    static MovementSystem movementSystem;

    public struct StartRequest : NetworkMessage
    {
        public bool isReady;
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

    public static void SetMovementSystem(MovementSystem system)
    {
        movementSystem = system;
    }

    public static void SendStartRequest(bool ready = true)
    {
        StartRequest message = new StartRequest()
        {
            isReady = ready
        };
        Debug.Log("StartRequest: "+message.isReady+" ready");
        NetworkClient.Send(message);
        Debug.LogError("Start Request Sent");
    }

    public static void SendPauseRequest(bool state = true)
    {
        PauseRequest message = new PauseRequest()
        {
            state = state,
        };
        NetworkClient.Send(message);
        Debug.Log("Pause Request Sent");
    }

    private static void SendPauseOrder(bool state = true)
    {
        PauseOrder message = new PauseOrder()
        {
            state = state,
        };
        NetworkServer.SendToAll(message);
        Debug.Log("Pause Order Sent");
    }
    public static void OnPauseRequest(NetworkConnection conn, PauseRequest request)
    {
        SendPauseOrder(request.state);
    }

    public static void OnPauseOrder(PauseOrder message)
    {
        if (movementSystem != null)
        {
            movementSystem.OnMPPauseOrder(message);
        }
    }

    public static void SendHighscoreRequest(string name, bool valid, float timer)
    {
        HighscoreRequest message = new HighscoreRequest()
        {
            valid = valid,
            name = name,
            time = timer,
        };
        NetworkClient.Send(message);
        Debug.Log("Highscore Request Sent");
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
        Debug.Log("Highscore Order Sent");
    }

    public static void OnHighscoreRequest(NetworkConnection conn, HighscoreRequest request)
    {
        SendHighscoreOrder(request.name, request.valid, request.time);
    }

    public static void OnHighscoreOrder(HighscoreOrder message)
    {
        if (movementSystem != null)
        {
            movementSystem.OnHighscoreOrder(message);
        }
    }
}
