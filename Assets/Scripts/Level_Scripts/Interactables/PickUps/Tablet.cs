// -----------------------------------------------------------------------------
// File: [Tablet]
// Author: [Veronica]
// Contributors: [Veronica, Alex Costin] 
// Created: [19/07/25]
// Description: [Picks up tablet and saves it]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [05/08/25]
// Last modified by: [Alex Costin] 
//
// Contribution: [Alex Costin did sfx]  
// -----------------------------------------------------------------------------
using FMODUnity;
using LostRealms.Managers;
using LostRealms.SaveSystem;
using LostRealms.Util;
using System.Collections;
using UnityEngine;

public class Tablet : MonoBehaviour
{
    private float _rotationSpeed = 50f;
    public int _tabletCount;

    StudioEventEmitter _tabletSound;
    //public void TabletCollected()
    //{
    //    ZoneProgress progress = Save_Manager.SaveData.ZoneProgessTracker[(int)SceneZoneType];
    //    Save_Manager.SaveData.UpdateZoneData(SceneZoneType, new ZoneProgress() { Fireflies = progress.Fireflies, HasTablet = true, LevelsUnlocked = progress.LevelsUnlocked });
    //    Save_Manager.UpdateData(Save_Manager.SaveData);
    //}

    void Awake()
    {
        _tabletSound = GetComponentInChildren<StudioEventEmitter>();

    }
    private void Update()
    {
        RotateTablet();
    }
    private void RotateTablet()
    {
        transform.Rotate(Vector3.right * _rotationSpeed * Time.deltaTime);
    }
    private void TabletBob()
    {

    }

    private IEnumerator DestroyTalet()
    {
        yield return new WaitForSecondsRealtime(0.75f);
        Destroy(this.gameObject);
    }
    private void OnTriggerEnter(Collider collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {

            PlayTabletSound();
            _tabletCount++;
            if (SceneSaveData.Instance != null)
            {
                SceneSaveData.Instance.TabletCollected();
            }
            Debug.Log("Tablet collected");

            StartCoroutine(DestroyTalet());
        }

    }

    // play tablet collection sound if null check is not met
    void PlayTabletSound()
    {
        if (_tabletSound == null) { return; }
        _tabletSound.Play();
    }
}
