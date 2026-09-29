using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

// Hook slider OnValueChanged (0 to 1) to these. Saved so it carries between scenes.
public class VolumeControl : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;

    // Optional, so the sliders start where the player left them.
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        Load("MasterVolume", this.masterSlider);
        Load("MusicVolume", this.musicSlider);
        Load("SfxVolume", this.sfxSlider);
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

    private void Load(string parameter, Slider slider)
    {
        float value = PlayerPrefs.GetFloat(parameter, 1.0f);
        Apply(parameter, value);
        if (slider != null) slider.SetValueWithoutNotify(value);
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
