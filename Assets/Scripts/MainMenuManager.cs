using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;
using UnityEngine.InputSystem;
using Meta.WitAi;

public class MainMenuManager : MonoBehaviour
{
    // UI Elements
    public GameObject mainMenuView;
    public GameObject highscoreView;
    public GameObject multiplayerView;
    public GameObject enterIPView;
    public GameObject keyBoard;

    // Higscore Logic
    public FileHandler fileHandler;
    public GameObject highscoreContent;
    public GameObject highscoreEntryPrefab;

    // ReCenter Tool
    public ReCenterTool reCenterTool;

    // Matchmaking
    private GameObject networkManager;
    private Matchmaker matchmaker;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadHighscores();
        matchmaker = FindAnyObjectByType<Matchmaker>().GetComponent<Matchmaker>();
        networkManager = matchmaker.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnSinglePlayerButtonPressed()
    {
        AudioManager.PlayButtonClickSound();
        SceneManager.LoadScene(2);
        Destroy(networkManager);
    }

    public void OnMultiplayerButtonPressed()
    {
        Debug.Log("OnMultiplayerButtonPressed()");
        AudioManager.PlayButtonClickSound();
        StartMultiplayer(true);
    }

    public void OnReCenterButtonPressed()
    {
        AudioManager.PlayButtonClickSound();
        SceneManager.LoadScene(0);
        Destroy(networkManager);
    }
    public void OnHighscoreButtonPressed()
    {
        AudioManager.PlayButtonClickSound();
        mainMenuView.SetActive(false);
        highscoreView.SetActive(true);
    }

    public void OnBackButtonPressed()
    {
        AudioManager.PlayButtonClickSound();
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
        AudioManager.PlayButtonClickSound();
        SceneManager.LoadScene(3);
        Destroy(networkManager);
    }

    public void OnTrackingTestButtonPressed()
    {
        AudioManager.PlayButtonClickSound();
        SceneManager.LoadScene(4);
        Destroy(networkManager);
    }

    public void OnReCenterInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            reCenterTool.ReCenter(reCenterTool.worldSpacepositionMarker.position, reCenterTool.worldSpacepositionMarker.eulerAngles.y);
            AudioManager.PlayControllerButtonPressedSound();
        }
    }

    public void OnQuitButtonPressed()
    {
        AudioManager.PlayButtonClickSound();
        Application.Quit();
    }
    public void StartMultiplayer(bool state)
    {
        Debug.Log("StartMultiplayer(" + state + ")"); 
        mainMenuView.SetActive(!state);
        multiplayerView.SetActive(state);
        enterIPView.SetActive(false);
        keyBoard.SetActive(false);
        matchmaker.StartDiscovery(state);
    }

    public void OnHostNewMPButtonPressed()
    {
        AudioManager.PlayButtonClickSound();
        matchmaker.StartHost();
    }

    public void OnManualMPButtonPressed(bool state)
    {
        AudioManager.PlayButtonClickSound();
        multiplayerView.SetActive(!state);
        enterIPView.SetActive(state);
        keyBoard.SetActive(state);
    }

    public void OnLeaveMPButtonPressed()
    {
        AudioManager.PlayButtonClickSound();
        StartMultiplayer(false);
    }

    public void TryManualConnectionMP(string ip)
    {
        matchmaker.TryConnectingViaIP(ip);
    }
}
