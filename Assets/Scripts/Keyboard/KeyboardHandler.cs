using TMPro;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardHandler : MonoBehaviour
{
    // Internal Logic
    List<Key> keys;
    string message = "";
    bool capsLock = false;
    bool uppercase = false;

    // Keyboard Logic
    public string firstRowKeys;
    public string secondRowKeys;
    public string thirdRowKeys;
    public string fourthRowKeys;
    public Transform firstRowContainer;
    public Transform secondRowContainer;
    public Transform thirdRowContainer;
    public Transform fourthRowContainer;
    public GameObject keyPrefab;

    // Text Field Logic
    public TextMeshProUGUI textField;
    public RaceUIHandler raceUIHandler;

    // Sound Logic
    VRUI ui;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeKeyboard();
        ui = GameObject.FindFirstObjectByType<VRUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HandleInput(string input)
    {
        message += input;
        textField.text = message;
        if (uppercase && !capsLock)
        {
            OnShiftPressed();
        }
        else
        {
            ui.PlayKeyboardClickSound();
        }
    }

    public void OnShiftPressed()
    {
        uppercase = !uppercase;
        foreach (Key key in keys)
        {
            key.Shift();
        }
        if (capsLock)
        {
            capsLock = false;
        }
        ui.PlayKeyboardClickSound();
    }

    public void OnDeletePressed()
    {
        message = message.Substring(0, message.Length - 1);
        textField.text = message;
        ui.PlayKeyboardClickSound();
    }

    public void OnCapsLockPressed()
    {
        uppercase = !uppercase;
        capsLock = !capsLock;
        foreach (Key key in keys)
        {
            key.Shift();
        }
        ui.PlayKeyboardClickSound();
    }
    public void OnSpacePressed()
    {
        message += " ";
        textField.text = message;
        ui.PlayKeyboardClickSound();
    }
    public void OnEnterPressed()
    {
        message = "";
        raceUIHandler.ShowKeyboard(false);
        ui.PlayKeyboardClickSound();
    }

    void InitializeKeyboard()
    {
        keys = new List<Key>();
        foreach (char item in firstRowKeys)
        {
            GameObject keyObject = GameObject.Instantiate(keyPrefab);
            Key key = keyObject.GetComponent<Key>();
            key.SetKey(this, item.ToString());
            keys.Add(key);
            keyObject.transform.SetParent(firstRowContainer, false);
        }
        foreach (char item in secondRowKeys)
        {
            GameObject keyObject = GameObject.Instantiate(keyPrefab);
            Key key = keyObject.GetComponent<Key>();
            key.SetKey(this, item.ToString(), item.ToString().ToUpperInvariant());
            keys.Add(key);
            keyObject.transform.SetParent(secondRowContainer, false);
        }
        foreach (char item in thirdRowKeys)
        {
            GameObject keyObject = GameObject.Instantiate(keyPrefab);
            Key key = keyObject.GetComponent<Key>();
            key.SetKey(this, item.ToString(), item.ToString().ToUpperInvariant());
            keys.Add(key);
            keyObject.transform.SetParent(thirdRowContainer, false);
        }
        foreach (char item in fourthRowKeys)
        {
            GameObject keyObject = GameObject.Instantiate(keyPrefab);
            Key key = keyObject.GetComponent<Key>();
            key.SetKey(this, item.ToString(), item.ToString().ToUpperInvariant());
            keys.Add(key);
            keyObject.transform.SetParent(fourthRowContainer, false);
        }
    }
}
