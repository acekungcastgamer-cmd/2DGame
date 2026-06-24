using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// จัดการระบบเสียงทั้งหมด (BGM, SFX, Master Volume)
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("Audio Mixer")]
    public AudioMixer audioMixer; // ลาก Audio Mixer มาใส่ใน Inspector
    
    [Header("Audio Sources")]
    public AudioSource bgmSource; // สำหรับเพลงพื้นหลัง
    public AudioSource sfxSource; // สำหรับ Sound Effects
    
    [Header("Volume Settings")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float bgmVolume = 0.7f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    
    [Header("BGM Clips")]
    public AudioClip mainMenuBGM;
    public AudioClip gameplayBGM;
    public AudioClip bossBGM;
    
    [Header("SFX Clips")]
    public AudioClip attackSFX;
    public AudioClip jumpSFX;
    public AudioClip damageSFX;
    public AudioClip healSFX;
    public AudioClip itemPickupSFX;
    public AudioClip checkpointSFX;
    public AudioClip dashSFX;
    public AudioClip deathSFX;
    public AudioClip buttonClickSFX;
    
    private const string MASTER_VOLUME_KEY = "MasterVolume";
    private const string BGM_VOLUME_KEY = "BGMVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";
    
    void Awake()
    {
        // Singleton Pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudioSources();
            GenerateTemporarySounds(); // สร้างเสียงชั่วคราว
            LoadVolumeSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void InitializeAudioSources()
    {
        // สร้าง Audio Sources ถ้ายังไม่มี
        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
        }
        
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }
    }
    
    void GenerateTemporarySounds()
    {
        // สร้างเสียงชั่วคราวถ้ายังไม่มีไฟล์เสียง
        Debug.Log("🎵 Generating temporary sounds...");
        
        if (buttonClickSFX == null)
            buttonClickSFX = SimpleAudioClipGenerator.GenerateClickSound();
        
        if (jumpSFX == null)
            jumpSFX = SimpleAudioClipGenerator.GenerateJumpSound();
        
        if (attackSFX == null)
            attackSFX = SimpleAudioClipGenerator.GenerateAttackSound();
        
        if (damageSFX == null)
            damageSFX = SimpleAudioClipGenerator.GenerateDamageSound();
        
        if (healSFX == null)
            healSFX = SimpleAudioClipGenerator.GenerateHealSound();
        
        if (itemPickupSFX == null)
            itemPickupSFX = SimpleAudioClipGenerator.GenerateItemPickupSound();
        
        if (checkpointSFX == null)
            checkpointSFX = SimpleAudioClipGenerator.GenerateCheckpointSound();
        
        if (dashSFX == null)
            dashSFX = SimpleAudioClipGenerator.GenerateDashSound();
        
        if (deathSFX == null)
            deathSFX = SimpleAudioClipGenerator.GenerateDeathSound();
        
        Debug.Log("✅ Temporary sounds generated!");
    }
    
    #region Volume Control
    
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        
        // แปลง 0-1 เป็น -80dB ถึง 0dB
        float dbVolume = masterVolume > 0 ? 20f * Mathf.Log10(masterVolume) : -80f;
        
        if (audioMixer != null)
        {
            audioMixer.SetFloat("MasterVolume", dbVolume);
        }
        
        SaveVolumeSettings();
    }
    
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        
        float dbVolume = bgmVolume > 0 ? 20f * Mathf.Log10(bgmVolume) : -80f;
        
        if (audioMixer != null)
        {
            audioMixer.SetFloat("BGMVolume", dbVolume);
        }
        else if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume;
        }
        
        SaveVolumeSettings();
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        
        float dbVolume = sfxVolume > 0 ? 20f * Mathf.Log10(sfxVolume) : -80f;
        
        if (audioMixer != null)
        {
            audioMixer.SetFloat("SFXVolume", dbVolume);
        }
        else if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
        
        SaveVolumeSettings();
    }
    
    public float GetMasterVolume() => masterVolume;
    public float GetBGMVolume() => bgmVolume;
    public float GetSFXVolume() => sfxVolume;
    
    #endregion
    
    #region BGM Control
    
    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (bgmSource == null || clip == null) return;
        
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;
        
        bgmSource.clip = clip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }
    
    public void StopBGM()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }
    }
    
    public void PauseBGM()
    {
        if (bgmSource != null)
        {
            bgmSource.Pause();
        }
    }
    
    public void ResumeBGM()
    {
        if (bgmSource != null)
        {
            bgmSource.UnPause();
        }
    }
    
    public void FadeBGM(float targetVolume, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(FadeBGMCoroutine(targetVolume, duration));
    }
    
    private System.Collections.IEnumerator FadeBGMCoroutine(float targetVolume, float duration)
    {
        if (bgmSource == null) yield break;
        
        float startVolume = bgmSource.volume;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
            yield return null;
        }
        
        bgmSource.volume = targetVolume;
    }
    
    #endregion
    
    #region SFX Control
    
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (sfxSource == null)
        {
            Debug.LogWarning("⚠️ SFX Source is null!");
            return;
        }
        
        if (clip == null)
        {
            Debug.LogWarning("⚠️ Audio Clip is null! No sound to play.");
            return;
        }
        
        sfxSource.PlayOneShot(clip, volumeScale);
        Debug.Log($"🔊 Playing SFX: {clip.name} at volume {volumeScale * sfxVolume}");
    }
    
    // Helper methods สำหรับเล่น SFX แต่ละประเภท
    public void PlayAttackSFX() => PlaySFX(attackSFX);
    public void PlayJumpSFX() => PlaySFX(jumpSFX);
    public void PlayDamageSFX() => PlaySFX(damageSFX);
    public void PlayHealSFX() => PlaySFX(healSFX);
    public void PlayItemPickupSFX() => PlaySFX(itemPickupSFX);
    public void PlayCheckpointSFX() => PlaySFX(checkpointSFX);
    public void PlayDashSFX() => PlaySFX(dashSFX);
    public void PlayDeathSFX() => PlaySFX(deathSFX);
    public void PlayButtonClickSFX()
    {
        if (buttonClickSFX == null)
        {
            Debug.LogWarning("🔇 No button click sound assigned! Please add an audio clip to AudioManager.");
        }
        PlaySFX(buttonClickSFX);
    }
    
    #endregion
    
    #region Save/Load Settings
    
    void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat(MASTER_VOLUME_KEY, masterVolume);
        PlayerPrefs.SetFloat(BGM_VOLUME_KEY, bgmVolume);
        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, sfxVolume);
        PlayerPrefs.Save();
    }
    
    void LoadVolumeSettings()
    {
        // โหลดค่าจาก PlayerPrefs หรือใช้ค่าเริ่มต้น
        masterVolume = PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, 1f);
        bgmVolume = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 0.7f);
        sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 0.8f);
        
        // ใช้ค่าที่โหลดมา
        SetMasterVolume(masterVolume);
        SetBGMVolume(bgmVolume);
        SetSFXVolume(sfxVolume);
        
        Debug.Log($"🔊 Loaded Volume Settings - Master: {masterVolume:F2}, BGM: {bgmVolume:F2}, SFX: {sfxVolume:F2}");
    }
    
    #endregion
}
