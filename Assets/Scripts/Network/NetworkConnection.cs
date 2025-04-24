using UnityEngine;
using Unity.Netcode;

public class NetworkConnection : MonoBehaviour
{
    bool isHost = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!NetworkManager.Singleton.StartClient())
        {
            NetworkManager.Singleton.StartHost();
            isHost = true;
        }
        Debug.Log("Is host: " + isHost);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
