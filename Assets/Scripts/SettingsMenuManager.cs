using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class SettingsMenuManager : MonoBehaviour 
{
    [Header("Audio Settings")]
    public static bool isVibrate;
    public Slider MasterVolume, MusicVolume, SFXVolume, SlashVolume;
    public AudioMixer audioMixer;
    
    [Header("UI Settings")]
    public Toggle VibrationToggle;
    
    [Header("Button SFX")]
    public AudioSource sfxAudioSource; // Assign an AudioSource for button sounds
    public AudioClip buttonClickSound; // Assign your button click sound
    
    // Store the individual volume levels (0 to 1 range for calculations)
    private float masterVolumeLevel = 1f;
    private float musicVolumeLevel = 1f;
    private float sfxVolumeLevel = 1f;
    private float slashVolumeLevel = 1f;
    
    // Flag to prevent recursive calls during sync
    private bool isUpdatingSliders = false;

    void Start() 
    {
        // Load saved settings or use defaults
        LoadSettings();
        
        // Set up slider listeners
        MasterVolume.onValueChanged.AddListener(delegate { ChangeMasterVolume(); });
        MusicVolume.onValueChanged.AddListener(delegate { ChangeMusicVolume(); });
        SFXVolume.onValueChanged.AddListener(delegate { ChangeSFXVolume(); });
        SlashVolume.onValueChanged.AddListener(delegate { ChangeSlashVolume(); });
        
        // Initialize audio mixer values
        UpdateAllAudioMixerValues();
    }

    public void ChangeMasterVolume() 
    {
        if (isUpdatingSliders) return;

        float newMasterLevel = ConvertDbToLinear(MasterVolume.value);
        float masterRatio = newMasterLevel / masterVolumeLevel;
        
        // Update master level
        masterVolumeLevel = newMasterLevel;
        
        // Sync other sliders proportionally
        isUpdatingSliders = true;
        
        musicVolumeLevel *= masterRatio;
        sfxVolumeLevel *= masterRatio;
        slashVolumeLevel *= masterRatio;
        
        // Clamp values to valid range (0 to 1)
        musicVolumeLevel = Mathf.Clamp01(musicVolumeLevel);
        sfxVolumeLevel = Mathf.Clamp01(sfxVolumeLevel);
        slashVolumeLevel = Mathf.Clamp01(slashVolumeLevel);
        
        // Update slider visuals
        MusicVolume.value = ConvertLinearToDb(musicVolumeLevel);
        SFXVolume.value = ConvertLinearToDb(sfxVolumeLevel);
        SlashVolume.value = ConvertLinearToDb(slashVolumeLevel);
        
        isUpdatingSliders = false;
        
        // Update audio mixer and save settings
        UpdateAllAudioMixerValues();
        SaveSettings();
    }

    public void ChangeMusicVolume() 
    {
        if (isUpdatingSliders) return;

        musicVolumeLevel = ConvertDbToLinear(MusicVolume.value);
        audioMixer.SetFloat("Music Volume", MusicVolume.value);
        SaveSettings();
    }

    public void ChangeSFXVolume() 
    {
        if (isUpdatingSliders) return;

        sfxVolumeLevel = ConvertDbToLinear(SFXVolume.value);
        audioMixer.SetFloat("SFX Volume", SFXVolume.value);
        SaveSettings();
    }

    public void ChangeSlashVolume() 
    {
        if (isUpdatingSliders) return;
        
        slashVolumeLevel = ConvertDbToLinear(SlashVolume.value);
        audioMixer.SetFloat("Slash Volume", SlashVolume.value);
        SaveSettings();
    }

    public void ChangeVibration() 
    {
        PlayButtonSFX();
        TriggerVibration();
        isVibrate = VibrationToggle.isOn;
        SaveSettings();
    }
    
    // Method to play button SFX with volume check
    private void PlayButtonSFX()
    {
        // Check if SFX is enabled (not muted) and we have the required components
        if (sfxAudioSource != null && buttonClickSound != null && sfxVolumeLevel > 0.01f)
        {
            sfxAudioSource.PlayOneShot(buttonClickSound);
        }
    }
    
    // Vibration method - checks if vibration is enabled before vibrating
    public static void TriggerVibration()
    {
        if (isVibrate)
        {
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
    }
    
    // Overloaded method for different vibration types (Android only)
    public static void TriggerVibrationWithDuration(long milliseconds)
    {
        if (isVibrate)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            // For Android - custom duration vibration
            AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            
            if (vibrator.Call<bool>("hasVibrator"))
            {
                vibrator.Call("vibrate", milliseconds);
            }
#elif UNITY_IOS && !UNITY_EDITOR
            // iOS uses system vibration (fixed duration)
            Handheld.Vibrate();
#endif
        }
    }
    
    // Different vibration patterns for different actions
    public static void TriggerButtonVibration()
    {
        TriggerVibrationWithDuration(25); // Short vibration for buttons
    }
    
    public static void TriggerSlashVibration()
    {
        TriggerVibrationWithDuration(50); // Medium vibration for slashing
    }
    
    public static void TriggerSpecialVibration()
    {
        TriggerVibrationWithDuration(100); // Long vibration for special events
    }
    
    // Save settings to PlayerPrefs
    private void SaveSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume", MasterVolume.value);
        PlayerPrefs.SetFloat("MusicVolume", MusicVolume.value);
        PlayerPrefs.SetFloat("SFXVolume", SFXVolume.value);
        PlayerPrefs.SetFloat("SlashVolume", SlashVolume.value);
        PlayerPrefs.SetInt("Vibration", isVibrate ? 1 : 0);
        PlayerPrefs.Save();
    }
    
    // Load settings from PlayerPrefs
    private void LoadSettings()
    {
        // Load volume settings with default values (0dB = maximum volume)
        float masterVol = PlayerPrefs.GetFloat("MasterVolume", 0f); // Default to 0dB (max)
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 0f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 0f);
        float slashVol = PlayerPrefs.GetFloat("SlashVolume", 0f);
        
        // Load vibration setting
        isVibrate = PlayerPrefs.GetInt("Vibration", 1) == 1;
        
        // Apply loaded values to sliders
        isUpdatingSliders = true;
        MasterVolume.value = masterVol;
        MusicVolume.value = musicVol;
        SFXVolume.value = sfxVol;
        SlashVolume.value = slashVol;
        VibrationToggle.isOn = isVibrate;
        isUpdatingSliders = false;
        
        // Update internal volume level variables
        masterVolumeLevel = ConvertDbToLinear(masterVol);
        musicVolumeLevel = ConvertDbToLinear(musicVol);
        sfxVolumeLevel = ConvertDbToLinear(sfxVol);
        slashVolumeLevel = ConvertDbToLinear(slashVol);
    }
    
    // Update all audio mixer values
    private void UpdateAllAudioMixerValues()
    {
        audioMixer.SetFloat("Master Volume", MasterVolume.value);
        audioMixer.SetFloat("Music Volume", MusicVolume.value);
        audioMixer.SetFloat("SFX Volume", SFXVolume.value);
        audioMixer.SetFloat("Slash Volume", SlashVolume.value);
    }
    
    // Convert decibel value (-80 to 0) to linear value (0 to 1)
    private float ConvertDbToLinear(float dbValue)
    {
        return Mathf.Pow(10f, dbValue / 20f);
    }
    
    // Convert linear value (0 to 1) to decibel value (-40 to 0)
    private float ConvertLinearToDb(float linearValue)
    {
        if (linearValue <= 0.0001f) // Prevent log of zero
            return -40f;
        return 20f * Mathf.Log10(linearValue);
    }
    
    // Public methods for buttons to call (these will play SFX and vibrate)
    public void OnButtonClick()
    {
        PlayButtonSFX();
        TriggerButtonVibration();
    }
    
    // Method to manually trigger SFX for any button
    public void PlayButtonClickSFX()
    {
        PlayButtonSFX();
        TriggerButtonVibration();
    }
    
    // Public method for fruit slashing
    public static void OnFruitSlash()
    {
        TriggerSlashVibration();
    }
    
    // Public method for special events (combo, bonus, etc.)
    public static void OnSpecialEvent()
    {
        TriggerSpecialVibration();
    }
}