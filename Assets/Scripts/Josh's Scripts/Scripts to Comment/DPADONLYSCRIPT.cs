using UnityEngine;
using UnityEngine.InputSystem;

public class DisableJoystickUI : MonoBehaviour
{
    public InputActionAsset inputActions;

    void Start()
    {
        var navigateAction = inputActions.FindActionMap("UI").FindAction("Navigate");

        for (int i = 0; i < navigateAction.bindings.Count; i++)
        {
            if (navigateAction.bindings[i].path.Contains("leftStick"))
            {
                navigateAction.ChangeBinding(i).Erase();
                Debug.Log("Disabled left stick navigation for UI.");
            }
        }
    }
}
