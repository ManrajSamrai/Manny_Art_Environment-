using UnityEngine;

public class NoButton : MonoBehaviour
{
    private ShamanLevelSelect _shamanLevelSelect;

    private void Start()
    {
        _shamanLevelSelect = FindObjectOfType<ShamanLevelSelect>();
    }

    public void OnNoButtonPressed()
    {
        if (_shamanLevelSelect != null)
        {
            _shamanLevelSelect.CloseAYSMenu();
            _shamanLevelSelect.OpenMenu();
        }
    }
}
