using System.Collections.Generic;
using UnityEngine;

public class StairController : MonoBehaviour
{
    [Header("Stair Settings")]
    public bool CanTrigger = true;
    private bool TrapTriggered = false;
    public bool slideSwitch = false;
    public bool stairsActivated = false;

    [Header("Page Settings")]
    [SerializeField] private List<GameObject> StepList = new List<GameObject>();
    [SerializeField] public GameObject SlidePlayer;
    [SerializeField] public GameObject AntiCheatSlide;

    void Start()
    {
        StepList.Clear();

        // Loop over children (first level)
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform firstLevelChild = transform.GetChild(i);

            if (firstLevelChild.CompareTag("Steps"))
            {
                // Add all grandchildren of this "Steps" child
                for (int j = 0; j < firstLevelChild.childCount; j++)
                {
                    GameObject grandchild = firstLevelChild.GetChild(j).gameObject;
                    StepList.Add(grandchild);
                }
            }

            if (firstLevelChild.CompareTag("SlidePlayer"))
            {
                SlidePlayer = firstLevelChild.gameObject;
            }

            if (firstLevelChild.CompareTag("AntiCheatSlide"))
            {
                AntiCheatSlide = firstLevelChild.gameObject;
            }
        }

   
    }

    void FixedUpdate()
    {
        if (slideSwitch && !TrapTriggered)
        {
            TrapTriggered = true;
            ActivateStairs();
        }
    }

    public void ActivateStairs()
    {
        foreach (GameObject obj in StepList)
        {
            StairSteps stairStep = obj.GetComponent<StairSteps>();
            if (stairStep != null)
            {
                stairStep.isClosing = true;
                stairStep.isOpening = false;
            }
        }

        stairsActivated = true;

        PhysicsMaterial slideMaterial = SlidePlayer.GetComponent<Collider>().material;

        slideMaterial.dynamicFriction = 0f; // Disable friction
        slideMaterial.staticFriction = 0f; // Disable static friction
        slideMaterial.frictionCombine = PhysicsMaterialCombine.Minimum; // Set friction combine to minimum

        SlidePlayer.AddComponent<StopPlayer>();
        AntiCheatSlide.AddComponent<StopPlayer>();

        StopPlayer playerStop = SlidePlayer.GetComponent<StopPlayer>();
        StopPlayer antiCheat = AntiCheatSlide.GetComponent<StopPlayer>();

        playerStop.SlideEffect = 250f; // Set the slide effect value

        antiCheat.SlideEffect = 850f; // Set the slide effect value for anti-cheat

        Debug.Log("Stairs Activated");
    }

    public void ReActivateStairs()
    {
        foreach (GameObject obj in StepList)
        {
            StairSteps stairStep = obj.GetComponent<StairSteps>();
            if (stairStep != null)
            {
                stairStep.isClosing = false;
                stairStep.isOpening = true;
            }
        }

        Debug.Log("Stairs Re-Activated");

        PhysicsMaterial slideMaterial = SlidePlayer.GetComponent<Collider>().material;

        slideMaterial.dynamicFriction = 0.5f; // Disable friction
        slideMaterial.staticFriction = 0.5f; // Disable static friction
        slideMaterial.frictionCombine = PhysicsMaterialCombine.Maximum; // Set friction combine to minimum


        //SlidePlayer.GetComponent<StopPlayer>().ResetGravity();


        StopPlayer playerStop = SlidePlayer.GetComponent<StopPlayer>();
        StopPlayer antiCheat = AntiCheatSlide.GetComponent<StopPlayer>();

        playerStop.SlideEffect = 250f; // Set the slide effect value

        antiCheat.SlideEffect = 850f; // Set the slide effect value for anti-cheat

        Destroy(SlidePlayer.GetComponent<StopPlayer>());
        Destroy(AntiCheatSlide.GetComponent<StopPlayer>());



        TrapTriggered = false;
        stairsActivated = false;
    }
}
