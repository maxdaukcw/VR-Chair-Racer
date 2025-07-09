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
    public Transform chairPosition;
    public Transform chairTracker;
    Vector3 trackingOriginOffset;
    Quaternion trackingOriginRotationOffset;
    Vector3 chairPositionOffset;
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
        // Rotate Forwards
        float currentRotation = centerEye.eulerAngles.y;
        float rotationValue = trackingOrigin.localEulerAngles.y + targetRotation - currentRotation;
        trackingOrigin.localEulerAngles = new(0, rotationValue, 0);

        // Debug
        fileHandler.WriteLogEntry("CalibrationReCenter: " + trackingOrigin.eulerAngles.ToString());

        // Move To Origin
        Vector3 currentPosition = centerEye.position;
        Vector3 position = trackingOrigin.localPosition + targetPosition - currentPosition;
        position.y = 0;
        trackingOrigin.localPosition = position;

        // Debug
        fileHandler.WriteLogEntry("CalibrationReCenter: " + trackingOrigin.position.ToString());

        // Get Tracker Offsets
        trackingOriginOffset = trackingOrigin.localPosition;
        trackingOriginRotationOffset = trackingOrigin.localRotation;
        chairPosition.SetPositionAndRotation(new(0, 0, 0), Quaternion.Euler(0, 0, 0));
        chairPositionOffset = chairPosition.localPosition;
        chairTracker.SetPositionAndRotation(chairTracker.position, Quaternion.Euler(0, 0, 0));
        controllerForwardRotationOffset = chairTracker.localRotation;
        uiHight = centerEye.localPosition.y;

        // Debug
        fileHandler.WriteLogEntry("CalibrationReCenter: Got Tracker Offsets");

        fileHandler.SaveTrackingData(trackingOriginOffset, trackingOriginRotationOffset, chairPositionOffset, controllerForwardRotationOffset, uiHight);

        // Debug
        fileHandler.WriteLogEntry("CalibrationReCenter: Tracking Data Saved");

        UpdateUI();
    }

    void Rotate(float targetRotation)
    {
        float currentRotation = chairTracker.eulerAngles.y;
        float rotationValue = trackingOrigin.localEulerAngles.y + targetRotation - currentRotation;
        trackingOrigin.localEulerAngles = new(0, rotationValue, 0);

        trackingOriginRotationOffset = trackingOrigin.rotation;
    }

    public void RePosition(Vector3 targetPosition, float targetRotation)
    {
        Rotate(targetRotation);

        Vector3 currentPosition = chairPosition.position;
        Vector3 position = trackingOrigin.localPosition + targetPosition - currentPosition;
        position.y = 0;
        trackingOrigin.localPosition = position;

        trackingOriginOffset = trackingOrigin.localPosition;
        trackingOriginRotationOffset = trackingOrigin.localRotation;
        fileHandler.SaveTrackingData(trackingOriginOffset, trackingOriginRotationOffset, chairPositionOffset, controllerForwardRotationOffset, uiHight);
        UpdateUI();
    }
    public void CalibrationReCenter()
    {
        // Rotate Forwards
        float targetRotation = worldSpacepositionMarker.eulerAngles.y;
        float currentRotation = centerEye.eulerAngles.y;
        float rotationValue = trackingOrigin.localEulerAngles.y + targetRotation - currentRotation;
        trackingOrigin.localEulerAngles = new(0, rotationValue, 0);

        // Debug
        fileHandler.WriteLogEntry("CalibrationReCenter: " + trackingOrigin.eulerAngles.ToString());

        // Move To Origin
        Vector3 targetPosition = worldSpacepositionMarker.position;
        Vector3 currentPosition = centerEye.position;
        Vector3 position = trackingOrigin.localPosition + targetPosition - currentPosition;
        position.y = 0;
        trackingOrigin.localPosition = position;

        // Debug
        fileHandler.WriteLogEntry("CalibrationReCenter: " + trackingOrigin.position.ToString());

        // Get Tracker Offsets
        trackingOriginOffset = trackingOrigin.localPosition;
        trackingOriginRotationOffset = trackingOrigin.localRotation;
        chairPosition.SetPositionAndRotation(new(0, 0, 0), Quaternion.Euler(0, 0, 0));
        chairPositionOffset = chairPosition.localPosition;
        chairTracker.SetPositionAndRotation(chairTracker.position, Quaternion.Euler(0, 0, 0));
        controllerForwardRotationOffset = chairTracker.localRotation;
        uiHight = centerEye.localPosition.y;

        // Debug
        fileHandler.WriteLogEntry("CalibrationReCenter: Got Tracker Offsets");

        fileHandler.SaveTrackingData(trackingOriginOffset, trackingOriginRotationOffset, chairPositionOffset, controllerForwardRotationOffset, uiHight);

        // Debug
        fileHandler.WriteLogEntry("CalibrationReCenter: Tracking Data Saved");

        UpdateUI();
    }

    public void LoadDataFromFile()
    {
        trackingOriginOffset = fileHandler.GetTrackingOriginOffset();
        trackingOrigin.localPosition = trackingOriginOffset;

        trackingOriginRotationOffset = fileHandler.GetTrackingOriginRotationOffset();
        trackingOrigin.localRotation = trackingOriginRotationOffset;

        chairPositionOffset = fileHandler.GetChairPositionOffset();
        chairPosition.localPosition = chairPositionOffset;

        controllerForwardRotationOffset = fileHandler.GetControllerDirectionRotationOffset();
        chairTracker.SetLocalPositionAndRotation(new(0, 0, 0), controllerForwardRotationOffset);

        uiHight = fileHandler.GetUIHight();
    }

    public Vector3 GetChairTrackerForward()
    {
        return chairTracker.forward;
    }

    public Vector3 GetChairTrackerEuler()
    {
        return chairTracker.eulerAngles;
    }

    public Vector3 GetRealativeChairTrackerEuler()
    {
        Quaternion relativeRotation = Quaternion.Inverse(chairPosition.rotation) * chairTracker.rotation;

        // Convert the relative rotation to Euler angles
        Vector3 relativeEuler = relativeRotation.eulerAngles;
        return relativeEuler;
    }
    public float GetSignedRelativeXRotation()
    {
        // Transform the forward vector of myObject into the local space of target
        Vector3 localForward = chairPosition.InverseTransformDirection(chairTracker.forward);

        // Project that vector onto the YZ plane (to isolate rotation around X)
        Vector3 projectedForward = Vector3.ProjectOnPlane(localForward, Vector3.up);

        // Reference forward direction (in target's local space)
        Vector3 referenceForward = Vector3.forward;

        // Calculate the signed angle around the X axis
        float signedAngleX = Vector3.SignedAngle(referenceForward, projectedForward, Vector3.right);
        //projectedForward = Vector3.ProjectOnPlane(localForward, Vector3.up);  // for Y
        //float signedAngleY = Vector3.SignedAngle(referenceForward, projectedForward, Vector3.up);
        //projectedForward = Vector3.ProjectOnPlane(localForward, Vector3.up);  // for Y
        //float signedAngleZ = Vector3.SignedAngle(referenceForward, projectedForward, Vector3.up);
        //float signedAngleX = Vector3.SignedAngle(chairPosition.forward, chairTracker.forward, Vector3.forward);
        return signedAngleX;
    }
    void UpdateUI()
    {
        ui.UpdateUIRotationImmediately();
    }
}
