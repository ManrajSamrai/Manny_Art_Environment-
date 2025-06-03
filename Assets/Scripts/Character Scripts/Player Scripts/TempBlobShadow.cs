using UnityEngine;

public class TempBlobShadow : MonoBehaviour
{
    public Transform playerGO;
    private float yAxisStart;

    private void Start()
    {
        yAxisStart = transform.position.y;
    }
    private void Update()
    {
        Vector3 newPos = new Vector3(playerGO.position.x, yAxisStart, playerGO.position.z);
        transform.position = newPos;
    }
}
