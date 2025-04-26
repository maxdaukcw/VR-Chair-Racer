using UnityEngine;

public class FirstFrameSetupTool : MonoBehaviour
{
    // Re-Center Tool
    public ReCenterTool reCenterTool;

    // Start Position
    public Transform startPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        reCenterTool.LoadDataFromFile();
        reCenterTool.RePosition(startPosition.position, 0);
        this.gameObject.SetActive(false);
    }
}
