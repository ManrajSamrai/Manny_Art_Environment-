// -----------------------------------------------------------------------------
// File: [SpikeManager]
// Author: [Veronica]
// Contributors: [Veronica]
// Created: [02/06/25]
// Description: [Respawns the spike after the fall]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/06/25]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LostRealms.Level.Hazards
{
    public class SpikeManager : MonoBehaviour
    {
        [SerializeField] private float _respawnTimer;
        [SerializeField] private float _respawDuration = 2f;

        public void Update()
        {
            _respawnTimer += Time.deltaTime;
        }

        public void Respawner(SpikeFall spike)
        {
            StartCoroutine(SpikeSpawner(spike));
        }
        public IEnumerator SpikeSpawner(SpikeFall spike)
        {
            if (spike.gameObject.activeSelf) { yield return null; }
            yield return new WaitForSeconds(_respawDuration);

            spike.transform.localPosition = spike._startPos;
            spike._spikeOnGround = false;
            spike.gameObject.SetActive(true);
        }

    }
}