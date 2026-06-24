using UnityEngine;

/// <summary>
/// สร้างเสียง Beep ง่ายๆ สำหรับทดสอบ (ไม่ต้องใช้ไฟล์เสียง)
/// </summary>
public class SimpleAudioClipGenerator : MonoBehaviour
{
    public static AudioClip GenerateBeepSound(float frequency = 440f, float duration = 0.1f)
    {
        int sampleRate = 44100;
        int sampleCount = Mathf.FloorToInt(sampleRate * duration);
        
        AudioClip clip = AudioClip.Create("BeepSound", sampleCount, 1, sampleRate, false);
        float[] samples = new float[sampleCount];
        
        for (int i = 0; i < sampleCount; i++)
        {
            // สร้างคลื่นเสียง sine wave
            float t = i / (float)sampleRate;
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.5f;
            
            // Envelope (fade in/out) เพื่อไม่ให้เสียงกระเด็ง
            float envelope = 1f;
            float fadeTime = 0.01f; // 10ms fade
            int fadeSamples = Mathf.FloorToInt(sampleRate * fadeTime);
            
            if (i < fadeSamples)
            {
                envelope = i / (float)fadeSamples;
            }
            else if (i > sampleCount - fadeSamples)
            {
                envelope = (sampleCount - i) / (float)fadeSamples;
            }
            
            samples[i] *= envelope;
        }
        
        clip.SetData(samples, 0);
        return clip;
    }
    
    public static AudioClip GenerateClickSound()
    {
        // เสียง Click สูง + สั้น
        return GenerateBeepSound(1000f, 0.05f);
    }
    
    public static AudioClip GenerateJumpSound()
    {
        // เสียง Jump ขึ้นเสียง (sweep)
        int sampleRate = 44100;
        float duration = 0.15f;
        int sampleCount = Mathf.FloorToInt(sampleRate * duration);
        
        AudioClip clip = AudioClip.Create("JumpSound", sampleCount, 1, sampleRate, false);
        float[] samples = new float[sampleCount];
        
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float progress = t / duration;
            
            // ความถี่ขึ้นจาก 300Hz -> 600Hz
            float frequency = Mathf.Lerp(300f, 600f, progress);
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.3f;
            
            // Envelope
            float envelope = 1f - progress; // Fade out
            samples[i] *= envelope;
        }
        
