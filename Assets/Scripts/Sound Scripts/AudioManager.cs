using FMODUnity;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    StudioEventEmitter backgroundMusic;
    public StudioEventEmitter IdleSound;
    public static AudioManager AudioInstance;
    void Awake() 
    {
        AudioInstance = this;
        DontDestroyOnLoad(AudioInstance);
    }

    void Start()
    {
        backgroundMusic = GameObject.Find("BackgroundEmitter").GetComponent<StudioEventEmitter>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
