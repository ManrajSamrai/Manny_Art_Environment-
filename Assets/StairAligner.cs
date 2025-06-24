using UnityEngine;
using System.Collections.Generic;

public class StairAligner : MonoBehaviour
{
    public List<GameObject> stairSteps = new List<GameObject>(); // List of stair step GameObjects
    public Vector3 spacingOffset = new Vector3(0, 0.847f, -1.812f); // Offset between steps

    void Start()
    {
        stairSteps.Clear();

        // Add only children with the tag "Steps"
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (child.CompareTag("Steps"))
            {
                stairSteps.Add(child);
            }
        }

        AlignStairs();
    }

    public void AlignStairs()
    {
        Vector3 startPosition = Vector3.zero; // Start relative to this object’s local position (localPosition 0,0,0)

        for (int i = 0; i < stairSteps.Count; i++)
        {
            // Position each step at offset * i from the startPosition (local space)
            stairSteps[i].transform.localPosition = startPosition + (spacingOffset * i);
        }
    }
}
