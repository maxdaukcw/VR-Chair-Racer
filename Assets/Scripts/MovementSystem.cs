using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class MovementSystem : MonoBehaviour
{
    // Race Logic
    float timer = 0;
    public float countdown = 5f;
    bool isMoving = false;
    bool isOngoingRace = true;
    bool isCountdownGracePeriod = false;

    // Game Objects
    public Transform trackingOrigin;
    public Transform chairTracker;
    public Rigidbody chairRigidBody;
    public Transform boxCollider;
    public Transform[] rayOrigins;

    // File Management
    TextReader reader;
    string highscoreDataPath;

    // Physics
    float speed = 0f;
    float drag = 1f;
    Vector3 lastFixedUpdateDirection;
    public float minSpeed = 2f;
    public float maxSpeed = 5f;
    public float speedStep = 0.5f;
    public float forwardPosition = 360f;
    public float backwardPosition = 350f;

    // Rotation
    float rayLength = 0.5f;
    float rotationStep = 0.25f;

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

    // Higscore Input
    public RaceUIHandler uIHandler;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lastFixedUpdateDirection = new (chairTracker.forward.x, 0f, chairTracker.forward.z);
        string path = Application.persistentDataPath + "/Data/";

        // Get Forward & Backward Positions
        string calibrationPath = path + "CalibrationData.txt";
        if (File.Exists(calibrationPath))
        {
            reader = new StreamReader(calibrationPath);
            float fvalue = float.Parse(reader.ReadLine());
            float bvalue = float.Parse(reader.ReadLine());
            reader.Close();
            if (fvalue > bvalue)
            {
                forwardPosition = fvalue;
                backwardPosition = bvalue;
            }
        }

        // Open HighscoreWriter
        highscoreDataPath = path + "HighScoreData.txt";
        if (!File.Exists(highscoreDataPath))
        {
            File.Create(highscoreDataPath);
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
                countdown = 1f;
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
        if (boxCollider.position.y < -5f)
        {
            uIHandler.HandleReSpawnVisuals();
            isRespawning = true;
            speed = 0f;
            Transform lastCheckPoint = FindLastCheckpointPosition();
            trackingOrigin.position = lastCheckPoint.position;
            reCenterTool.Rotate(lastCheckPoint.eulerAngles);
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
        // Regular Movement Logic
        if (isMoving)
        {
            timer += Time.fixedDeltaTime;
            // Physics
            // Get speed
            float backRestRotation = chairTracker.eulerAngles.x;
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

            // Get direction
            Vector3 direction = chairTracker.forward;
            direction.y = 0f;
            direction.Normalize();
            lastFixedUpdateDirection = direction;
            direction = drag * speed * direction;

            // Move
            chairRigidBody.linearVelocity = new(direction.x, chairRigidBody.linearVelocity.y, direction.z);

            // Targeting rotation to floor
            Vector3 targetRotationEulerAngles = FindTargetRotation();
            
            // Rotation step to targetRotation
            Vector3 actualRotationEulerAngles = trackingOrigin.eulerAngles;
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
            trackingOrigin.eulerAngles = actualRotationEulerAngles;
        }

        // Rotation in direction of Chair
        //boxCollider.eulerAngles = new(boxCollider.eulerAngles.x, chairTracker.eulerAngles.y, boxCollider.eulerAngles.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        string tag = other.tag;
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
            default:
                break;
        }
    }

    private void HandleFinishedRace()
    {
        isMoving = false;
        isOngoingRace = false;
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

    private Vector3 FindTargetRotation()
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
            normalSumX += normal.x;
            normalSumY += normal.y;
            normalSumZ += normal.z;
        }
        Vector3 averageNormal = new Vector3(normalSumX / normals.Count, normalSumY / normals.Count, normalSumZ / normals.Count);
        return Quaternion.FromToRotation(Vector3.up, averageNormal).eulerAngles;
    }

    public void WriteHigscoreEntry(string name)
    {
        string[] message = new string[4];
        message[0] = "_";
        message[1] = System.DateTime.Today.ToShortDateString();
        message[2] = timer.ToString();
        message[3] = name;
        File.AppendAllLines(highscoreDataPath, message);
    }
}
