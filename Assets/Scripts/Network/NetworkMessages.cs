using Mirror;
using System.Net.Sockets;
using System.Net;
using UnityEngine;

public static class NetworkMessages
{
    static MovementSystem movementSystem;
    static Matchmaker matchmaker;
    static MultiplayerAcceleratorSync acceleratorSync;
    public enum AcceleratorComponentState {turnedOff, deactivated, partial, activated}; // turnedOff means that the Game Object itself is deactivated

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

    public struct AcceleratorStateRequest : NetworkMessage
    {
        public int index;
        public AcceleratorComponentState headBoxState;
        public AcceleratorComponentState handBoxState;
    }

    public struct AcceleratorStateOrder : NetworkMessage
    {
        public int index;
        public AcceleratorComponentState headBoxState;
        public AcceleratorComponentState handBoxState;
    }

    public static void SetMovementSystem(MovementSystem system)
    {
        movementSystem = system;
    }

    public static void SetMatchmaker(Matchmaker mm)
    {
        matchmaker = mm;
    }

    public static void SetAcceleratorSync(MultiplayerAcceleratorSync sync)
    {
        acceleratorSync = sync;
    }

    public static void SendStartRequest(bool ready = true)
    {
        StartRequest message = new StartRequest()
        {
            isReady = ready
        };
        Debug.Log("StartRequest: "+message.isReady+" Sent");
        NetworkClient.Send(message);
    }

    public static void OnStartRequest(NetworkConnection conn, StartRequest message)
    {
        if (message.isReady)
        {
            if (matchmaker != null)
            {
                matchmaker.StartMPMatch();
            }
            SendPauseOrder(true);
        }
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
            valid = valid,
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

    public static void SendAcceleratorStateRequest(int index, AcceleratorComponentState headBoxState, AcceleratorComponentState handBoxState)
    {
        AcceleratorStateRequest message = new AcceleratorStateRequest()
        {
            index = index,
            headBoxState = headBoxState,
            handBoxState = handBoxState
        };
        NetworkClient.Send(message);
        Debug.Log("Accelerator Request Sent");
    }

    public static void SendAcceleratorStateOrder(int index, AcceleratorComponentState headBoxState, AcceleratorComponentState handBoxState)
    {
        AcceleratorStateOrder message = new AcceleratorStateOrder()
        {
            index = index,
            headBoxState = headBoxState,
            handBoxState = handBoxState
        };
        NetworkServer.SendToAll(message);
        Debug.Log("Accelerator Order Sent");
    }

    public static void OnAcceleratorStateRequest(NetworkConnection conn, AcceleratorStateRequest request)
    {
        SendAcceleratorStateOrder(request.index, request.headBoxState, request.handBoxState);
    }

    public static void OnAcceleratorStateOrder(AcceleratorStateOrder order)
    {
        acceleratorSync.OnAcceleratorOrder(order);
    }

    public static string GetLocalIPAddress()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
                return ip.ToString();
        }
        return "No local IPv4 address found.";
    }
}
