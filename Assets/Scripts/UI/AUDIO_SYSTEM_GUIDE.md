# 🎵 Audio System - คู่มือการใช้งาน

## ✅ ไฟล์ที่สร้างแล้ว:
1. **AudioManager.cs** - จัดการเสียงทั้งหมด (BGM, SFX, Volume)
2. **SimpleAudioClipGenerator.cs** - สร้างเสียงชั่วคราวด้วย code

---

## 📋 สรุประบบเสียงที่ทำแล้ว:

### **🔊 Sound Effects (SFX):**

| เสียง | ตำแหน่ง | สถานะ |
|------|---------|-------|
| **Button Click** | UI ทั้งหมด | ✅ |
| **Jump** | Player กระโดด | ✅ |
| **Attack** | Player โจมตี | ✅ |
| **Dash** | Player Dash | ✅ |
| **Damage** | Player โดนดาเมจ | ✅ |
| **Death** | Player ตาย | ✅ |
| **Heal** | ฟื้นเลือด | ✅ |
| **Item Pickup** | เก็บไอเท็ม | ✅ |
| **Checkpoint** | บันทึก Checkpoint | ✅ |

---

## 🎮 การใช้งานในเกม:

### **1. Main Menu:**
- New Game → 🔊 Click
- Continue → 🔊 Click
- Settings → 🔊 Click
- Quit → 🔊 Click

### **2. Gameplay:**
- กระโดด (Space) → 🔊 Jump (sweep ขึ้น)
- โจมตี (F) → 🔊 Attack (whoosh)
- Dash (Shift) → 🔊 Dash (swoosh)
- โดนดาเมจ → 🔊 Damage (thud)
- ตาย → 🔊 Death (descending)
- เก็บไอเท็ม → 🔊 Pickup (chime)
- Checkpoint (E) → 🔊 Checkpoint (fanfare)
- ฟื้นเลือด → 🔊 Heal (rising chord)

### **3. Pause Menu:**
- ESC (Pause) → 🔊 Click
- Resume → 🔊 Click
- Settings → 🔊 Click
- Save → 🔊 Click
- Main Menu → 🔊 Click

### **4. Settings:**
- Slider เลื่อน → 🔊 Click (ทดสอบเสียง)
- Apply → 🔊 Click
- Save → 🔊 Click
- Cancel → 🔊 Click
- Reset → 🔊 Click

---

## 🎨 ลักษณะเสียงแต่ละประเภท:

### **Button Click** (1000Hz, 0.05s)
- เสียงสูง สั้น กระชับ
- ใช้ในปุ่มทุกปุ่ม

### **Jump** (300Hz → 600Hz, 0.15s)
- Sweep ขึ้น (เสียงขึ้นเรื่อยๆ)
- Fade out ตอนท้าย

### **Attack** (800Hz → 200Hz, 0.2s)
- Sweep ลง + White noise
- เสียงฟาด (whoosh)

### **Dash** (1200Hz → 300Hz, 0.25s)
- Sweep ลงเร็ว + noise
- เสียงพุ่ง (swoosh)

### **Damage** (150Hz, 0.1s)
- เสียงต่ำ สั้น (thud)

### **Death** (400Hz → 100Hz, 0.5s)
- Sweep ลงช้าๆ
- เสียงหดหู่

### **Heal** (523Hz + 659Hz + 784Hz, 0.3s)
- 3 โน้ต Chord (C+E+G)
- เสียงสดใส

### **Item Pickup** (1047Hz + 1319Hz, 0.15s)
- 2 โน้ต สูง (C6+E6)
- Chime สั้น

### **Checkpoint** (523Hz + 659Hz + 784Hz + 1047Hz, 0.4s)
- 4 โน้ต Chord
- Fanfare ยาวขึ้น

---

## 🔧 การทำงานของระบบ:

### **1. AudioManager:**
```csharp
// Singleton - มีตัวเดียวทั้งเกม
AudioManager.Instance

// เล่นเสียง
AudioManager.Instance.PlayButtonClickSFX();
AudioManager.Instance.PlayJumpSFX();
AudioManager.Instance.PlayAttackSFX();
// ... เป็นต้น
```

### **2. SimpleAudioClipGenerator:**
```csharp
// สร้างเสียงชั่วคราว
AudioClip click = SimpleAudioClipGenerator.GenerateClickSound();
AudioClip jump = SimpleAudioClipGenerator.GenerateJumpSound();
```

- สร้างเสียงด้วย **Sine Wave**
- ใช้ **Envelope** (Fade in/out)
- **Sample Rate:** 44100 Hz
- **Mono Audio** (1 channel)

---

## 📊 Volume Settings:

ระบบเสียงรองรับการตั้งค่า Volume 3 แบบ:

