using UnityEngine;

public class GrabbablePole : MonoBehaviour
{
    public Transform grabPoint;
    public Collider triggerCollider;
    public GameObject buttonPrompt;
    public void ButtonPromptEnable()
    {
        buttonPrompt.SetActive(true);
    }
    public void ButtonPromptDisable()
    {
        buttonPrompt.SetActive(false);
    }
}
