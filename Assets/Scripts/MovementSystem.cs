using UnityEngine;

public class MovementSystem : MonoBehaviour
{
    //debug
    float timer;
    float waitTime= 3f;
    bool isMoving = false;

    //Game Objects
    public Transform trackingOrigin;
    public Transform chairTracker;
    public Rigidbody chairRigidBody;
    public Transform rayOrigin;

    //Physics Calculation
    float speed = 1f;
    float drag = 1f;
    Vector3 lastFixedUpdateDirection;

    //Physics Behaviour
    Quaternion targetRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lastFixedUpdateDirection = new (chairTracker.forward.x, 0f, chairTracker.forward.z);
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > waitTime) // temporary debug delay
        {
            isMoving = true;
        }
        else
        {
            timer += Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        if (isMoving)
        {
            // Physics
            Vector3 direction = chairTracker.forward;
            direction.y = 0f;
            direction.Normalize();
            lastFixedUpdateDirection = direction;
            direction = drag * speed * direction;
            chairRigidBody.linearVelocity = new( direction.x, chairRigidBody.linearVelocity.y, direction.z);
            chairRigidBody.rotation = Quaternion.LookRotation(direction);
            Debug.Log(chairRigidBody.linearVelocity);

            //Rotation to floor
            if (Physics.Raycast(rayOrigin.position, -rayOrigin.up, out RaycastHit hit, 0.5f))
            {
                trackingOrigin.rotation = hit.transform.rotation;
            }
        }
    }
}
