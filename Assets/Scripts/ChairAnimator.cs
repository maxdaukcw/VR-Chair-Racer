using UnityEngine;

public class ChairAnimator : MonoBehaviour
{
    // Game Objects
    public Transform legsAnchor;
    public Transform[] wheels;
    public Transform backRestAnchor;
    MovementSystem movementSystem;
    ReCenterTool reCenterTool;

    // Logic
    public bool animateDirectionViaReCenterTool = false;
    public bool animateWheels = false;
    public bool animateBackRest = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movementSystem = GameObject.FindFirstObjectByType<MovementSystem>();
        reCenterTool = GameObject.FindFirstObjectByType<ReCenterTool>();
    }

    // Update is called once per frame
    void Update()
    {
        // Rotate chair via ReCenter Tool
        if (animateDirectionViaReCenterTool)
        {
            Vector3 originalEuler = this.transform.eulerAngles;
            this.transform.rotation = Quaternion.Euler(originalEuler.x, reCenterTool.GetChairTrackerEuler().y, originalEuler.z);
        }

        // Rotate legs facing worldspace forwards
        legsAnchor.rotation = Quaternion.Euler(legsAnchor.eulerAngles.x, 0, legsAnchor.eulerAngles.z);

        // Rotate wheels facing driving direction
        if (animateWheels && movementSystem.IsMoving())
        {
            foreach (Transform wheel in wheels)
            {
                wheel.rotation = Quaternion.Euler(wheel.eulerAngles.x, this.transform.eulerAngles.y + 90f, wheel.eulerAngles.z);
            }
        }

        // Animate Backrest
        if (animateBackRest)
        {
            backRestAnchor.rotation = Quaternion.Euler(reCenterTool.GetChairTrackerEuler().x, backRestAnchor.eulerAngles.y, backRestAnchor.eulerAngles.z);
        }
    }
}
