using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;
using UnityEngine.InputSystem;

public class MainMenuManager : MonoBehaviour
{
    // UI Elements
    public GameObject mainMenuView;
    public GameObject highscoreView;
    VRUI ui;

    // Higscore Logic
    public FileHandler fileHandler;
    public GameObject highscoreContent;
    public GameObject highscoreEntryPrefab;

    // ReCenter Tool
    public ReCenterTool reCenterTool;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadHighscores();
        ui = GameObject.FindFirstObjectByType<VRUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnSinglePlayerButtonPressed()
    {
        ui.PlayButtonClickSound();
        SceneManager.LoadScene(2);
    }

    public void OnMultiplayerButtonPressed()
    {

    }

    public void OnReCenterButtonPressed()
    {
        ui.PlayButtonClickSound();
        SceneManager.LoadScene(0);
    }
    public void OnHighscoreButtonPressed()
    {
        ui.PlayButtonClickSound();
        mainMenuView.SetActive(false);
        highscoreView.SetActive(true);
    }

    public void OnBackButtonPressed()
    {
        ui.PlayButtonClickSound();
        highscoreView.SetActive(false);
        mainMenuView.SetActive(true);
    }

    void LoadHighscores()
    {
        SortedList<float, (string, string)> highscoreEntries = fileHandler.GetHighscores();
        foreach (var entry in highscoreEntries)
        {
            GameObject entryPrefab = GameObject.Instantiate(highscoreEntryPrefab);
            TextMeshProUGUI name = entryPrefab.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI date = entryPrefab.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI time = entryPrefab.transform.GetChild(2).GetComponent<TextMeshProUGUI>();
            (name.text, date.text) = entry.Value;
            time.text = entry.Key.ToString() + "s";
            entryPrefab.transform.SetParent(highscoreContent.transform, false);
        }
    }

    public void OnSampleButtonPressed()
    {
        ui.PlayButtonClickSound();
        SceneManager.LoadScene(3);
    }

    public void OnTrackingTestButtonPressed()
    {
        ui.PlayButtonClickSound();
        SceneManager.LoadScene(4);
    }

    public void OnReCenterInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            reCenterTool.ReCenter(reCenterTool.worldSpacepositionMarker.position, reCenterTool.worldSpacepositionMarker.eulerAngles.y);
            ui.PlayControllerButtonPressedSound();
        }
    }
}
