using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using static NetworkMessages;
using Mirror;
using UnityEngine.SceneManagement;

public class MovementSystem : MonoBehaviour
{
    // Race Logic
    float timer = 0;
    public float countdownValue = 5f;
    float countdown = 5f;
    bool isMoving = false;
    bool isOngoingRace = true;
    bool isCountdownGracePeriod = false;

    // Game Objects
    public Transform trackingOrigin;
    public Transform chairTracker;
    public Rigidbody chairRigidBody;
    public Transform capsuleCollider;
    public Transform[] rayOrigins;

    // File Management
    public FileHandler fileHandler;

    // Physics
    float speed = 0f;
    float drag = 1f;
    Vector3 lastFixedUpdateDirection;
    public float minSpeed = 2f;
    public float maxSpeed = 5f;
    public float speedStep = 0.5f;
    public float forwardPosition = 360f;
    public float backwardPosition = 350f;

    // Boost Logic
    public float boostValue = 5f;
    bool boost = false;

    // Rotation
    float rayLength = 0.5f;
    float rotationStep = 0.125f;
    float rotationStepY = 0.005f;
    Quaternion helperRotation = Quaternion.Euler(-90f, 180f, 0f);
    Quaternion targetRotation;

    // Round and Checkpoint Logic
    public Collider[] checkpoints;
    int checkpointIndex = 0;
    public int maxRounds = 3;
    int roundIndex = -1;

    // ReSpawn Logic
    public Transform startPosition;
    public ReCenterTool reCenterTool;
    bool isRespawning = false;
    float respawnTimer = 1f;

    // Race UI
    public RaceUIHandler uIHandler;

    // Pause Logic
    bool isPaused = false;

    // Wind Audio Handling
    AudioSource audioSource;
    public float maxVolume = 1f;

    // MP Logic
    public bool isMPMatch = false;
    GameObject networkManager;
    enum OpponentHighscoreStatus {none, send, recievedFirst};
    OpponentHighscoreStatus waitingForOpponent = OpponentHighscoreStatus.none;
    public bool isMPPauseLocked = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //lastFixedUpdateDirection = new (chairTracker.forward.x, 0f, chairTracker.forward.z);

        // Get Forward & Backward Positions
        (float fvalue, float bvalue) = fileHandler.GetForwardAndBackwardValues();
        if (fvalue > bvalue)
        {
            forwardPosition = fvalue;
            backwardPosition = bvalue;
        }
        countdown = countdownValue;

        // Get Audio Source and Adjust maxVolume
        audioSource = GetComponent<AudioSource>();
        maxVolume = Mathf.Clamp01(maxVolume);
        
        // Position at StartPosition
        /*this.transform.position = startPosition.position;
        reCenterTool.Rotate(startPosition.eulerAngles.y);*/

        // MP initialsation
        if (isMPMatch)
        {
            networkManager = GameObject.Find("NetworkManager");
            NetworkMessages.SetMovementSystem(this);
            uIHandler.isMPMatch = true;
            PauseMovement(true, true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!isMoving && isOngoingRace)
        {
            countdown -= Time.deltaTime;
            uIHandler.UpdateCountDown(true, countdown);
            if (countdown <= 0f)
            {
                isMoving = true;
                isCountdownGracePeriod = true;
                countdown = 1f; // Used to show "Go!" for one second after Countdown
                chairRigidBody.useGravity = true;
                ActivateAudio();
            }
        }
        else
        {
            if (isCountdownGracePeriod)
            {
                countdown -= Time.deltaTime;
                if (countdown <= 0f)
                {
                    isCountdownGracePeriod = false;
                    uIHandler.UpdateCountDown(false);
                }
            }
        }
    }

