using UnityEngine;

public class ReCenterTool : MonoBehaviour
{
    // Tracked Objects
    public Transform worldSpacepositionMarker;
    public Transform trackingOrigin;
    public Transform centerEye;
    public Transform leftController;
    public VRUI ui;

    // Internal Logic
    public Transform chairTracker;
    Vector3 trackingOriginOffset;
    Quaternion trackingOriginRotationOffset;
    Quaternion controllerForwardRotationOffset;
    float uiHight;

    // File Management
    public FileHandler fileHandler;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ReCenter(Vector3 targetPosition, float targetRotation)
    {
        float currentRotation = centerEye.eulerAngles.y;
        float rotationValue = trackingOrigin.localEulerAngles.y + targetRotation - currentRotation;
        trackingOrigin.localEulerAngles = new(0, rotationValue, 0);

        Vector3 currentPosition = centerEye.position;
        Vector3 position = trackingOrigin.localPosition + targetPosition - currentPosition;
        position.y = 0;
        trackingOrigin.localPosition = position;

        trackingOriginOffset = trackingOrigin.localPosition;
        trackingOriginRotationOffset = trackingOrigin.localRotation;
        chairTracker.SetPositionAndRotation(chairTracker.position, Quaternion.Euler(0, currentRotation, 0));
        controllerForwardRotationOffset = chairTracker.localRotation;
        uiHight = centerEye.localPosition.y;
        fileHandler.SaveTrackingData(trackingOriginOffset, trackingOriginRotationOffset, controllerForwardRotationOffset, uiHight);
        UpdateUI();
    }

    public void Rotate(float targetRotation)
    {
        float currentRotation = centerEye.eulerAngles.y;
        float rotationValue = trackingOrigin.localEulerAngles.y + targetRotation - currentRotation;
        trackingOrigin.localEulerAngles = new(0, rotationValue, 0);

        trackingOriginRotationOffset = trackingOrigin.rotation;
        fileHandler.SaveTrackingData(trackingOriginOffset, trackingOriginRotationOffset, controllerForwardRotationOffset, uiHight);
    }

    public void CalibrationReCenter(CalibrationTool calibrationTool)
    {
        // Rotate Forwards
        float targetRotation = worldSpacepositionMarker.eulerAngles.y;
        float currentRotation = centerEye.eulerAngles.y;
        float rotationValue = trackingOrigin.localEulerAngles.y + targetRotation - currentRotation;
        trackingOrigin.localEulerAngles = new(0, rotationValue, 0);

        // Debug
        calibrationTool.ShowDebugText(trackingOrigin.eulerAngles.ToString());

        // Move To Origin
        Vector3 targetPosition = worldSpacepositionMarker.position;
        Vector3 currentPosition = centerEye.position;
        Vector3 position = trackingOrigin.localPosition + targetPosition - currentPosition;
        position.y = 0;
        trackingOrigin.localPosition = position;

        // Debug
        calibrationTool.ShowDebugText(trackingOrigin.position.ToString());

        // Get Tracker Offsets
        trackingOriginOffset = trackingOrigin.localPosition;
        trackingOriginRotationOffset = trackingOrigin.localRotation;
        chairTracker.SetPositionAndRotation(chairTracker.position, Quaternion.Euler(0, 0, 0));
        controllerForwardRotationOffset = chairTracker.localRotation;
        uiHight = centerEye.localPosition.y;

        // Debug
        calibrationTool.ShowDebugText("Got Tracker Offsets");

        fileHandler.SaveTrackingData(trackingOriginOffset, trackingOriginRotationOffset, controllerForwardRotationOffset, uiHight);

        // Debug
        calibrationTool.ShowDebugText("Tracking Data Saved");

        UpdateUI();
    }

    public void LoadDataFromFile()
    {
        trackingOriginOffset = fileHandler.GetTrackingOriginOffset();
        trackingOrigin.localPosition = trackingOriginOffset;

        trackingOriginRotationOffset = fileHandler.GetTrackingOriginRotationOffset();
        trackingOrigin.localRotation = trackingOriginRotationOffset;

        controllerForwardRotationOffset = fileHandler.GetControllerDirectionRotationOffset();
        chairTracker.SetLocalPositionAndRotation(new(0, 0, 0), controllerForwardRotationOffset);
    }

    public Vector3 GetChairTrackerForward()
    {
        return chairTracker.forward;
    }

    void UpdateUI()
    {
        ui.UpdateUIRotationImmediately();
    }
}
