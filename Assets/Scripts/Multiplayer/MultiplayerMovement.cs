using Mirror;
using UnityEngine;
using static NetworkMessages;

public class MultiplayerMovement : NetworkBehaviour
{
    // Components
    NetworkManager networkManager;
    Matchmaker matchmaker;
    bool isHost;
    Transform parent;
    MovementSystem movementSystem;
    Transform startPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find Network Manager, Matchmaker and MovementSystem
        networkManager = GameObject.FindFirstObjectByType<NetworkManager>();
        matchmaker = GameObject.FindFirstObjectByType<Matchmaker>();
        isHost = matchmaker.IsServer();
        movementSystem = GameObject.FindFirstObjectByType<MovementSystem>();

        if (isLocalPlayer)
        {
            // Set Up Movement System
            startPosition = this.transform;
            movementSystem.Reposition(startPosition);
            parent = movementSystem.transform;
            this.transform.SetParent(parent);
            this.transform.SetLocalPositionAndRotation(new(0, 0, 0), Quaternion.Euler(0, 0, 0));
            movementSystem.capsuleCollider = this.transform;
            for(int i = 0; i < movementSystem.rayOrigins.Length; i++)
            {
                movementSystem.rayOrigins[i] = this.transform.GetChild(i);
            }
            movementSystem.uIHandler.ActivateBlackScreen(false);

            // Activate ConnectionListener
            GameObject.FindFirstObjectByType<ConnectionListener>().isListening = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    } 
}
