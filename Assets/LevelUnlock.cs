using UnityEngine;
using UnityEngine.UI;

public class LevelUnlock : MonoBehaviour
{
    [Header("Scene Name")]
    public string sceneToLoad;

    private Button _button;
    private ShamanLevelSelect _shamanLevelSelect;

    void Start()
    {
        _button = GetComponent<Button>();
        _shamanLevelSelect = FindObjectOfType<ShamanLevelSelect>();

        if (_button != null)
        {
            _button.onClick.AddListener(OnClick);
        }
    }

    void OnClick()
    {
        if (_shamanLevelSelect != null)
        {
            ShamanLevelSelect.selectedScene = sceneToLoad;
            _shamanLevelSelect.CloseMenu();
            _shamanLevelSelect.OpenAYSMenu();
        }
    }
}
