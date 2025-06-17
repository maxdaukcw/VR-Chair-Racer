using UnityEngine;
using Mirror;
using static NetworkMessages;

public class ConnectionListener : MonoBehaviour
{
    public bool isListening = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(isListening && NetworkServer.connections.Count > 1)
        {
            SendStartRequest(true);
        }
    }

    public void DeactivateConnectionListener()
    {
        this.gameObject.SetActive(false);
    }
}
