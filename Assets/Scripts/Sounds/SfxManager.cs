using UnityEngine;

public class SfxManager : MonoBehaviour
{
    [SerializeField] private AudioClipRefsSO audioClipRefsSO;
    [SerializeField] private Transform mainCamera;
    [SerializeField] private AudioSource audioSource;

    private void Start()
    {
        PlayerMovement.OnMovementSound += PlayerMovement_OnMovementSound;
        PlayerDash.OnDashSound += PlayerDash_OnDashSound;
        PlayerJump.OnPlayerJumpSound += PlayerJump_OnPlayerJumpSound;
    }

    


    private void PlayerMovement_OnMovementSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.walk, position);
    }
    
    private void PlayerDash_OnDashSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.dash, position);
    }
    
    private void PlayerJump_OnPlayerJumpSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.jump, position);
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
        PlayerMovement.OnMovementSound -= PlayerMovement_OnMovementSound;
        PlayerDash.OnDashSound -= PlayerDash_OnDashSound;
        PlayerJump.OnPlayerJumpSound -= PlayerJump_OnPlayerJumpSound;
    }
}
