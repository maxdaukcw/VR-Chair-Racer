using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RaceUIHandler : MonoBehaviour
{
    
    // UI Elements
    public TextMeshProUGUI countdownText;
    public GameObject highscoreKeyboard;
    public GameObject highscoreInputUI;
    public Text nameField;

    public GameObject raycast;

    // Logic
    public MovementSystem player;
    bool hasEnteredName;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
        else
        {
            countdownText.gameObject.SetActive(false);
        }
    }

    public void ActivateHighscoreInput()
    {
        highscoreInputUI.SetActive(true);
        raycast.SetActive(true);
        ShowKeyboard(true);
    }

    public void ShowKeyboard(bool state)
    {
        highscoreKeyboard.SetActive(state);
    }
    public void OnNameEntered()
    {
        if (nameField.text != "")
        {
            hasEnteredName = true;
        }
        ShowKeyboard(false);
    }
    public void OnHigscoreAccept(bool valid)
    {
        if (hasEnteredName && valid)
        {
            player.WriteHigscoreEntry(nameField.text);
        }
        SceneManager.LoadScene(1);
    }
}
