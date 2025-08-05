using UnityEngine;
using UnityEngine.UI;

// -----------------------------------------------------------------------------
// File: [Settings_Slider]
// Author: [George Barrett]
// Contributors: [George Barrett]
// Created: [05/08/25]
// Description: [Adjusts slider value]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [05/08/25]
// Last modified by: [George Barrett]
//
// -----------------------------------------------------------------------------
public class Settings_Slider : MonoBehaviour
{
    private int _volumeAdjust = 20;
    private Slider _slider;

    private void Start()
    {
        _slider = GetComponent<Slider>();
    }

    public void AddVolume()
    {
        if(_slider.value + _volumeAdjust < _slider.maxValue)
        {
            _slider.value += _volumeAdjust;
        }
        else
        {
            _slider.value = _slider.maxValue;
        }
    }

    public void RemoveVolume()
    {
        if(_slider.value - _volumeAdjust > _slider.minValue)
        {
            _slider.value -= _volumeAdjust;
        }
        else
        {
            _slider.value = _slider.minValue;
        }
    }
}
