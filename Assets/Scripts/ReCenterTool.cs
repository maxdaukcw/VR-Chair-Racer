using UnityEngine;

public class ReCenterTool : MonoBehaviour
{
    // Tracked Objects
    public Transform trackingOrigin;
    public Transform rightController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ReCenter()
    {
        
    }

    public void Rotate(Vector3 targetRotationEulerAngles)
    {
        trackingOrigin.eulerAngles = targetRotationEulerAngles;
        float chairRotation = rightController.eulerAngles.y;
        float rotationDifference = chairRotation - trackingOrigin.eulerAngles.y;
        trackingOrigin.eulerAngles = new(trackingOrigin.eulerAngles.x, trackingOrigin.eulerAngles.y - rotationDifference, trackingOrigin.eulerAngles.z);
    }
}
