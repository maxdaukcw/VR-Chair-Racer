using Mirror;
using UnityEngine;

public class NetworkMessages
{
    public struct ConnectionMessage : NetworkMessage
    {
        public bool isConnected;
    }

    public struct PauseMessage : NetworkMessage
    {
        public bool state;
    }

    public struct HighscoreMessage : NetworkMessage
    {
        public bool valid;
        public string name;
        public float time;
    }
}
