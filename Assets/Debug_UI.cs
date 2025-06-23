using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Debug_UI : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Debug.UI]
    // Author: [George Barrett]
    // Contributors: [George Barrett]
    // Created:  [23/06/25]
    // Description: [Basic Debug ui for testing, delete before final release]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [23/06/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    [SerializeField] private TextMeshProUGUI _sceneText;
    [SerializeField] private TextMeshProUGUI _coordinatesText;
    private GameObject _player;

    private string _screenshotName = "screenshot";
    private string _screenshotExtention = ".png";
    private string _screenshotDirectory = "";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _sceneText = transform.Find("Scene text").GetComponent<TextMeshProUGUI>();
        _coordinatesText = transform.Find("Coordinates text").GetComponent<TextMeshProUGUI>();
        _player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        _sceneText.text = $"Scene: " + SceneManager.GetActiveScene().name;
        if(_player != null)
        {
            _coordinatesText.text = _player.transform.position.ToString();
        }
        else
        {
            _coordinatesText.text = "No player found";
        }
    }

    //public void ScreenshotScene()
    //{
    //    ScreenCapture.CaptureScreenshot("ScreenShot.png");
    //}

    public void TakeScreenShot()
    {

        string _fullPath;

        if (string.IsNullOrEmpty(_screenshotDirectory))
        {
            _fullPath = Path.Combine(Application.persistentDataPath, _screenshotName + System.DateTime.Now.ToString("_yyyyMMdd_HHmmss") + _screenshotExtention);
        }
        else
        {
            _fullPath = Path.Combine(_screenshotDirectory, _screenshotName + System.DateTime.Now.ToString("_yyyyMMdd_HHmmss") + _screenshotExtention);
        }

        ScreenCapture.CaptureScreenshot(_fullPath);
        Debug.Log("Screenshot saved to" +  _fullPath);

    }
}
