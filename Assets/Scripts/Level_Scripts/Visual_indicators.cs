using LostRealms.Items;
using LostRealms.Player;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Visual_indicators : MonoBehaviour
{
    private Player_item_Handler player_Item_Handler;
    private Transform _nearestInteractable;
    private Pickupable_Item_Base _nearestItem;
    [SerializeField] private List<Image> images = new List<Image>();
    private float _elapsed = 0f;
    private float _duration = .5f;
    private bool _breakLoop = false;

    private void Awake()
    {
        //public Pickupable_Item_Base GetNearestItem() => _nearestItem;
        //public Transform GetNearestInteractable() => _nearestInteractableTransform;
        //public Transform GetNearestTarget() => _nearestTarget;
        player_Item_Handler = GetComponent<Player_item_Handler>();
        StartCoroutine(InteractingCheck());
    }
    private IEnumerator FadeInImages()
    {
        foreach( Image imag in images )
        {
            Color c = imag.color;
            imag.color = new Color (c.r,c.g,c.b,0f);

            while(_elapsed < _duration) 
            {
                _elapsed += Time.deltaTime;
                float _alpha = Mathf.Lerp(0f, 1f, _elapsed/_duration);
                imag.color = new Color(c.r,c.g,c.b,_alpha);
                yield return new WaitForEndOfFrame();
                _breakLoop = true;
            }
                _elapsed = 0f;
                break;
        }
    }


    private IEnumerator InteractingCheck()
    {
        while (gameObject.activeSelf) 
        {
            _nearestInteractable = player_Item_Handler.GetNearestInteractable();
            _nearestItem = player_Item_Handler.GetNearestItem();
            if (_nearestItem != null)
            {
                
            };
            if (_nearestInteractable != null && !_breakLoop) 
            {
                StartCoroutine(FadeInImages());
                
            }
            else
            {
                //fade out
            };

            yield return new WaitForSeconds(.5f);
        }
    }
    private IEnumerator ActivationCheck() 
    {
        yield break;
    }   
}
