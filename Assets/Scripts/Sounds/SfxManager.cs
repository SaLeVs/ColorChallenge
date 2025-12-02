using UnityEngine;

public class SfxManager : MonoBehaviour
{
    [SerializeField] private AudioClipRefsSO audioClipRefsSO;
    [SerializeField] private Transform mainCamera;
    [SerializeField] private AudioSource audioSource;

    private void Start()
    {
        
    }
    

    public void PlaySound(AudioClip[] audioClipArray, Vector3 position, float volume = 1f)
    {
        if (audioClipArray == null || audioClipArray.Length == 0) return;

        audioSource.transform.position = position;
        audioSource.clip = audioClipArray[Random.Range(0, audioClipArray.Length)];
        audioSource.volume = volume;
        audioSource.Play();
    }

    private void OnDestroy()
    {
        
    }
}
