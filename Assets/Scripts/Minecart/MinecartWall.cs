using UnityEngine;

public class MinecartWall : MonoBehaviour
{
    public GameObject breakVfx;
    public int vfxLifetime;
    public bool isDestroyed;

    private void OnCollisionEnter(Collision collision)
    {
        if (isDestroyed) return;
        
        if (collision.gameObject.CompareTag("Minecart"))
        {
            isDestroyed = true;

            if (breakVfx != null)
            {
                GameObject vfxSpawn = Instantiate(breakVfx, transform.position, Quaternion.identity);
                Destroy(vfxSpawn, vfxLifetime);

            }
            Destroy(gameObject);

        }
    }
}
