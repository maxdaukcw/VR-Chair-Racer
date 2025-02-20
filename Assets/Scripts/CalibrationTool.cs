using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System.IO;

public class CalibrationTool : MonoBehaviour
{
    // Debug
    public TextMeshProUGUI debugText;
    public bool showDebugText;

    // Text Fields
    public GameObject reCenterText;
    public GameObject leanForwardText;
    public GameObject leanBackwardText;

    // Tracking Origin
    public Transform trackingOrigin;
    public Transform centerEye;
    public Transform chairTracker;

    // Re-Center Tool
    public ReCenterTool reCenterTool;

    // Internal Logic
    int state = 0;
    OVRDisplay ovrDisplay;
    FileStream file;
    TextWriter writer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ovrDisplay = OVRManager.display;
        ovrDisplay.RecenteredPose += OnReCenter;
        string directoryPath = Application.persistentDataPath + "/Data/";
        string filePath = directoryPath + "CalibrationData.txt";
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
        else
        {
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
        }
        file = File.Create(filePath);
        file.Close();
        writer = new StreamWriter(filePath);

        // Debug
        Debug.Log(filePath);
        debugText.gameObject.SetActive(showDebugText);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPrimaryButtonPressed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            string data;
            float value;
            switch (state)
            {
                case 0:
                    // Re-Center
                    DoDebugReCenter();
                    break;
                case 1:
                    leanForwardText.SetActive(false);
                    leanBackwardText.SetActive(true);

                    // Save forward position
                    value = chairTracker.eulerAngles.x;
                    if (value < 180f)
                    {
                        value += 360f;
                    }
                    data = value.ToString();
                    writer.WriteLine(data);

                    // Debug
                    debugText.text = data;

                    state = 2;
                    break;
                case 2:
                    // Save backward position
                    value = chairTracker.eulerAngles.x;
                    data = value.ToString();
                    writer.WriteLine(data);
                    writer.Close();

                    // Debug
                    debugText.text = data;

                    // Load Main Menue
                    SceneManager.LoadScene(1);
                    break;
                default:
                    state = 0;
                    break;
            }
        }
    }

    void DoDebugReCenter()
    {
        if (showDebugText)
        {
            ovrDisplay.RecenterPose();
        }
    }

    void OnReCenter()
    {
        if (state == 0)
        {
            reCenterText.SetActive(false);
            leanForwardText.SetActive(true);
            state = 1;
            reCenterTool.Rotate(new(0, 0, 0));
        }
        else
        {
            reCenterText.SetActive(true);
            leanForwardText.SetActive(false);
            leanBackwardText.SetActive(false);
            state = 0;
        }
        debugText.text = "Recenter";
        Debug.Log("Recenter");
    }
}
