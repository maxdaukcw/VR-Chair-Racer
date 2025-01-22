using TMPro;
using UnityEngine;

public class Key : MonoBehaviour
{
    // Internal Logic
    KeyboardHandler keyboard;
    string lowercase;
    string uppercase;
    bool shouldReturnLowerCase = true;

    // Visuals
    public TextMeshProUGUI text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetKey(KeyboardHandler keyboardHandler, string lower, string upper = "")
    {
        keyboard = keyboardHandler;
        lowercase = lower;
        uppercase = upper;
        text.text = lowercase;
    }

    public void OnKeyPressed()
    {
        if (shouldReturnLowerCase)
        {
            keyboard.HandleInput(lowercase);
        }
        else
        {
            keyboard.HandleInput(uppercase);
        }
    }

    public void Shift()
    {
        if (uppercase != "")
        {
            shouldReturnLowerCase = !shouldReturnLowerCase;
            if (shouldReturnLowerCase)
            {
                text.text = lowercase;
            }
            else
            {
                text.text = uppercase;
            }
        }
    }
}
