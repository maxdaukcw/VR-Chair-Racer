using UnityEngine;

public class FirstFrameSetupTool : MonoBehaviour
{
    // Re-Center Tool
    public ReCenterTool reCenterTool;
    public VRUI ui;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        reCenterTool.Rotate(new(0, 0, 0));
        ui.UpdateUIRotationImmediately();
        this.gameObject.SetActive(false);
    }
}
