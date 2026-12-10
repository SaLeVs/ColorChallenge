using UnityEngine;
using UnityEngine.Audio;

// Single place for the saved volume keys, mixer parameter names and the linear -> dB conversion,
// so the options menu and the audio managers always read and apply the same values.
public static class AudioVolumeSettings
{
    public const string MusicVolumeKey = "MusicVolume";
    public const string SfxVolumeKey = "SoundEffectsVolume";

    public const string MusicMixerParameter = "musicVolume";
    public const string SfxMixerParameter = "sfxVolume";

    public static float GetMusicVolume() => PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
    public static float GetSfxVolume() => PlayerPrefs.GetFloat(SfxVolumeKey, 1f);

    public static void ApplyMusicVolume(AudioMixer mixer, float linear)
    {
        if (mixer != null)
            mixer.SetFloat(MusicMixerParameter, LinearToDecibel(linear));
    }

    public static void ApplySfxVolume(AudioMixer mixer, float linear)
    {
        if (mixer != null)
            mixer.SetFloat(SfxMixerParameter, LinearToDecibel(linear));
    }

    public static float LinearToDecibel(float linear)
    {
        if (linear <= 0.0001f)
            return -80f;

        return Mathf.Log10(linear) * 20f;
    }
}
