// -----------------------------------------------------------------------------
// File: PowerCoreAnySocket
// Author: Szymon N
// Contributors:
// Created: [23/07/2025]
// Description: A power station that can take any core
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [24/07/2025]
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using LostRealms.Items;
using LostRealms.Level;
using LostRealms.Player;
using UnityEngine;

public class PowerCoreAnySocket : MonoBehaviour, IInteractable
{

    [SerializeField] private Core_Charge _socketType = Core_Charge.Uncharged;
    [SerializeField] private Transform _socketPosition;
    [SerializeField] private Power_Core_Target[] _switchTargets;

    private Power_Core_Pickup _sockettedCore;
    private Player_item_Handler _player;
    private Core_Colour _assignedColour;
    private bool _isOccupied = false;

    public void Interact(Player_item_Handler player)
    {
        _player = player;

        if (_isOccupied)
        {
            TryEjectCore();
            return;
        }

        TryInsertCore();
    }
    public Core_Colour GetInsertedCoreColour()
    {
        return _isOccupied && _sockettedCore != null ? _sockettedCore.Colour : Core_Colour.None;
    }
    private void TryInsertCore()
    {
        if (_player.HeldItem == null) return;

        Power_Core_Pickup core = _player.HeldItem as Power_Core_Pickup;
        if (core == null) return;

        _assignedColour = core.Colour;
        core.ChargeState = _socketType;

        Renderer renderer = core.GetComponent<Renderer>();
        if (renderer != null)
        {
            switch (core.ChargeState)
            {
                case Core_Charge.Uncharged:
                    renderer.material.DisableKeyword("_EMISSION");
                    break;
                case Core_Charge.Charged:
                    renderer.material.EnableKeyword("_EMISSION");
                    break;
            }
        }

        _player.DropItem(true);
        _sockettedCore = core;
        _sockettedCore.LockedInPlace = true;
        _sockettedCore.transform.parent = transform;
        _sockettedCore.transform.position = _socketPosition.position;
        _isOccupied = true;

        Portal.ActivateMatchingPortals(_assignedColour);

        TriggerSwitchTargets(true);
    }

    private void TryEjectCore()
    {
        if (_player.HeldItem != null) return;

        _sockettedCore.LockedInPlace = false;
        _sockettedCore.transform.parent = null;
        _player.PickupItem(_sockettedCore);

        Portal.DeactivateMatchingPortals(_assignedColour);

        TriggerSwitchTargets(false);

        _sockettedCore = null;
        _isOccupied = false;
    }

    private void TriggerSwitchTargets(bool isActivating)
    {
        if (_switchTargets == null) return;

        foreach (var targetGroup in _switchTargets)
        {
            if (targetGroup.SwitchTargets == null) continue;

            foreach (var target in targetGroup.SwitchTargets)
            {
                if (target == null) continue;
                target.Switch(this, targetGroup.ValueToPass, isActivating);
            }
        }
    }
}

