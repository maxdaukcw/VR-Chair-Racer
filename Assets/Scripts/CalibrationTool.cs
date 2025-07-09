using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class CalibrationTool : MonoBehaviour
{
    // Debug
    public TextMeshProUGUI debugText;
    public bool showDebugText;

    // Text Fields & UI
    public GameObject reCenterText;
    public GameObject leanForwardText;
    public GameObject leanBackwardText;

    // Tracking Origin
    public Transform trackingOrigin;
    public Transform centerEye;
    public Transform chairTracker;

    // Re-Center Tool
    public ReCenterTool reCenterTool;

    // Data Writing
    public FileHandler fileHandler;

    // Internal Logic
    int state = 0;
    float forwadValue;
    float backwardValue;

    // Chair
    ChairAnimator chairAnimator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Debug
        debugText.gameObject.SetActive(showDebugText);
        chairAnimator = GameObject.FindFirstObjectByType<ChairAnimator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPrimaryButtonPressed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            float value;
            switch (state)
            {
                case 0:
                    // Re-Center
                    DoCalibrationReCenter();
                    break;
                case 1:
                    leanForwardText.SetActive(false);
                    leanBackwardText.SetActive(true);

                    // Save forward position
                    value = reCenterTool.GetRealativeChairTrackerEuler().x;
                    if (value < 180f)
                    {
                        value += 360f;
                    }
                    forwadValue = value;

                    // Debug
                    debugText.text = value.ToString();

                    state = 2;
                    break;
                case 2:
                    // Save backward position
                    value = reCenterTool.GetRealativeChairTrackerEuler().x;
                    backwardValue = value;
                    fileHandler.SaveBackrestData(forwadValue, backwardValue);

                    // Debug
                    debugText.text = value.ToString();

                    // Load Main Menue
                    SceneManager.LoadScene(1);
                    break;
                default:
                    state = 0;
                    break;
            }
            AudioManager.PlayControllerButtonPressedSound();
        }
    }

    public void OnSecondaryButtonPressed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            DoCalibrationReCenter();
            AudioManager.PlayControllerButtonPressedSound();
        }
    }

    void DoCalibrationReCenter()
    {
        reCenterTool.CalibrationReCenter();
        chairAnimator.animateDirectionViaReCenterTool = true;
        chairAnimator.animateBackRest = true;
        reCenterText.SetActive(false);
        leanForwardText.SetActive(true);
        leanBackwardText.SetActive(false);
        state = 1;

        // Debug
        debugText.text = "Recenter";
    }

    public void ShowDebugText(string text)
    {
        if (showDebugText)
        {
            debugText.text = text;
        }
    }
}
