using UnityEngine;

public class PouncingEnemy : MonoBehaviour
{
    [Header("Enemy variables")]
    [SerializeField] float detectionradius;
    [SerializeField] float pouncespeed;
    [SerializeField] GameObject mesh;
    private bool ispounced;

    private void Start()
    {
        //mesh.SetActive(false);

    }

    private void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!ispounced && other.CompareTag("Player"))
        {
            Pounce();
        }
    }

    void Pounce()
    {
        ispounced = true;

    }

}
