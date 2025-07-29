// -----------------------------------------------------------------------------
// File: [OnceLever]
// Author: [Alex Costin]
// Contributors: [Alex Costin, Mikyle Yakub]
// Created: [09/06/25]
// Description: [a lever that only needs to be activated once]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [24/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

//using FMODUnity;

namespace LostRealms.Level.ButtonsAndLevers
{
    public class OnceLever : OnOffLever
    {
        bool _closed = false;
        public override void ActivateLever()
        {
            if (_closed) return;
            //leverSoundEmitter.Play();
            ActivateDoors();
            _closed = true;
        }
    }
}
