using UnityEngine;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    [Header("Audio Sliders")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        // Load saved values
        bgmSlider.value = PlayerPrefs.GetFloat("BGMVolume", 1f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);

        // Save values when sliders change
        bgmSlider.onValueChanged.AddListener(SaveBGM);
        sfxSlider.onValueChanged.AddListener(SaveSFX);
    }

    private void SaveBGM(float value)
    {
        PlayerPrefs.SetFloat("BGMVolume", value);
    }

    private void SaveSFX(float value)
    {
        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}
