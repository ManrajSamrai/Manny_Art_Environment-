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
