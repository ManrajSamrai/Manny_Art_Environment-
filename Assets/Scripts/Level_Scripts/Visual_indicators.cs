// -----------------------------------------------------------------------------
// File: [Visual_Indicators]
// Author: [Veronica]
// Contributors: [Veronica]
// Created: [18/07/25]
// Description: [When close to an interact/ item pops up a image]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [04/08/25]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using LostRealms.Items;
using LostRealms.Player;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.UI;
public class Visual_indicators : MonoBehaviour
{
    private Player_item_Handler player_Item_Handler;
    private Transform _nearestInteractable;
    private Pickupable_Item_Base _nearestItem;
    //[SerializeField] private List<Image> images = new List<Image>();
    [SerializeField] private Image _image;
    [SerializeField] private Canvas _canvas;
    private float _elapsed = 0f;
    [SerializeField] private float _duration = .2f;
    private bool _isFading = false;
    private bool _isVisible = false;
    private float _indicatorHeight;
    private Camera _camera;
    [SerializeField] private bool _tutorial;
    [SerializeField, Range(0, 5f)] private float _waitTimeForNonTutorial = 1f;
    [SerializeField, Range(0, 5f)] private float _height;

    private void Awake()
    {
        //public Pickupable_Item_Base GetNearestItem() => _nearestItem;
        //public Transform GetNearestInteractable() => _nearestInteractableTransform;
        //public Transform GetNearestTarget() => _nearestTarget;
        player_Item_Handler = GetComponent<Player_item_Handler>();
        StartCoroutine(Check());
        _camera = Camera.main;
    }
    private IEnumerator Check()
    {
        if (_tutorial)
        {
            StartCoroutine(InteractingCheck());
        }
        else
        {
            yield return new WaitForSeconds(10f);
            StartCoroutine(InteractingCheck());
        }
    }

    private IEnumerator FadeInImages()
    {

        Color c = _image.color;
        _image.color = new Color(c.r, c.g, c.b, 0f);

        while (_elapsed < _duration)
        {
            _elapsed += Time.deltaTime;
            float _alpha = Mathf.Lerp(0f, 1f, _elapsed / _duration);
            _image.color = new Color(c.r, c.g, c.b, _alpha);
            yield return new WaitForEndOfFrame();
        }
        _elapsed = 0f;

    }

    private IEnumerator FadeOutImages()
    {

        Color c = _image.color;

        while (_elapsed < _duration)
        {
            _elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, _elapsed / _duration);
            _image.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }
        _elapsed = 0f;
        _image.color = new Color(c.r, c.g, c.b, 0f);

    }

    private IEnumerator InteractingCheck()
    {
        while (gameObject.activeSelf)
        {
            _nearestInteractable = player_Item_Handler.GetNearestInteractable();
            _nearestItem = player_Item_Handler.GetNearestItem();

            bool isNearItem = _nearestItem != null;
            bool isNearInteract = _nearestInteractable != null;

            if (isNearItem)
            {
                _indicatorHeight = _nearestItem.transform.position.y + _nearestItem.transform.localScale.y / 2 + _height;
                _canvas.transform.position = new Vector3(_nearestItem.transform.position.x, _indicatorHeight, _nearestItem.transform.position.z);

            }
            else if (isNearInteract)
            {
                _indicatorHeight = _nearestInteractable.transform.position.y + _nearestInteractable.transform.localScale.y / 2 + _height;
                _canvas.transform.position = new Vector3(_nearestInteractable.transform.position.x, _indicatorHeight, _nearestInteractable.transform.position.z);

            }


            if ((isNearItem || isNearInteract) && (!_isVisible && !_isFading))
            {
                _isFading = false;
                yield return StartCoroutine(FadeInImages());
                _isVisible = true;
                _isFading = false;
            }
            else if ((!isNearItem || isNearInteract) && (isNearItem || !isNearInteract) && (_isVisible && !_isFading))
            {
                _isFading = true;

                yield return StartCoroutine(FadeOutImages());
                _isVisible = false;
                _isFading = false;
            }

            yield return new WaitForSeconds(0.2f);
        }
    }

    private void LateUpdate()
    {
        _canvas.transform.LookAt(_camera.transform.position, Vector3.up);

    }

}
