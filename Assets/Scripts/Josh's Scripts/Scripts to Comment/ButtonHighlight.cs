using UnityEngine;
using UnityEngine.EventSystems;

public class SelectedButtonTracker : MonoBehaviour
{
    private GameObject lastSelected;
    private Vector3 defaultScale = Vector3.one;
    private Vector3 selectedScale = new Vector3(1.1f, 1.1f, 1f);

    void Update()
    {
        GameObject current = EventSystem.current.currentSelectedGameObject;

        if (current != lastSelected)
        {
            // Reset last selected button's scale
            if (lastSelected != null)
                lastSelected.transform.localScale = defaultScale;

            // Set new selected button's scale
            if (current != null)
                current.transform.localScale = selectedScale;

            lastSelected = current;
        }
    }
}
