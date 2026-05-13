using UnityEngine;

public class Void_OST : MonoBehaviour
{
    public AudioSource Song;
    public AudioSource Looped;
    private float delay = 37f;
   
    void Start()
    {
        Song.enabled = true;
        Looped.enabled = false;
        Invoke("Activate", delay);
    }

    
    void Activate()
    {
        Looped.enabled = true;
    }
}
