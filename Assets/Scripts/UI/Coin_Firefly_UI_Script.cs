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
    [SerializeField] Image _fireflyIcon;
    [SerializeField] TMP_Text _fireflyText;
    [SerializeField] Image _fireflyFillBar;
    private Vector3 _fireflyFillbarScale;
    private float _fireflyCount;
    private float _fireflyUIAlpha;

    // Bouncing the Firefly icon Variables
    private Vector3 _fireflyIconStartingScale;
    private Vector3 _fireflyIconMaxScale = new Vector3(1.2f, 1.2f, 1.2f);
    private Vector3 _fireflyIconMinScale = new Vector3(0.8f, 0.8f, 0.8f);
    [SerializeField] private AnimationCurve _fireflyIconBounceAnim;
    private float _fireflyIconBounceDuration = 0.5f;
    private Coroutine _fireflyIconBounceCoroutine;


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

        // For the firefly part of the UI
        _fireflyCount = 0;
        _fireflyUIAlpha = 255;
        _fireflyFillbarScale = _fireflyFillBar.transform.localScale;
        _fireflyIconStartingScale = _fireflyIcon.transform.localScale;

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

        if (_fireflyIconBounceCoroutine != null)
        {

            StopCoroutine(_fireflyIconBounceCoroutine);

        }

        _canvas.enabled = true;
        _isUIActive = true;
        _fireflyCount++;
        _fireflyText.text = _fireflyCount.ToString();
        _fadeCoroutine = StartCoroutine(CanvasFadeDelay());
        _fireflyIconBounceCoroutine = StartCoroutine(FireflyIconBounce());
        _fireflyFillBar.transform.localScale = _coinFillbarScale = new Vector3(Mathf.Clamp01(_coinFillbarScale.x + 0.333f), 1f, 1f);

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

    private IEnumerator FireflyIconBounce()
    {

        float _fireflyIconBounceTime = 0f;

        while (_fireflyIconBounceTime < _fireflyIconBounceDuration)
        {

            _fireflyIconBounceTime += Time.deltaTime;
            float _fireflyBounceCurveValue = (_fireflyIconBounceAnim.Evaluate(_fireflyIconBounceTime / _fireflyIconBounceDuration));

            _fireflyIcon.transform.localScale = Vector3.LerpUnclamped(_fireflyIconStartingScale, _fireflyIconMaxScale, _fireflyBounceCurveValue);

            yield return null;
        }

        _fireflyIcon.transform.localScale = _fireflyIconStartingScale;

        _fireflyIconBounceCoroutine = null;

    }

}
