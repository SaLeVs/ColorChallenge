using UnityEngine;

public class SfxManager : MonoBehaviour
{
    [SerializeField] private AudioClipRefsSO audioClipRefsSO;
    [SerializeField] private Transform mainCamera;
    [SerializeField] private AudioSource audioSource;

    private void Start()
    {
        // Apply the saved SFX volume when the game starts, not only when the options menu opens.
        if (audioSource != null && audioSource.outputAudioMixerGroup != null)
            AudioVolumeSettings.ApplySfxVolume(audioSource.outputAudioMixerGroup.audioMixer, AudioVolumeSettings.GetSfxVolume());

        PlayerDash.OnDashSound += PlayerDash_OnDashSound;
        PlayerJump.OnPlayerJumpSound += PlayerJump_OnPlayerJumpSound;
        
        WinController.OnWinSound += WinControllerOnOnWinSound;
        
        AssaultWeapon.OnAssaultSound += AssaultWeapon_OnAssaultSound;
        SubmachineWeapon.OnSubmachineSound += SubmachineWeapon_OnSubmachineSound;
        PistolWeapon.OnPistolSound += PistolWeapon_OnPistolSound;
        
        PlayerAimCamera.OnPlayerAimSound += PlayerAimCameraOnOnPlayerAimSound;
        
        AssaultWeapon.OnNoAmmoSound += PlayerWeapons_NoAmmoSound;
        PistolWeapon.OnNoAmmoSound += PlayerWeapons_NoAmmoSound;
        SubmachineWeapon.OnNoAmmoSound += PlayerWeapons_NoAmmoSound;
        
        RespawnHandler.OnExplosionSound += RespawnHandler_OnExplosionSound;
        
        ItemBox.OnItemBoxCollectedSound += ItemBox_OnItemBoxCollectedSound;
        CollectableSpawner.OnCollectableSound += CollectableSpawner_OnCollectableSound;
        
        HealingDrone.OnDroneHealing += HealingDrone_OnDroneHealing;
        SpawnHitEffect.OnHitEffectSound += SpawnHitEffect_OnHitEffectSound;
    }

    private void SpawnHitEffect_OnHitEffectSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.hitDestroySound, position);
    }

    private void HealingDrone_OnDroneHealing(Vector3 position)
    {
        PlaySound(audioClipRefsSO.healSound, position);
    }


    private void PlayerWeapons_NoAmmoSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.noAmmoInGun, position);
    }
    
    private void PlayerDash_OnDashSound()
    {
        PlaySound(audioClipRefsSO.dash, mainCamera.position);
    }
    
    private void PlayerJump_OnPlayerJumpSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.jump, position);
    }
    
    private void WinControllerOnOnWinSound()
    {
        PlaySound(audioClipRefsSO.gameEnd, Vector3.zero);
    }
    
    private void AssaultWeapon_OnAssaultSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.shootRifle, position);
    }
    
    private void SubmachineWeapon_OnSubmachineSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.shootSubmachine, position);
    }
    
    private void PistolWeapon_OnPistolSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.shootPistol, position);
    }

    
    private void PlayerAimCameraOnOnPlayerAimSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.aimGun, position);
    }
    
    private void RespawnHandler_OnExplosionSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.explosionSound, position);
    }
    
    private void ItemBox_OnItemBoxCollectedSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.pickupBox, position);
    }
    
    private void CollectableSpawner_OnCollectableSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.pickupItem, position);
    }
    
    public void PlaySound(AudioClip[] audioClipArray, Vector3 position, float volume = 1f)
    {
        if (audioClipArray == null || audioClipArray.Length == 0) return;

        if (position == Vector3.zero)
            position = mainCamera.position;

        var clip = audioClipArray[Random.Range(0, audioClipArray.Length)];

        GameObject tempGO = new GameObject("TempAudio");
        tempGO.transform.position = position;

        AudioSource aSource = tempGO.AddComponent<AudioSource>();
        aSource.clip = clip;
        // Route through the SFX mixer; without this the SFX volume slider does nothing.
        aSource.outputAudioMixerGroup = audioSource != null ? audioSource.outputAudioMixerGroup : null;
    
        aSource.volume = volume;
        aSource.spatialBlend = 1f;     
        aSource.rolloffMode = AudioRolloffMode.Linear;
        aSource.minDistance = 10f;           
        aSource.maxDistance = 50f;            
        aSource.playOnAwake = false;

        aSource.Play();
        Destroy(tempGO, clip.length);
    }

    private void OnDestroy()
    {
        
        PlayerDash.OnDashSound -= PlayerDash_OnDashSound;
        PlayerJump.OnPlayerJumpSound -= PlayerJump_OnPlayerJumpSound;
        
        WinController.OnWinSound -= WinControllerOnOnWinSound;
        
        AssaultWeapon.OnAssaultSound -= AssaultWeapon_OnAssaultSound;
        SubmachineWeapon.OnSubmachineSound -= SubmachineWeapon_OnSubmachineSound;
        PistolWeapon.OnPistolSound -= PistolWeapon_OnPistolSound;
        
        PlayerAimCamera.OnPlayerAimSound -= PlayerAimCameraOnOnPlayerAimSound;
        
        AssaultWeapon.OnNoAmmoSound -= PlayerWeapons_NoAmmoSound;
        PistolWeapon.OnNoAmmoSound -= PlayerWeapons_NoAmmoSound;
        SubmachineWeapon.OnNoAmmoSound -= PlayerWeapons_NoAmmoSound;
        
        RespawnHandler.OnExplosionSound -= RespawnHandler_OnExplosionSound;
        
        ItemBox.OnItemBoxCollectedSound -= ItemBox_OnItemBoxCollectedSound;
        CollectableSpawner.OnCollectableSound -= CollectableSpawner_OnCollectableSound;
        
        HealingDrone.OnDroneHealing -= HealingDrone_OnDroneHealing;
        SpawnHitEffect.OnHitEffectSound -= SpawnHitEffect_OnHitEffectSound;
    }
}
