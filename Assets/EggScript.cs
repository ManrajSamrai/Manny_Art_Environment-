using UnityEngine;
using TMPro;
using System.Collections;
using NUnit.Framework.Constraints;

public class EggScript : MonoBehaviour
{
    [Header("Egg Settings")]


    [Range(0f, 30f)] public float spawnDelay;

    public float timer;

    public GameObject enemyPrefab;

    public TextMeshPro EggTimer;

    public float showTextRange;

    private Transform player;

    private bool spawned = false;

    public bool PlayerDetected = false;
    



    void Start()
    {
        timer = spawnDelay;
        EggTimer.text = "";
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (spawned) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        if (distanceToPlayer <= showTextRange)
        {
            PlayerDetected = true;
            timer += Time.deltaTime;
            if (timer > spawnDelay) timer = spawnDelay;

            EggTimer.text = Mathf.CeilToInt(spawnDelay - timer).ToString();

            if (timer >= spawnDelay)
            {
                SpawnEnemies();
                spawned = true;
                EggTimer.text = "";
            }
        }
        else 
        {
            PlayerDetected = false;
            EggTimer.text = "";
            timer = 0f;
        }
    }

    void SpawnEnemies()
    {
        foreach (Transform child in transform)
        {
            if (child.CompareTag("Egg"))
            {
                Instantiate(enemyPrefab, child.position, Quaternion.identity);
            }
        }
    }

    

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, showTextRange);
    }
}
