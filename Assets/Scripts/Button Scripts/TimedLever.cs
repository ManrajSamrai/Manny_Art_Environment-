// -----------------------------------------------------------------------------
// File: [TimedLever]
// Author: [Alex Costin]
// Contributors: [Alex Costin, Mikyle Y]
// Created: [09/06/25]
// Description: [a  lever that actvates a timer]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [24/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using System.Collections;
using UnityEngine;

namespace LostRealms.Level.ButtonsAndLevers
{
    public class TimedLever : OnOffLever
    {
        [SerializeField] float _doorTime;
        bool _closed = true;

        public override void ActivateLever()
        {
            leverSoundEmitter.Play();

            //TO DO: Add lever animation

            //Open the door
            if (_closed)
            {
                ActivateDoors();
                _closed = false;
            }

            StopAllCoroutines();
            StartCoroutine(CloseDoorTimer());
        }

        //close the door
        public IEnumerator CloseDoorTimer()
        {
            yield return new WaitForSeconds(_doorTime);
            ActivateDoors();
            _closed = true;
        }
    }
}
