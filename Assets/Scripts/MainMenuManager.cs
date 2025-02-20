using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    // UI Elements
    public GameObject mainMenuView;
    public GameObject highscoreView;

    // Higscore Logic
    TextReader textReader;
    public GameObject highscoreContent;
    public GameObject highscoreEntryPrefab;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string highscoreFilePath = Application.persistentDataPath + "/Data/HighScoreData.txt";
        if (File.Exists(highscoreFilePath))
        {
            textReader = new StreamReader(highscoreFilePath);
            LoadHighscores();
            textReader.Close();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnSinglePlayerButtonPressed()
    {
        SceneManager.LoadScene(2);
    }

    public void OnMultiplayerButtonPressed()
    {

    }

    public void OnReCenterButtonPressed()
    {
        SceneManager.LoadScene(0);
    }
    public void OnHighscoreButtonPressed()
    {
        mainMenuView.SetActive(false);
        highscoreView.SetActive(true);
    }

    public void OnBackButtonPressed()
    {
        highscoreView.SetActive(false);
        mainMenuView.SetActive(true);
    }

    void LoadHighscores()
    {
        SortedList<float, (string, string)> highscoreEntries = new SortedList<float, (string, string)>();
        while (textReader.ReadLine() == "_")
        {
            string date = textReader.ReadLine();
            float time = float.Parse(textReader.ReadLine());
            string name = textReader.ReadLine();
            highscoreEntries.Add(time, (name, date));
        }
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
        SceneManager.LoadScene(3);
    }
}
