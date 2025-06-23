using FMODUnity;
using UnityEngine;

public class SoundTest : MonoBehaviour
{

   [SerializeField] AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioManager.IdleSound.Play();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
