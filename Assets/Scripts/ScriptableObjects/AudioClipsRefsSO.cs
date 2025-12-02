using UnityEngine;

[CreateAssetMenu(fileName = "AudioClips", menuName = "ScriptableObjects/AudioClipsSO")]
public class AudioClipRefsSO : ScriptableObject
{
    public AudioClip[] walk;
    public AudioClip[] dash;
    public AudioClip[] jump;
    public AudioClip[] gameEnd;
    public AudioClip[] shootPistol;
    public AudioClip[] shootRifle;
    public AudioClip[] shootSubmachine;
    public AudioClip[] aimGun;
    public AudioClip[] noAmmoInGun;
    public AudioClip[] explosionSound;
    public AudioClip[] pickupItem;
    public AudioClip[] pickupBox;
    public AudioClip[] healSound;
    public AudioClip[] damageSound;
    public AudioClip[] hitEnemySound;
    public AudioClip[] hitDestroySound;
}