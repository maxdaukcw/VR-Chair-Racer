using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Mirror;
using System.Net.Sockets;
using System.Net;

public class RaceUIHandler : MonoBehaviour
{
    // UI Elements
    public TextMeshProUGUI countdownText;
    public GameObject highscoreKeyboard;
    public GameObject highscoreInputUI;
    public TextMeshProUGUI nameField;
    public GameObject wrongDirectionText;
    public GameObject roundCounter;
    public TextMeshProUGUI roundCounterText;
    public GameObject pauseScreen;
    public GameObject mpPauseConnectMessage;
    public TextMeshProUGUI ipAdressText;
    public GameObject waitingForOpponentScreen;
    float wrongDirectionTimer;
    bool showWrongDirection;
    bool suppressWrongDirection = false;
    float roundCounterTimer = 0f;

    public GameObject raycast;
    public VRUI vrui;

    // Black Screen Logic
    public Camera blackScreen;
    public Camera centerEye;
    public Camera rightEye;
    public Camera leftEye;
    bool isBlackScreen = false;
    float blackScreenTimer = 1f;

    // Logic
    public MovementSystem player;
    public bool isNotSample = true;

    // Multiplayer Logic
    public bool isMPMatch = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (showWrongDirection)
        {
            wrongDirectionTimer -= Time.deltaTime;
            if (wrongDirectionTimer <= 0f)
            {
                showWrongDirection = false;
                wrongDirectionText.SetActive(false);
            }
        }
        if (roundCounterTimer > 0f)
        {
            roundCounterTimer -= Time.deltaTime;
            if (roundCounterTimer <= 0f)
            {
                roundCounter.SetActive(false);
            }
        }
    }

    private void FixedUpdate()
    {
        if (isBlackScreen)
        {
            blackScreenTimer -= Time.fixedDeltaTime;
            if (blackScreenTimer <= 0f)
            {
                isBlackScreen = false;
                suppressWrongDirection = false;
                blackScreenTimer = 1f;
                ActivateBlackScreen(false);
            }
        }
    }

    public void UpdateCountDown(bool showCountdown, float time = 3f, float maxTimer = 3f)
    {
        if (showCountdown)
        {
            if (time < maxTimer)
            {
                if (time > 0f)
                {
                    countdownText.text = Mathf.CeilToInt(time).ToString();
                }
                else
                {
                    countdownText.text = "Go!";
                }
            }
        }
        countdownText.gameObject.SetActive(showCountdown);
    }

    public void ShowPauseText(bool state = true, bool isMPConnect = false)
    {
        if (state)
        {
            countdownText.gameObject.SetActive(false);
            roundCounterText.gameObject.SetActive(false);
            wrongDirectionText.SetActive(false);
        }
        pauseScreen.SetActive(state);
        mpPauseConnectMessage.SetActive(isMPConnect);
        ipAdressText.gameObject.SetActive(isMPConnect);
        if (isMPConnect)
        {
            /*NetworkManager networkManager = GameObject.FindFirstObjectByType<NetworkManager>();
            ipAdressText.text = "IP: " + networkManager.networkAddress;*/
            if (NetworkServer.active)
            {
                string ip = GetLocalIPAddress();
                ipAdressText.text = "IP: " + ip;
            }
        }
        raycast.SetActive(state);
    }

    public void ActivateHighscoreInput()
    {
        suppressWrongDirection = true;
        highscoreInputUI.SetActive(true);
        raycast.SetActive(true);
        ShowKeyboard(true);
        vrui.adjustMargin = 60f;
    }

    public void ShowKeyboard(bool state)
    {
        highscoreKeyboard.SetActive(state);
    }
    public void OnHigscoreAccept(bool valid)
    {
        valid = valid && isNotSample && nameField.text != "";
        player.WriteHigscoreEntry(nameField.text, valid, isMPMatch);
        if (isMPMatch)
        {
            ShowKeyboard(false);
            highscoreInputUI.SetActive(false);
            waitingForOpponentScreen.SetActive(true);
        }
    }

    public void ShowWrongDirectionText()
    {
        wrongDirectionText.SetActive(!suppressWrongDirection);
        wrongDirectionTimer = 2f;
        showWrongDirection = !suppressWrongDirection;
    }

    public void HandleReSpawnVisuals()
    {
        isBlackScreen = true;
        suppressWrongDirection = true;
        ActivateBlackScreen();
    }

    public void ShowRoundCounter(int round, int maxRounds)
    {
        roundCounterTimer = 2f;
        roundCounterText.text = "Round\n"+ round + "/" + maxRounds;
        roundCounter.SetActive(true);
    }

    void ActivateBlackScreen(bool state = true)
    {
        centerEye.gameObject.SetActive(!state);
        leftEye.gameObject.SetActive(!state);
        rightEye.gameObject.SetActive(!state);
        blackScreen.gameObject.SetActive(state);
    }

    string GetLocalIPAddress()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
                return ip.ToString();
        }
        return "No local IPv4 address found.";
    }
}
