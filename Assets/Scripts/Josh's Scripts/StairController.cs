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
        TrapTriggered = false;
        stairsActivated = false;
    }
}
