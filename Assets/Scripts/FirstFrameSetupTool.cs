using UnityEngine;

public class FirstFrameSetupTool : MonoBehaviour
{
    // Re-Center Tool
    public ReCenterTool reCenterTool;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        reCenterTool.LoadDataFromFile();
        // Debug
        //reCenterTool.ReCenter(new (0, 0, 0), 0);
        reCenterTool.Rotate(0);
        this.gameObject.SetActive(false);
    }
}
