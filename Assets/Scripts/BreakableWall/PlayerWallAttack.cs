using UnityEngine;

public class PlayerWallAttack : MonoBehaviour
{
    public float playerAttackSpeed;
    public KeyCode attackKey = KeyCode.E;
    public int damageAmmount;
    public string wallTag = "BreakableWall";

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