    private void FixedUpdate()
    {
        // Respawn Logic
        if (capsuleCollider.position.y < -5f)
        {
            uIHandler.HandleReSpawnVisuals();
            isRespawning = true;
            speed = 0f;
            Transform lastCheckPoint = FindLastCheckpointPosition();
            this.transform.position = lastCheckPoint.position;
            reCenterTool.RePosition(lastCheckPoint.position, lastCheckPoint.eulerAngles.y);
            AudioManager.PlayRespawnSound();
        }
        if (isRespawning)
        {
            respawnTimer -= Time.fixedDeltaTime;
            if (respawnTimer <= 0)
            {
                isRespawning = false;
                respawnTimer = 1f;
            }
            else
            {
                timer += Time.fixedDeltaTime;
                return;
            }
        }

        // Get direction
        Vector3 direction = reCenterTool.GetChairTrackerForward();
        direction.y = 0f;
        direction.Normalize();

        // Regular Movement Logic
        if (isMoving)
        {
            timer += Time.fixedDeltaTime;
            
            // Physics

            // Get speed
            float backRestRotation = reCenterTool.GetRealativeChairTrackerEuler().x;
            if (backRestRotation < 180f)
            {
                backRestRotation += 360f;
            }
            backRestRotation = Mathf.Clamp(backRestRotation, backwardPosition, forwardPosition);
            float rotationRatio = (backRestRotation - backwardPosition) / (forwardPosition - backwardPosition);
            float speedDifference = rotationRatio * (maxSpeed - minSpeed);
            float targetSpeed = maxSpeed - speedDifference;
            if (targetSpeed != speed)
            {
                if (targetSpeed > speed)
                {
                    speed = Mathf.Clamp(speed + speedStep, speed, targetSpeed);
                }
                else
                {
                    speed = Mathf.Clamp(speed - speedStep, targetSpeed, speed);
                }
            }

            // Include Boost in Speed
            if (boost)
            {
                speed += boostValue;
                boost = false;
            }

            // Adjust Audio Volume to Speed
            float audioVolume = Mathf.Clamp01(speed / maxSpeed) * maxVolume;
            audioSource.volume = audioVolume;

            //lastFixedUpdateDirection = direction;

            // Move
            Vector3 movement = drag * speed * direction;
            chairRigidBody.linearVelocity = new(movement.x, chairRigidBody.linearVelocity.y, movement.z);

            // Finding normal to floor
            Vector3 averageNormal = FindAverageNormal();
            

            // Rotation step for tracking space
            targetRotation = Quaternion.LookRotation(averageNormal, Vector3.forward);
            targetRotation = targetRotation * helperRotation;
            Vector3 targetRotationEulerAngles = targetRotation.eulerAngles;
            Vector3 actualRotationEulerAngles = this.transform.eulerAngles;
            if (targetRotationEulerAngles != actualRotationEulerAngles)
            {
                if (targetRotationEulerAngles.x > 180f && actualRotationEulerAngles.x < 180f)
                {
                    actualRotationEulerAngles.x += 360f;
                }
                else
                {
                    if (targetRotationEulerAngles.x < 180f && actualRotationEulerAngles.x > 180f)
                    {
                        actualRotationEulerAngles.x -= 360f;
                    }
                }

                if (targetRotationEulerAngles.y > 180f && actualRotationEulerAngles.y < 180f)
                {
                    actualRotationEulerAngles.y += 360f;
                }
                else
                {
                    if (targetRotationEulerAngles.y < 180f && actualRotationEulerAngles.y > 180f)
                    {
                        actualRotationEulerAngles.y -= 360f;
                    }
                }

                if (targetRotationEulerAngles.z > 180f && actualRotationEulerAngles.z < 180f)
                {
                    actualRotationEulerAngles.z += 360f;
                }
                else
                {
                    if (targetRotationEulerAngles.z < 180f && actualRotationEulerAngles.z > 180f)
                    {
                        actualRotationEulerAngles.z -= 360f;
                    }
                }

                if (targetRotationEulerAngles.x < actualRotationEulerAngles.x)
                {
                    actualRotationEulerAngles.x = Mathf.Clamp(actualRotationEulerAngles.x - rotationStep, targetRotationEulerAngles.x, actualRotationEulerAngles.x);
                }
                else
                {
                    if (targetRotationEulerAngles.x > actualRotationEulerAngles.x)
                    {
                        actualRotationEulerAngles.x = Mathf.Clamp(actualRotationEulerAngles.x + rotationStep, actualRotationEulerAngles.x, targetRotationEulerAngles.x);
                    }
                }

                if (targetRotationEulerAngles.y < actualRotationEulerAngles.y)
                {
                    actualRotationEulerAngles.y = Mathf.Clamp(actualRotationEulerAngles.y - rotationStepY, targetRotationEulerAngles.y, actualRotationEulerAngles.y);
                }
                else
                {
                    if (targetRotationEulerAngles.y > actualRotationEulerAngles.y)
                    {
                        actualRotationEulerAngles.y = Mathf.Clamp(actualRotationEulerAngles.y + rotationStepY, actualRotationEulerAngles.y, targetRotationEulerAngles.y);
                    }
                }

                if (targetRotationEulerAngles.z < actualRotationEulerAngles.z)
                {
                    actualRotationEulerAngles.z = Mathf.Clamp(actualRotationEulerAngles.z - rotationStep, targetRotationEulerAngles.z, actualRotationEulerAngles.z);
                }
                else
                {
                    if (targetRotationEulerAngles.z > actualRotationEulerAngles.z)
                    {
                        actualRotationEulerAngles.z = Mathf.Clamp(actualRotationEulerAngles.z + rotationStep, actualRotationEulerAngles.z, targetRotationEulerAngles.z);
                    }
                }
            }
            // TODO: implement proper rotation via ReCenterTool
            this.transform.eulerAngles = actualRotationEulerAngles; 
        }

        // Rotating capsule collider to floor
        targetRotation = Quaternion.LookRotation(FindAverageNormal(), direction);
        targetRotation = targetRotation * helperRotation;
        capsuleCollider.rotation = targetRotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        string tag = other.tag;
        Accelerator accelerator;
        switch (tag)
        {
            case "Checkpoint":
                if (other == checkpoints[checkpointIndex])
                {
                    if (checkpointIndex == 0)
                    {
                        roundIndex++;
                        if (roundIndex >= maxRounds)
                        {
                            HandleFinishedRace();
                        }
                        else
                        {
                            uIHandler.ShowRoundCounter(roundIndex + 1, maxRounds);
                        }
                    }
                    checkpointIndex++;
                    if (checkpointIndex == checkpoints.Length)
                    {
                        checkpointIndex = 0;
                    }
                }
                else
                {
                    uIHandler.ShowWrongDirectionText();
                }
                break;
            case "HeadBox":
                accelerator = other.gameObject.GetComponentInParent<Accelerator>();
                accelerator.OnHeadboxEnter(this);
                break;
            case "HandBox":
                accelerator = other.gameObject.GetComponentInParent<Accelerator>();
                accelerator.OnHandboxEnter(this);
                break;
            default:
                break;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        string tag = other.tag;
        Accelerator accelerator;
        switch (tag)
        {
            case "HeadBox":
                accelerator = other.gameObject.GetComponentInParent<Accelerator>();
                accelerator.OnHeadboxExit(this);
                break;
            case "HandBox":
                accelerator = other.gameObject.GetComponentInParent<Accelerator>();
                accelerator.OnHandboxExit(this);
                break;
            default:
                break;
        }
    }

    public void OnReCenterInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!isMPMatch)
            {
                PauseMovement();
            }
            else
            {
                if (!isMPPauseLocked)
                {
                    SendPauseRequest(true);
                }
            }
            Vector3 targetPosition = capsuleCollider.position;
            float targetRotation = capsuleCollider.eulerAngles.y;
            reCenterTool.ReCenter(targetPosition, targetRotation);
        }
    }

    public void OnPauseInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!isMPMatch)
            {
                PauseMovement(!isPaused);
            }
            else
            {
                if (!isMPPauseLocked)
                {
                    SendPauseRequest(!isPaused);
                }
            }
        }
    }

    private void PauseMovement(bool state = true, bool isMPConnect = false)
    {
        if (state)
        {
            isPaused = true;
            chairRigidBody.linearVelocity = Vector3.zero;
            chairRigidBody.useGravity = false;
            isOngoingRace = false;
            isMoving = false;
            ActivateAudio(false);
        }
        else
        {
            isPaused = false;
            isOngoingRace = true;
            countdown = 3f;
        }

        AudioManager.PlayControllerButtonPressedSound();
        uIHandler.ShowPauseText(state, isMPConnect);
    }

    private void HandleFinishedRace()
    {
        isMoving = false;
        isOngoingRace = false;
        ActivateAudio(false);
        uIHandler.ActivateHighscoreInput();
    }

    private Transform FindLastCheckpointPosition()
    {
        if (roundIndex >= 0)
        {
            if (checkpointIndex == 0)
            {
                return checkpoints[^1].transform.GetChild(0).transform;
            }
            else
            {
                return checkpoints[checkpointIndex - 1].transform.GetChild(0).transform;
            }
        }
        else
        {
            return startPosition;
        }
    }

    private Vector3 FindAverageNormal()
    {
        List<Vector3> normals = new List<Vector3>();
        foreach (Transform rayOrigin in rayOrigins)
        {
            if (Physics.Raycast(rayOrigin.position, rayOrigin.up, out RaycastHit hit, rayLength))
            {
                normals.Add(hit.normal);
            }
            else
            {
                normals.Add(Vector3.up);
            }
        }
        float normalSumX = 0;
        float normalSumY = 0;
        float normalSumZ = 0;
        foreach (Vector3 normal in normals)
        {
            if (normal.y > 0f)
            {
                normalSumX += normal.x;
                normalSumY += normal.y;
                normalSumZ += normal.z;
            }
            else
            {
                normalSumX -= normal.x;
                normalSumY -= normal.y;
                normalSumZ -= normal.z;
            }
        }
        Vector3 averageNormal = new (normalSumX / normals.Count, normalSumY / normals.Count, normalSumZ / normals.Count);
        return averageNormal;
    }

    public void WriteHigscoreEntry(string name,bool valid = true, bool isMP = false)
    {
        if (!isMP || NetworkServer.connections.Count <= 1)
        {
            if (valid)
            {
                string[] message = new string[4];
                message[0] = "_";
                message[1] = System.DateTime.Today.ToShortDateString();
                message[2] = timer.ToString();
                message[3] = name;
                fileHandler.WriteHighscore(message);
            }
            ReturnToMainMenu();
        }
        else
        {
            RequestMPHighscore(name, valid);
            if (waitingForOpponent == OpponentHighscoreStatus.none)
            {
                waitingForOpponent = OpponentHighscoreStatus.send;
            }
        }
    }

    public void AddBoost()
    {
        boost = true;
    }

    void ActivateAudio(bool state = true)
    {
        if (state)
        {
            audioSource.Play();
        }
        else
        {
            audioSource.Stop();
        }
    }
    public void Reposition(Transform newPosition)
    {
        chairRigidBody.MovePosition(newPosition.position);
    }

    public void OnMPPauseOrder(PauseOrder message)
    {
        isMPPauseLocked = false;
        PauseMovement(message.state);
        Debug.Log("Pause Order Recieved, State: " + message.state);
    }

    private void RequestMPHighscore(string name, bool valid)
    {
        SendHighscoreRequest(name, valid, timer);
    }

    public void OnHighscoreOrder(HighscoreOrder highscoreMessage)
    {
        if (highscoreMessage.valid)
        {
            string[] message = new string[4];
            message[0] = "_";
            message[1] = System.DateTime.Today.ToShortDateString();
            message[2] = highscoreMessage.time.ToString();
            message[3] = highscoreMessage.name;
            fileHandler.WriteHighscore(message);
        }
        if (waitingForOpponent == OpponentHighscoreStatus.recievedFirst)
        {
            ReturnToMainMenu();
        }
        else
        {
            waitingForOpponent = OpponentHighscoreStatus.recievedFirst;
        }
        Debug.Log("Highscore Order Recieved");
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(1);
        Destroy(networkManager);
    }

    public bool IsMoving()
    {
        return isMoving;
    }

    public void OnMPSkipButtonPressed()
    {
        AudioManager.PlayButtonClickSound();
        ReturnToMainMenu();
    }
}