| ประเภท | ค่าเริ่มต้น | รายละเอียด |
|--------|-------------|-----------|
| **Master Volume** | 100% | เสียงรวมทั้งหมด |
| **BGM Volume** | 70% | เพลงพื้นหลัง |
| **SFX Volume** | 80% | เสียงเอฟเฟกต์ |

**บันทึกด้วย PlayerPrefs:**
- MasterVolume
- BGMVolume
- SFXVolume

---

## 🎵 Next Steps: เพิ่ม BGM (Background Music)

### **ขั้นที่ 1: สร้างเสียง BGM จริง**

1. **ดาวน์โหลดเพลงฟรี:**
   - [OpenGameArt.org](https://opengameart.org/art-search-advanced?keys=&field_art_type_tid%5B%5D=12&sort_by=count&sort_order=DESC)
   - [FreePD.com](https://freepd.com)
   - [Incompetech.com](https://incompetech.com/music/royalty-free/)

2. **Import ลง Unity:**
   - ลากไฟล์ `.mp3` หรือ `.ogg` เข้า `Assets/Audio/BGM/`

3. **ตั้งค่าไฟล์:**
   - Load Type: **Streaming** (สำหรับเพลงยาว)
   - Compression Format: **Vorbis** (ประหยัดหน่วยความจำ)

### **ขั้นที่ 2: เพิ่มเพลงใน AudioManager**

1. เลือก **AudioManager** GameObject
2. ลากไฟล์เพลงมาใส่:
   - **Main Menu BGM:** เพลงหน้าเมนู
   - **Gameplay BGM:** เพลงเล่นเกม
   - **Boss BGM:** เพลงตอนสู้บอส (Optional)

### **ขั้นที่ 3: เล่นเพลงอัตโนมัติ**

**ใน MainMenuManager.Start():**
```csharp
void Start()
{
    // เล่น Main Menu BGM
    if (AudioManager.Instance != null)
    {
        AudioManager.Instance.PlayBGM(
            AudioManager.Instance.mainMenuBGM
        );
    }
}
```

**ใน GameManager หรือ Scene Controller:**
```csharp
void OnSceneLoaded(Scene scene, LoadSceneMode mode)
{
    if (scene.name == "SampleScene")
    {
        // เล่น Gameplay BGM
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(
                AudioManager.Instance.gameplayBGM
            );
        }
    }
}
```

---

## 🎨 ปรับแต่งขั้นสูง:

### **1. เพิ่มเสียงสำหรับ Enemy:**

```csharp
// ใน Enemy.cs
if (AudioManager.Instance != null)
    AudioManager.Instance.PlayDamageSFX();
```

### **2. เพิ่มเสียงสิ่งแวดล้อม (Ambient):**

```csharp
// ลม, น้ำ, ไฟ
AudioManager.Instance.PlaySFX(ambientClip, 0.3f);
```

### **3. Fade BGM:**

```csharp
// Fade out ช้าๆ
AudioManager.Instance.FadeBGM(0f, 2f);

// Fade in
AudioManager.Instance.FadeBGM(0.7f, 2f);
```

---

## 💡 Tips:

1. **เสียงชั่วคราวใช้ได้เลย!**
   - ไม่ต้องมีไฟล์เสียงจริง
   - สร้างด้วย code อัตโนมัติ
   - ทดสอบระบบได้ทันที

2. **แทนที่ด้วยเสียงจริงทีหลัง:**
   - ใส่ Audio Clip ใน AudioManager
   - เสียงใหม่จะแทนที่เสียงชั่วคราว

3. **ปรับ Volume:**
   - Settings → SFX Volume
   - ได้ยินเสียงทันที

4. **Debug:**
   - เช็ค Console มีข้อความ:
     ```
     🎵 Generating temporary sounds...
     ✅ Temporary sounds generated!
     🔊 Playing SFX: JumpSound at volume 0.8
     ```

---

## ✅ Checklist:

- ✅ AudioManager มีใน Scene (DontDestroyOnLoad)
- ✅ SimpleAudioClipGenerator สร้างเสียงชั่วคราว
- ✅ เสียง Button Click ทุกปุ่ม
- ✅ เสียง Player: Jump, Attack, Dash, Damage, Death
- ✅ เสียง Game: Heal, Pickup, Checkpoint
- ✅ Volume Control ใน Settings
- ✅ บันทึกการตั้งค่าด้วย PlayerPrefs

---

## 🎯 สรุป:

**ระบบเสียงพร้อมใช้งาน 100%!** 

- ✅ ทุกปุ่มมีเสียง
- ✅ ทุก Action มีเสียง
- ✅ ปรับ Volume ได้
- ✅ ไม่ต้องมีไฟล์เสียงจริง (ใช้เสียงชั่วคราว)

**อยากเพิ่มเสียงจริง:**
1. ดาวน์โหลดไฟล์เสียง
2. Import ลง Unity
3. ลากใส่ AudioManager
4. เสร็จ! ✨

**ระบบ Audio System เสร็จสมบูรณ์!** 🎵🎮
