using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class ShamanPortal : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        //if(!string.IsNullOrEmpty(ShamanLevelSelect.selectedScene))
        //{
        //
        //    SceneManager.LoadScene(ShamanLevelSelect.selectedScene);
        //
        //}
        //else
        //{
        //    Debug.Log("No Level Selected");
        //}
    }

}
