// -----------------------------------------------------------------------------
// File: Settings Menu
// Author: Charlie Wargent
// Contributors: N/A
// Created: 9/7/2025
// Description: Used to manage the settings menu, allowing players to adjust game settings such as audio, graphics, and controls.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 4/8/2025
// Last modified by: Charlie
//
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class Settings : MonoBehaviour
{

    public AudioMixer mixer;
    public Slider mastervolumeslider;
    public Slider musicvolumeslider;
    public Slider sfxslider;
    public Slider camerasensitivity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (PlayerPrefs.HasKey("MasterVolume")) {
            mixer.SetFloat("MasterVolume", PlayerPrefs.GetFloat("MasterVolume"));
            mixer.SetFloat("MusicVolume", PlayerPrefs.GetFloat("MusicVolume"));
            mixer.SetFloat("SFXVolume", PlayerPrefs.GetFloat("SFXVolume"));
            SetSliders(); // Sets the sliders to the values that were saved by the player
        }
        else
        {
            SetSliders(); // If the player has not set any values, set the sliders to default values
        }
        
    }

    public void SetSliders() // Sets the sliders to the values that were saved by the player
    {
        mastervolumeslider.value = PlayerPrefs.GetFloat("MasterVolume");
        musicvolumeslider.value = PlayerPrefs.GetFloat("MusicVolume");
        sfxslider.value = PlayerPrefs.GetFloat("SFXVolume");
    }

    public void UpdateMasterVolume()
    {
        mixer.SetFloat("MasterVolume", mastervolumeslider.value);
        PlayerPrefs.SetFloat("MasterVolume", mastervolumeslider.value);
    }

    public void UpdateMusicVolume()
    {
        mixer.SetFloat("MusicVolume", musicvolumeslider.value);
        PlayerPrefs.SetFloat("MusicVolume", musicvolumeslider.value);
    }

    public void UpdateSFXVolume()
    {
        mixer.SetFloat("SFXVolume", sfxslider.value);
        PlayerPrefs.SetFloat("SFXVolume", sfxslider.value);
    }

    public void Increase()
    {


    }

    public void Decrease() 
    { 
    
    }


}
