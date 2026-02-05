using UnityEngine;

public class SoundFXManager : MonoBehaviour
{
    public static SoundFXManager instance;

    [SerializeField] private AudioSource soundFXObject;   

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    public void PlaySoundFXClip(AudioClip clip, Transform spawnPosition, float volume)
    {
        AudioSource AS = Instantiate(soundFXObject, spawnPosition.position, Quaternion.identity);

        AS.clip = clip;

        AS.volume = volume;

        AS.Play();

        float lifetime = AS.clip.length;   

        Destroy(AS.gameObject, lifetime);   
    }
}
