using UnityEngine;
using static NetworkMessages;

public class Accelerator : MonoBehaviour
{
    // Game Objects
    public MeshRenderer headBox;
    public MeshRenderer handBox;
    public LineRenderer line;

    // Materials
    public Material deactivatedHeadMaterial;
    public Material partialActivatedHeadMaterial;
    public Material activatedHeadMaterial;
    public Material deactivatedHandMaterial;
    public Material partialActivatedHandMaterial;
    public Material activatedHandMaterial;
    public Material deactivatedLineMaterial;
    public Material partialActivatedLineMaterial;
    public Material activatedLineMaterial;

    // Spawn Configuration
    public int headPosition = 3;
    public int handPosition = 5;
    public Transform[] spawnpositions;

    // Internal Logic
    bool isActivatedHeadBox = false;
    bool isActivatedHandBox = false;
    bool isCooldown = false;
    float timer = 5f;

    // Multiplayer Logic
    bool isMPMatch = false;
    int mpIndex;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CheckSpawnConfiguration();
        headBox.gameObject.transform.position = spawnpositions[headPosition].position;
        handBox.gameObject.transform.position = spawnpositions[handPosition].position;
        line.SetPosition(0, spawnpositions[headPosition].position);
        line.SetPosition(1, spawnpositions[handPosition].position);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (isCooldown)
        {
            timer -= Time.fixedDeltaTime;
            if (timer <= 0f)
            {
                if (!isMPMatch)
                {
                    headBox.gameObject.SetActive(true);
                    handBox.gameObject.SetActive(true);
                    line.gameObject.SetActive(true);
                }
                else
                {
                    BroadcastAcceleratorState(AcceleratorComponentState.deactivated, AcceleratorComponentState.deactivated);
                }
                timer = 5f;
                isCooldown = false;
            }
        }
    }

    public void OnHeadboxEnter(MovementSystem player)
    {
        isActivatedHeadBox = true;
        IsActivated(player);
    }

    public void OnHandboxEnter(MovementSystem player)
    {
        isActivatedHandBox = true;
        IsActivated(player);
    }

    public void OnHeadboxExit(MovementSystem player)
    {
        if (isActivatedHandBox)
        {
            DeActivateAccelerator();
        }
        else
        {
            isActivatedHeadBox = false;
            IsActivated(player);
        }
    }

    public void OnHandboxExit(MovementSystem player)
    {
        if (isActivatedHeadBox)
        {
            DeActivateAccelerator();
        }
        else
        {
            isActivatedHandBox = false;
            IsActivated(player);
        }
    }

    void IsActivated(MovementSystem player)
    {
        if (!isMPMatch)
        {
            if (isActivatedHeadBox == isActivatedHandBox)
            {
                if (isActivatedHeadBox)
                {
                    headBox.material = activatedHeadMaterial;
                    handBox.material = activatedHandMaterial;
                    line.material = activatedLineMaterial;
                    AudioManager.PlayAcceleratorSound();
                    player.AddBoost();
                }
                else
                {
                    headBox.material = deactivatedHeadMaterial;
                    handBox.material = deactivatedHandMaterial;
                    line.material = deactivatedLineMaterial;
                }
            }
            else
            {
                if (isActivatedHeadBox)
                {
                    headBox.material = activatedHeadMaterial;
                    handBox.material = partialActivatedHandMaterial;
                    line.material = partialActivatedLineMaterial;
                }
                else
                {
                    headBox.material = partialActivatedHeadMaterial;
                    handBox.material = activatedHandMaterial;
                    line.material = partialActivatedLineMaterial;
                }
            }
            if (player == null)
            {
                headBox.gameObject.SetActive(false);
                handBox.gameObject.SetActive(false);
                line.gameObject.SetActive(false);
            }
        }
        else
        {
            AcceleratorComponentState headBoxState;
            AcceleratorComponentState handBoxState;
            if (isActivatedHeadBox == isActivatedHandBox)
            {
                if (isActivatedHeadBox)
                {
                    headBoxState = AcceleratorComponentState.activated;
                    handBoxState = AcceleratorComponentState.activated;
                    AudioManager.PlayAcceleratorSound();
                    player.AddBoost();
                }
                else
                {
                    headBoxState = AcceleratorComponentState.deactivated;
                    handBoxState = AcceleratorComponentState.deactivated;
                }
            }
            else
            {
                if (isActivatedHeadBox)
                {
                    headBoxState = AcceleratorComponentState.activated;
                    handBoxState = AcceleratorComponentState.partial;
                }
                else
                {
                    headBoxState = AcceleratorComponentState.partial;
                    handBoxState = AcceleratorComponentState.activated;
                }
            }
            if (player == null)
            {
                headBoxState = AcceleratorComponentState.turnedOff;
                handBoxState = AcceleratorComponentState.turnedOff;
            }
            BroadcastAcceleratorState(headBoxState, handBoxState);
        }
    }

    void DeActivateAccelerator()
    {
        isCooldown = true;
        isActivatedHeadBox = false;
        isActivatedHandBox = false;
        IsActivated(null);
    }

    void CheckSpawnConfiguration()
    {
        // Check for valid Head and Hand positions
        if (headPosition < 0)
        {
            headPosition = 0;
        }
        else
        {
            if (headPosition >= spawnpositions.Length)
            {
                headPosition = spawnpositions.Length - 1;
            }
        }
        if (handPosition < 0)
        {
            handPosition = 0;
        }
        else
        {
            if (handPosition >= spawnpositions.Length)
            {
                handPosition = spawnpositions.Length - 1;
            }
        }
        if (headPosition == handPosition)
        {
            handPosition++;
            if (handPosition >= spawnpositions.Length)
            {
                handPosition = spawnpositions.Length - 2;
            }
        }
    }

    public void RegisterAcceleratorForMP(int index)
    {
        isMPMatch = true;
        mpIndex = index;
    }

    public void BroadcastAcceleratorState(AcceleratorComponentState headBoxState, AcceleratorComponentState handBoxState)
    {
        SendAcceleratorStateRequest(mpIndex, headBoxState, handBoxState);
    }

    public void ApplyAcceleratorComponentStates(AcceleratorComponentState headBoxState, AcceleratorComponentState handBoxState)
    {
        headBox.gameObject.SetActive(true);
        handBox.gameObject.SetActive(true);
        line.gameObject.SetActive(true);
        switch (headBoxState)
        {
            case AcceleratorComponentState.turnedOff:
                headBox.gameObject.SetActive(false);
                break;
            case AcceleratorComponentState.deactivated:
                headBox.material = deactivatedHeadMaterial;
                break;
            case AcceleratorComponentState.partial:
                headBox.material = partialActivatedHeadMaterial;
                break;
            case AcceleratorComponentState.activated:
                headBox.material = activatedHeadMaterial;
                break;
            default:
                break;
        }
        switch (handBoxState)
        {
            case AcceleratorComponentState.turnedOff:
                handBox.gameObject.SetActive(false);
                break;
            case AcceleratorComponentState.deactivated:
                handBox.material = deactivatedHandMaterial;
                break;
            case AcceleratorComponentState.partial:
                handBox.material = partialActivatedHandMaterial;
                break;
            case AcceleratorComponentState.activated:
                handBox.material = activatedHandMaterial;
                break;
            default:
                break;
        }
        if (headBoxState == handBoxState)
        {
            if (headBoxState == AcceleratorComponentState.activated)
            {
                line.material = activatedLineMaterial;
            }
            else
            {
                if (headBoxState == AcceleratorComponentState.deactivated)
                {
                    line.material = deactivatedLineMaterial;
                }
                else
                {
                    line.gameObject.SetActive(false);
                }
            }
        }
        else
        {
            line.material = partialActivatedLineMaterial;
        }
    }
}
