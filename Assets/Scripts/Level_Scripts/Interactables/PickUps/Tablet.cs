// -----------------------------------------------------------------------------
// File: [Tablet]
// Author: [Veronica]
<<<<<<< HEAD
// Contributors: [Veronica]
=======
// Contributors: [Veronica, Alex Costin] 
>>>>>>> Production
// Created: [19/07/25]
// Description: [Picks up tablet and saves it]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
<<<<<<< HEAD
// Date last modified: [19/07/25]
// Last modified by: [Veronica]
//
=======
// Date last modified: [26/07/25]
// Last modified by: [Alex Costin] 
//
// Contribution: [Alex Costin did sfx]  
>>>>>>> Production
// -----------------------------------------------------------------------------
using LostRealms.Managers;
using LostRealms.SaveSystem;
using LostRealms.Util;
using System.Collections;
using UnityEngine;

public class Tablet : MonoBehaviour
{
    private float _rotationSpeed = 50f;
    public int _tabletCount;
    //public void TabletCollected()
    //{
    //    ZoneProgress progress = Save_Manager.SaveData.ZoneProgessTracker[(int)SceneZoneType];
    //    Save_Manager.SaveData.UpdateZoneData(SceneZoneType, new ZoneProgress() { Fireflies = progress.Fireflies, HasTablet = true, LevelsUnlocked = progress.LevelsUnlocked });
    //    Save_Manager.UpdateData(Save_Manager.SaveData);
    //}
<<<<<<< HEAD
=======

    void Awake()
    {
        _tabletSound = GetComponent<StudioEventEmitter>();

    }
>>>>>>> Production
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
<<<<<<< HEAD
=======

            PlayTabletSound();
>>>>>>> Production
            _tabletCount++;
            if (SceneSaveData.Instance != null)
            {
                SceneSaveData.Instance.TabletCollected();
            }
            Debug.Log("Tablet collected");

            StartCoroutine(DestroyTalet());
        }

    }
<<<<<<< HEAD
=======

    // play tablet collection sound if null check is not met
    void PlayTabletSound()
    {
        if (_tabletSound == null) { return; }
        _tabletSound.Play();
    }
>>>>>>> Production
}
