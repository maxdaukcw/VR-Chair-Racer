using Mirror;
using Unity.VisualScripting;
using UnityEngine;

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
            GameObject[] mpStartPositions = GameObject.FindGameObjectsWithTag("MPStartPosition");
            if (isHost)
            {
                startPosition = mpStartPositions[0].transform;
            }
            else
            {
                startPosition = mpStartPositions[1].transform;
            }
            movementSystem.Reposition(startPosition);
            parent = movementSystem.transform;
            this.transform.SetParent(parent);
            movementSystem.capsuleCollider = this.transform;
            for(int i = 0; i < movementSystem.rayOrigins.Length; i++)
            {
                movementSystem.rayOrigins[i] = this.transform.GetChild(i);
            }
            movementSystem.GetComponent<Rigidbody>().useGravity = true;
        }

        movementSystem.MPStartPause(true, true);
        movementSystem.SetMPMatchState(true);

    }

    // Update is called once per frame
    void Update()
    {
        
    } 
}
