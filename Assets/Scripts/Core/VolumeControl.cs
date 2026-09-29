using UnityEngine;
using UnityEngine.Audio;

// Hook slider OnValueChanged (0 to 1) to these. Saved so it carries between scenes.
public class VolumeControl : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;

    private void Start()
    {
        Apply("MasterVolume", PlayerPrefs.GetFloat("MasterVolume", 1.0f));
        Apply("MusicVolume", PlayerPrefs.GetFloat("MusicVolume", 1.0f));
        Apply("SfxVolume", PlayerPrefs.GetFloat("SfxVolume", 1.0f));
    }

    public void SetMaster(float value)
    {
        Save("MasterVolume", value);
    }

    public void SetMusic(float value)
    {
        Save("MusicVolume", value);
    }

    public void SetSfx(float value)
    {
        Save("SfxVolume", value);
    }

    private void Save(string parameter, float value)
    {
        PlayerPrefs.SetFloat(parameter, value);
        Apply(parameter, value);
    }

    // Mixer volume is in decibels, so convert. 0.0001 = -80dB (silent).
    private void Apply(string parameter, float value)
    {
        float db = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20.0f;
        this.mixer.SetFloat(parameter, db);
    }
}
