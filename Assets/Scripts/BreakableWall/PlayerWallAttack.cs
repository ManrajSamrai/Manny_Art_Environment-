// -----------------------------------------------------------------------------
// File:  PlayerWallAttack
// Author: Szymon N
// Contributors:
// Created: 01/06/2025
// Description: allows the player to attack the breakable walls
// 
// Unity Version: 6000.0.37f1
// Project: [Lost Realms]
// 
// Date last modified: 03/06/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using UnityEngine;

public class PlayerWallAttack : MonoBehaviour
{
    [SerializeField, Tooltip("How fast the player can attack")]
    public float playerAttackSpeed;
    public KeyCode attackKey = KeyCode.E;
    [SerializeField, Tooltip("Ammount of damage the player will deal to the wall")]
    public int damageAmmount;
    [SerializeField, Tooltip("Tag for the breakable wall")]
    public string wallTag = "BreakableWall";
    public bool playerHasPickaxe;

    private Collider _wallInRange;
    private float _attackCooldown;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(wallTag))
        {
            _wallInRange = other;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(wallTag) && _wallInRange == other)
        {
            _wallInRange = null;
        }
    }

    private void Update()
    {
        if (_wallInRange != null && Input.GetKeyDown(attackKey))
        {
            if (Time.time >= _attackCooldown) 
            {
                AttackWall();
                _attackCooldown = Time.time + (1f / playerAttackSpeed);
            }
        }

    }
    void AttackWall()
    {
        BreakableWall breakableWall = _wallInRange.GetComponent<BreakableWall>();
        if (breakableWall != null) { breakableWall.WallTakeDamage(damageAmmount);}
        Debug.Log("Punched wall");
    }
}
