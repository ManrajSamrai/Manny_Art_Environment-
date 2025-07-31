using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Coin_Firefly_UI_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Coin_Firefly_UI_Script]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [30/07/25]
    // Description: [Handles the UI elements for the playing collecting coins and fireflies.]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [31/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    // Coin Variables
    [SerializeField] Image _coinSprite;
    private Image _coinSpriteImage;
    [SerializeField] TMP_Text _coinText;
    private float _coinCount;
    private float _coinUIAlpha;

    // Firefly Variables
    private Sprite _fireFlySpriteOne;
    private Sprite _fireFlySpriteTwo;
    private Sprite _fireFlySpriteThree;

    // Canvas Variables
    private Canvas _canvas;
    private bool _isUIActive;
    private Coroutine _fadeCoroutine;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // For coin part of the UI
        _coinCount = 0;
        _coinSpriteImage = _coinSprite.GetComponent<Image>();
        _coinUIAlpha = 255;

        // For Canvas part of the UI
        _isUIActive = true;
        _canvas = gameObject.GetComponent<Canvas>();

    }

    // Update is called once per frame
    void Update()
    {

        if (!_isUIActive)
        {

            UIFading();

        }

        if(_isUIActive)
        {

            _coinUIAlpha = 1f;
            _coinSpriteImage.color = new Color(1f, 1f, 1f, _coinUIAlpha);

        }

    }

    public void CollectedACoin()
    {

        if (_fadeCoroutine != null)
        {

            StopCoroutine(_fadeCoroutine);

        }

        _canvas.enabled = true;
        _isUIActive = true;
        _coinCount++;
        _coinText.text = _coinCount.ToString();
        _fadeCoroutine = StartCoroutine(CanvasFadeDelay());

    }

    public void CollectedAFireFly()
    {

        // This is going to be largely the same as the coin, but with 3 sprites that are greyed out until the player collects a firefly.

    }

    IEnumerator CanvasFadeDelay()
    {

        yield return new WaitForSecondsRealtime(3f);
        _fadeCoroutine = null;
        _isUIActive = false;


    }

    private void UIFading()
    {

        Debug.Log("Fading UI Image");


        _coinUIAlpha = Mathf.Clamp01(_coinUIAlpha - Time.deltaTime);

        _coinSpriteImage.color = new Color(1f, 1f, 1f, _coinUIAlpha);

    }

}
