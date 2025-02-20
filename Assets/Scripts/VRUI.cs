using UnityEngine;

public class VRUI : MonoBehaviour
{
    public GameObject canvas;
    public GameObject centerEye;
    public float distance = 6f;
    public float hight = 1.5f;
    public float adjustMargin = 20f;
    public float adjustSpeed = 10f;
    bool isInFocus = true;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas.transform.Translate(new(0, hight, distance));
    }

    // Update is called once per frame
    void Update()
    {
        float headRotation = centerEye.transform.localEulerAngles.y;
        float canvasRotation = transform.localEulerAngles.y;
        Debug.Log(headRotation);
        if (headRotation - canvasRotation > 180)
        {
            canvasRotation += 360;
        }
        else
        {
            if (canvasRotation - headRotation > 180)
            {
                headRotation += 360;
            }
        }
        if (isInFocus)
        {
            if (!(headRotation > canvasRotation - adjustMargin && canvasRotation + adjustMargin > headRotation))
            {
                isInFocus = false;
            }
        }
        else
        {
            if (canvasRotation < headRotation)
            {
                canvasRotation = Mathf.Clamp(canvasRotation + adjustSpeed * Time.deltaTime, canvasRotation, headRotation);
            }
            else
            {
                canvasRotation = Mathf.Clamp(canvasRotation - adjustSpeed * Time.deltaTime, headRotation, canvasRotation);
            }
            if (canvasRotation == headRotation)
            {
                isInFocus = true;
            }
            transform.SetLocalPositionAndRotation(new(0, 0, 0), Quaternion.Euler(0, canvasRotation, 0));
        }
    }
    public void UpdateUIRotationImmediately()
    {
        transform.SetLocalPositionAndRotation(new(0, 0, 0), Quaternion.Euler(0, centerEye.transform.localEulerAngles.y, 0));
    }
}
