using UnityEngine;
using System.Collections.Generic;
using static NetworkMessages;

public class MultiplayerAcceleratorSync : MonoBehaviour
{
    List<Accelerator> accelerators;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int index = 0;
        accelerators = new List<Accelerator>();
        for (int i = 0; i < this.transform.childCount; i++)
        {
            Transform acceleratorRow = this.transform.GetChild(i);
            for (int j = 0; j < acceleratorRow.childCount; j++)
            {
                accelerators.Add(acceleratorRow.GetChild(j).gameObject.GetComponent<Accelerator>());
                accelerators[index].RegisterAcceleratorForMP(index);
                index++;
            }
        }
        SetAcceleratorSync(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnAcceleratorOrder(AcceleratorStateOrder message)
    {
        accelerators[message.index].ApplyAcceleratorComponentStates(message.headBoxState, message.handBoxState);
    }
}
