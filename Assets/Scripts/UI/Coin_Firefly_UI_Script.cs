using System.Collections;
using UnityEngine;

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
    // Date last modified: [30/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    // Coin Variables
    private Sprite _coinSprite;
    private float _coinCount;

    // Firefly Variables
    private Sprite _fireFlySpriteOne;
    private Sprite _fireFlySpriteTwo;
    private Sprite _fireFlySpriteThree;

    // Canvas Variables
    private Canvas _canvas;
    private bool _isUIActive;
    private MeshRenderer[] _meshRenderers;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _isUIActive = true;
        _canvas = gameObject.GetComponent<Canvas>();
        _meshRenderers = GetComponentsInChildren<MeshRenderer>();

    }

    // Update is called once per frame
    void FixedUpdate()
    {



    }

    public void CollectedACoin()
    {

        _coinCount++;

    }

    public void CollectedAFireFly()
    {



    }

}
