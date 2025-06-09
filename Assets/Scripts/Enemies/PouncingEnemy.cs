using UnityEngine;

public class PouncingEnemy : MonoBehaviour
{
    [Header("Enemy variables")]
    [SerializeField] float detectionradius;
    [SerializeField] float pouncespeed;
    [SerializeField] GameObject mesh;
    [SerializeField] Transform player;
    [SerializeField] bool movetoplayer;
    private Vector3 pouncedirection;
    private bool ispounced;

    private void Start()
    {
        //mesh.SetActive(false);

    }

    private void Update()
    {
        if(!ispounced)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if(distance <= detectionradius)
            {
                Pounce();
            }
        }

        else
        {
            transform.position += pouncedirection * pouncespeed * Time.deltaTime;
        }
    }

    void Pounce()
    {
        ispounced = true;

        if (movetoplayer)
        {
            pouncedirection = (player.position - transform.position).normalized;
        }

        else
        {
            pouncedirection = transform.forward;
        }
    }

}