        clip.SetData(samples, 0);
        return clip;
    }
    
    public static AudioClip GenerateAttackSound()
    {
        // เสียงฟาด (whoosh)
        int sampleRate = 44100;
        float duration = 0.2f;
        int sampleCount = Mathf.FloorToInt(sampleRate * duration);
        
        AudioClip clip = AudioClip.Create("AttackSound", sampleCount, 1, sampleRate, false);
        float[] samples = new float[sampleCount];
        
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float progress = t / duration;
            
            // ความถี่ลงจาก 800Hz -> 200Hz
            float frequency = Mathf.Lerp(800f, 200f, progress);
            
            // White noise component
            float noise = Random.Range(-1f, 1f) * 0.2f;
            
            samples[i] = (Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.4f + noise) * (1f - progress);
        }
        
        clip.SetData(samples, 0);
        return clip;
    }
    
    public static AudioClip GenerateDamageSound()
    {
        // เสียงโดนดาเมจ (low thud)
        return GenerateBeepSound(150f, 0.1f);
    }
    
    public static AudioClip GenerateHealSound()
    {
        // เสียงฟื้นเลือด (rising chime)
        int sampleRate = 44100;
        float duration = 0.3f;
        int sampleCount = Mathf.FloorToInt(sampleRate * duration);
        
        AudioClip clip = AudioClip.Create("HealSound", sampleCount, 1, sampleRate, false);
        float[] samples = new float[sampleCount];
        
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float progress = t / duration;
            
            // เล่น 3 โน้ตพร้อมกัน (chord)
            float freq1 = 523.25f; // C
            float freq2 = 659.25f; // E
            float freq3 = 783.99f; // G
            
            samples[i] = (
                Mathf.Sin(2f * Mathf.PI * freq1 * t) +
                Mathf.Sin(2f * Mathf.PI * freq2 * t) +
                Mathf.Sin(2f * Mathf.PI * freq3 * t)
            ) * 0.2f * (1f - progress);
        }
        
        clip.SetData(samples, 0);
        return clip;
    }
    
    public static AudioClip GenerateItemPickupSound()
    {
        // เสียงเก็บไอเท็ม (short chime)
        int sampleRate = 44100;
        float duration = 0.15f;
        int sampleCount = Mathf.FloorToInt(sampleRate * duration);
        
        AudioClip clip = AudioClip.Create("PickupSound", sampleCount, 1, sampleRate, false);
        float[] samples = new float[sampleCount];
        
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float progress = t / duration;
            
            // โน้ตคู่
            float freq1 = 1046.5f; // C6
            float freq2 = 1318.51f; // E6
            
            samples[i] = (
                Mathf.Sin(2f * Mathf.PI * freq1 * t) * 0.3f +
                Mathf.Sin(2f * Mathf.PI * freq2 * t) * 0.2f
            ) * (1f - progress);
        }
        
        clip.SetData(samples, 0);
        return clip;
    }
    
    public static AudioClip GenerateCheckpointSound()
    {
        // เสียง Checkpoint (fanfare)
        int sampleRate = 44100;
        float duration = 0.4f;
        int sampleCount = Mathf.FloorToInt(sampleRate * duration);
        
        AudioClip clip = AudioClip.Create("CheckpointSound", sampleCount, 1, sampleRate, false);
        float[] samples = new float[sampleCount];
        
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float progress = t / duration;
            
            // เล่น 4 โน้ตพร้อมกัน
            float freq1 = 523.25f;  // C
            float freq2 = 659.25f;  // E
            float freq3 = 783.99f;  // G
            float freq4 = 1046.5f;  // C (octave)
            
            samples[i] = (
                Mathf.Sin(2f * Mathf.PI * freq1 * t) * 0.15f +
                Mathf.Sin(2f * Mathf.PI * freq2 * t) * 0.15f +
                Mathf.Sin(2f * Mathf.PI * freq3 * t) * 0.15f +
                Mathf.Sin(2f * Mathf.PI * freq4 * t) * 0.15f
            ) * (1f - progress * 0.5f); // Sustain longer
        }
        
        clip.SetData(samples, 0);
        return clip;
    }
    
    public static AudioClip GenerateDashSound()
    {
        // เสียง Dash (whoosh)
        int sampleRate = 44100;
        float duration = 0.25f;
        int sampleCount = Mathf.FloorToInt(sampleRate * duration);
        
        AudioClip clip = AudioClip.Create("DashSound", sampleCount, 1, sampleRate, false);
        float[] samples = new float[sampleCount];
        
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float progress = t / duration;
            
            // Frequency sweep down + noise
            float frequency = Mathf.Lerp(1200f, 300f, progress);
            float noise = Random.Range(-1f, 1f) * 0.3f;
            
            samples[i] = (Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.3f + noise) * (1f - progress);
        }
        
        clip.SetData(samples, 0);
        return clip;
    }
    
    public static AudioClip GenerateDeathSound()
    {
        // เสียงตาย (descending tone)
        int sampleRate = 44100;
        float duration = 0.5f;
        int sampleCount = Mathf.FloorToInt(sampleRate * duration);
        
        AudioClip clip = AudioClip.Create("DeathSound", sampleCount, 1, sampleRate, false);
        float[] samples = new float[sampleCount];
        
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float progress = t / duration;
            
            // ลงเสียงช้าๆ
            float frequency = Mathf.Lerp(400f, 100f, progress);
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.4f * (1f - progress);
        }
        
        clip.SetData(samples, 0);
        return clip;
    }
}
