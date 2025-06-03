// -----------------------------------------------------------------------------
// File: BreakableWall
// Author: Szymon N
// Contributors:
// Created: 01/06/2025
// Description: Keeps Track of the breakable wall and it's stats
// 
// Unity Version: 6000.0.37f1
// Project: [Lost Realms]
// 
// Date last modified: 03/06/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using UnityEngine;

public class BreakableWall : MonoBehaviour
{
    public int wallMaxHealth;
    private int _currentHealth;

    private void Start()
    {
        _currentHealth = wallMaxHealth;
    }

    public void WallTakeDamage(int damageAmmount)
    {
        _currentHealth -= damageAmmount; ;
        Debug.Log("Wall took damage");

        if( _currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

}
