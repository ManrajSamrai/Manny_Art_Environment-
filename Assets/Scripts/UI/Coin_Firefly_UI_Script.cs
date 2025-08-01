using System.Collections;
using System.Security.Cryptography;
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
    // Date last modified: [1/08/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    // Coin Variables
    [SerializeField] Image _coinIcon;
    [SerializeField] TMP_Text _coinText;
    [SerializeField] Image _coinFillBar;
    private Vector3 _coinFillbarScale;
    private float _coinCount;
    private float _coinUIAlpha;

    // Bouncing the coin icon Variables
    private Vector3 _coinIconStartingScale;
    private Vector3 _coinIconMaxScale = new Vector3 (1.2f, 1.2f, 1.2f);
    private Vector3 _coinIconMinScale = new Vector3(0.8f, 0.8f, 0.8f);
    [SerializeField] private AnimationCurve _coinIconBounceAnim;
    private float _coinIconBounceDuration = 0.5f;
    private Coroutine _coinIconBounceCoroutine;

    // Firefly Variables
    private Sprite _fireFlySpriteOne;
    private Sprite _fireFlySpriteTwo;
    private Sprite _fireFlySpriteThree;

    // Bouncing the Firefly icon Variables

    // Canvas Variables
    [SerializeField] CanvasGroup _coinCanvasGroup;
    private Canvas _canvas;
    private bool _isUIActive;
    private Coroutine _fadeCoroutine;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // For coin part of the UI
        _coinCount = 0;
        _coinUIAlpha = 255;
        _coinFillbarScale = _coinFillBar.transform.localScale;
        _coinIconStartingScale = _coinIcon.transform.localScale;

        // For Canvas part of the UI
        _isUIActive = false;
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
            _coinCanvasGroup.alpha = _coinUIAlpha;

        }

    }

    public void CollectedACoin()
    {

        if (_fadeCoroutine != null)
        {

            StopCoroutine(_fadeCoroutine);

        }

        if (_coinIconBounceCoroutine != null)
        {

            StopCoroutine(_coinIconBounceCoroutine);

        }

        _canvas.enabled = true;
        _isUIActive = true;
        _coinCount++;
        _coinText.text = _coinCount.ToString();
        _fadeCoroutine = StartCoroutine(CanvasFadeDelay());
        _coinIconBounceCoroutine = StartCoroutine(CoinIconBounce());
        _coinFillBar.transform.localScale = _coinFillbarScale = new Vector3(Mathf.Clamp01(_coinFillbarScale.x + (1f / 20f)), 1f, 1f);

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
        _coinCanvasGroup.alpha = _coinUIAlpha;

    }

    private IEnumerator CoinIconBounce()
    {

        float _coinIconBounceTime = 0f;

        while (_coinIconBounceTime < _coinIconBounceDuration)
        {

            _coinIconBounceTime += Time.deltaTime;
            float _coinBounceCurveValue = (_coinIconBounceAnim.Evaluate(_coinIconBounceTime / _coinIconBounceDuration));

            _coinIcon.transform.localScale = Vector3.LerpUnclamped(_coinIconStartingScale, _coinIconMaxScale, _coinBounceCurveValue);

            yield return null;
        }

        _coinIcon.transform.localScale = _coinIconStartingScale;

        _coinIconBounceCoroutine = null;

    }

}
