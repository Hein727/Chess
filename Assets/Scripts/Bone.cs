using UnityEngine;

public class Bone : MonoBehaviour
{
    [SerializeField]private AudioClip collectSoundFX;
    private void Update()
    {
        transform.Rotate(new Vector3(0, 360, 0) * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            other.GetComponent<CharacterControl>().boneCount += 1;

            SoundFXManager.instance.PlaySoundFXClip(collectSoundFX, transform, 1f);

            Destroy(gameObject);
        }
    }
}
