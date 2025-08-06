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

using UnityEngine;

namespace LostRealms.Level.ButtonsAndLevers
{
    public class TimedLever : OnOffLever
    {
        [SerializeField] float _doorTime;
        float leverTimer;

        public override void ActivateLever()
        {
            leverSoundEmitter.Play();

            //TO DO: Add lever animation

            if (leverTimer >= Time.time)
            {
                leverTimer = Time.time + _doorTime;
                return;
            }

            leverTimer = Time.time + _doorTime;
            ActivateDoors();
        }

        private void Update()
        {
            if (leverTimer < Time.time)
            {
                ActivateDoors();
                Debug.Log((int)_doorTime);
            }
        }
    }
}
