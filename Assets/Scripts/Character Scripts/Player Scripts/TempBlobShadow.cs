// -----------------------------------------------------------------------------
// File: TempBlobShadow
// Author: Szymon N
// Contributors:
// Created: 01/06/2025
// Description: makes a fake shadow under the poles (This is a rough temporary solution)
// 
// Unity Version: 6000.0.37f1
// Project: [Lost Realms]
// 
// Date last modified: 03/06/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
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
