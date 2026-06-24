# ⚙️ Settings Menu - คู่มือการตั้งค่า

## ✅ ไฟล์ที่สร้างแล้ว:
1. **AudioManager.cs** - จัดการระบบเสียง (Master, BGM, SFX)
2. **SettingsManager.cs** - จัดการ UI และบันทึกการตั้งค่า

---

## 📝 Part 1: สร้าง Settings Menu UI

### **Step 1.1: สร้าง Settings Panel**

1. เปิด **MainMenu Scene** (หรือ Scene ที่ต้องการ)
2. Right-click Canvas → UI → Panel
3. ตั้งชื่อ: `SettingsPanel`

#### ตั้งค่า Panel:
- **Anchor:** Stretch (เต็มจอ)
- **Color:** สีดำโปร่งใส (Alpha: 200)

---

### **Step 1.2: สร้าง Content Panel**

1. Right-click SettingsPanel → UI → Panel
2. ตั้งชื่อ: `ContentPanel`

#### ตั้งค่า:
- **Width:** 800
- **Height:** 600
- **Anchor:** Center
- **Color:** สีน้ำเงินเข้ม หรือสีที่ชอบ

---

### **Step 1.3: สร้าง Header (Title)**

1. Right-click ContentPanel → UI → Text - TextMeshPro
2. ตั้งชื่อ: `TitleText`

#### ตั้งค่า:
- **Text:** "⚙️ SETTINGS"
- **Font Size:** 48
- **Alignment:** Center
- **Position:** บนสุดของ Panel
- **Width:** 700
- **Height:** 80

---

## 🔊 Part 2: Volume Settings

### **Step 2.1: สร้าง Volume Section**

1. Right-click ContentPanel → Create Empty
2. ตั้งชื่อ: `VolumeSection`
3. Position: ด้านบนของ Content (Y: 200)

---

### **Step 2.2: Master Volume Slider**

#### 2.2.1 สร้าง Header
1. Right-click VolumeSection → UI → Text - TextMeshPro
2. ตั้งชื่อ: `MasterVolumeLabel`
3. ตั้งค่า:
   - **Text:** "Master Volume"
   - **Font Size:** 24
   - **Position:** X: -200, Y: 0

#### 2.2.2 สร้าง Slider
1. Right-click VolumeSection → UI → Slider
2. ตั้งชื่อ: `MasterVolumeSlider`
3. ตั้งค่า:
   - **Position:** X: 50, Y: 0
   - **Width:** 300
   - **Min Value:** 0
   - **Max Value:** 1
   - **Value:** 1
   - **Whole Numbers:** OFF

#### 2.2.3 สร้าง Value Text
1. Right-click VolumeSection → UI → Text - TextMeshPro
2. ตั้งชื่อ: `MasterVolumeText`
3. ตั้งค่า:
   - **Text:** "100%"
   - **Font Size:** 24
   - **Position:** X: 250, Y: 0

---

### **Step 2.3: BGM Volume Slider**

**ทำซ้ำขั้นตอนเดียวกับ Master Volume** แต่:
- ตั้งชื่อ: `BGMVolumeLabel`, `BGMVolumeSlider`, `BGMVolumeText`
- **Position Y:** -60 (ต่ำกว่า Master Volume)
- **Label:** "Background Music"
- **Default Value:** 0.7

---

### **Step 2.4: SFX Volume Slider**

**ทำซ้ำอีกครั้ง:**
- ตั้งชื่อ: `SFXVolumeLabel`, `SFXVolumeSlider`, `SFXVolumeText`
- **Position Y:** -120
- **Label:** "Sound Effects"
- **Default Value:** 0.8

---

## 🖥️ Part 3: Graphics Settings

### **Step 3.1: สร้าง Graphics Section**

1. Right-click ContentPanel → Create Empty
2. ตั้งชื่อ: `GraphicsSection`
3. Position: Y: 0 (กลาง Panel)

---

### **Step 3.2: Resolution Dropdown**

#### 3.2.1 Label
1. Right-click GraphicsSection → UI → Text - TextMeshPro
2. ตั้งชื่อ: `ResolutionLabel`
3. ตั้งค่า:
   - **Text:** "Resolution"
   - **Position:** X: -200, Y: 0

#### 3.2.2 Dropdown
1. Right-click GraphicsSection → UI → Dropdown - TextMeshPro
2. ตั้งชื่อ: `ResolutionDropdown`
3. ตั้งค่า:
   - **Position:** X: 50, Y: 0
   - **Width:** 300

---

### **Step 3.3: Fullscreen Toggle**

#### 3.3.1 Label
1. Right-click GraphicsSection → UI → Text - TextMeshPro
2. ตั้งชื่อ: `FullscreenLabel`
3. ตั้งค่า:
   - **Text:** "Fullscreen"
   - **Position:** X: -200, Y: -60

#### 3.3.2 Toggle
1. Right-click GraphicsSection → UI → Toggle
2. ตั้งชื่อ: `FullscreenToggle`
3. ตั้งค่า:
   - **Position:** X: 50, Y: -60
   - **Is On:** true

---

### **Step 3.4: Quality Dropdown**

**ทำเหมือน Resolution:**
- ตั้งชื่อ: `QualityLabel`, `QualityDropdown`
- **Position Y:** -120
- **Label:** "Quality"

---

### **Step 3.5: VSync Toggle**

**ทำเหมือน Fullscreen:**
- ตั้งชื่อ: `VSyncLabel`, `VSyncToggle`
- **Position Y:** -180
- **Label:** "VSync"
- **Default:** true

---

## 🎮 Part 4: Action Buttons

### **Step 4.1: สร้าง Button Container**

1. Right-click ContentPanel → Create Empty
2. ตั้งชื่อ: `ButtonsSection`
3. Position: Y: -220 (ด้านล่าง Panel)

---

### **Step 4.2: สร้างปุ่ม**

สร้างปุ่มต่อไปนี้ (แบบเรียงในแนวนอน):

#### Apply Button
- **Position:** X: -220, Y: 0
- **Width:** 120, **Height:** 50
- **Text:** "Apply"

#### Save Button
- **Position:** X: -80, Y: 0
- **Width:** 120, **Height:** 50
- **Text:** "Save"

#### Cancel Button
- **Position:** X: 60, Y: 0
- **Width:** 120, **Height:** 50
- **Text:** "Cancel"

#### Reset Button
- **Position:** X: 200, Y: 0
- **Width:** 120, **Height:** 50
- **Text:** "Reset"

---

## 🔧 Part 5: Setup Scripts

### **Step 5.1: สร้าง AudioManager Object**

1. Right-click Hierarchy → Create Empty
2. ตั้งชื่อ: `AudioManager`
3. Add Component → **AudioManager** Script

#### ตั้งค่า (Inspector):
- ⚠️ **Audio Mixer:** ปล่อยว่างไว้ก่อน (สร้างทีหลัง)
- ⚠️ **BGM Source:** ปล่อยว่าง (Script จะสร้างให้อัตโนมัติ)
- ⚠️ **SFX Source:** ปล่อยว่าง

**Note:** Script จะสร้าง Audio Sources อัตโนมัติ!

---

### **Step 5.2: Setup SettingsManager**

1. เลือก **SettingsPanel**
2. Add Component → **SettingsManager** Script

#### ลาก UI Elements มาใส่:

**UI References:**
- Settings Panel: ลาก `SettingsPanel` มาใส่

**Volume Sliders:**
- Master Volume Slider: ลาก `MasterVolumeSlider`
- BGM Volume Slider: ลาก `BGMVolumeSlider`
- SFX Volume Slider: ลาก `SFXVolumeSlider`

**Volume Value Texts:**
- Master Volume Text: ลาก `MasterVolumeText`
- BGM Volume Text: ลาก `BGMVolumeText`
- SFX Volume Text: ลาก `SFXVolumeText`

**Graphics Settings:**
- Resolution Dropdown: ลาก `ResolutionDropdown`
- Fullscreen Toggle: ลาก `FullscreenToggle`
- Quality Dropdown: ลาก `QualityDropdown`
- VSync Toggle: ลาก `VSyncToggle`

**Buttons:**
- Apply Button: ลาก `ApplyButton`
- Save Button: ลาก `SaveButton`
- Cancel Button: ลาก `CancelButton`
- Reset Button: ลาก `ResetButton`

---

## 🔗 Part 6: เชื่อมต่อกับ Main Menu และ Pause Menu

### **Step 6.1: Setup ใน Main Menu Scene**

1. เปิด **MainMenu Scene**
2. เลือก **Canvas** (ที่มี MainMenuManager)

#### ใน Inspector → MainMenuManager:
- **Settings Manager:** ลาก `SettingsPanel` มาใส่ (object ที่มี SettingsManager script)

---

### **Step 6.2: Setup ใน Game Scene (Pause Menu)**

1. เปิด **SampleScene** (หรือ Scene เกมหลัก)
2. เลือก **Canvas** (ที่มี PauseMenuManager)

#### ใน Inspector → PauseMenuManager:
- **Settings Manager:** ลาก `SettingsPanel` มาใส่

---

## 🧪 Part 7: ทดสอบระบบ

### **Test Case 1: Volume Settings**

1. เปิดเกม (Main Menu)
2. กดปุ่ม **Settings**
3. ✅ Settings Panel แสดงขึ้น
4. ลาก **Master Volume Slider**
5. ✅ เห็นตัวเลข % เปลี่ยน
6. ลาก **SFX Volume Slider**
7. ✅ ได้ยินเสียง "Click" ทดสอบ
8. กดปุ่ม **Save**
9. ✅ ข้อความ "Settings saved!" ใน Console
10. ปิดเกมแล้วเปิดใหม่
11. ✅ ระดับเสียงยังเท่าเดิม (บันทึกสำเร็จ)

---

### **Test Case 2: Graphics Settings**

1. เปิด Settings
2. เปลี่ยน **Resolution** (เช่น 1920x1080 → 1280x720)
3. กด **Apply**
4. ✅ ความละเอียดหน้าจอเปลี่ยน
5. เปิด/ปิด **Fullscreen Toggle**
6. กด **Apply**
7. ✅ โหมดหน้าจอเปลี่ยน
8. เปลี่ยน **Quality** (เช่น High → Medium)
9. ✅ คุณภาพกราฟิกเปลี่ยน
10. กด **Save**
11. ✅ การตั้งค่าบันทึก

---

### **Test Case 3: Reset to Defaults**

1. เปิด Settings
2. ปรับค่าต่างๆ ให้ต่างจากเดิม
3. กดปุ่ม **Reset**
4. ✅ ค่าทุกอย่างกลับเป็นค่าเริ่มต้น:
   - Master: 100%
   - BGM: 70%
   - SFX: 80%
   - Fullscreen: On
   - VSync: On

---

### **Test Case 4: Cancel Button**

1. เปิด Settings
2. ปรับค่าต่างๆ
3. กดปุ่ม **Cancel** (ไม่กด Save)
4. ✅ Settings Panel ปิด
5. เปิด Settings อีกครั้ง
6. ✅ ค่าทุกอย่างกลับเป็นค่าก่อนหน้า (ไม่บันทึก)

---

### **Test Case 5: Settings จาก Pause Menu**

1. เล่นเกม (กด Play)
2. กด **ESC** (Pause)
3. กดปุ่ม **Settings** ใน Pause Menu
4. ✅ Settings Panel แสดงขึ้น
5. ปรับค่าต่างๆ
6. กด **Save**
7. ✅ การตั้งค่าบันทึก
8. กด **Cancel**
9. ✅ กลับไปที่ Pause Menu

---

## ⚙️ ฟีเจอร์ทั้งหมด:

| ฟีเจอร์ | รายละเอียด | สถานะ |
|---------|-----------|-------|
| **Master Volume** | ปรับระดับเสียงรวม 0-100% | ✅ |
| **BGM Volume** | ปรับเสียงเพลงพื้นหลัง | ✅ |
| **SFX Volume** | ปรับเสียงเอฟเฟกต์ + ทดสอบเสียง | ✅ |
| **Resolution** | เลือกความละเอียดหน้าจอ | ✅ |
| **Fullscreen** | สลับโหมดเต็มจอ/หน้าต่าง | ✅ |
| **Quality** | ปรับคุณภาพกราฟิก | ✅ |
| **VSync** | เปิด/ปิด VSync | ✅ |
| **Apply** | ใช้การตั้งค่า (ไม่บันทึก) | ✅ |
| **Save** | บันทึกการตั้งค่า | ✅ |
| **Cancel** | ปิดโดยไม่บันทึก | ✅ |
| **Reset** | รีเซ็ตเป็นค่าเริ่มต้น | ✅ |
| **PlayerPrefs** | บันทึกถาวร | ✅ |

---

## 🎵 Part 8: เพิ่มเสียง (Optional - ทำทีหลัง)

### **สำหรับในอนาคต:**

เมื่อมีไฟล์เสียงแล้ว:

1. สร้าง **Audio Mixer**:
   - Right-click Project → Create → Audio Mixer
   - ตั้งชื่อ: `MainAudioMixer`
   - สร้าง Group: Master, BGM, SFX

2. เพิ่ม Exposed Parameters:
   - Master → MasterVolume
   - BGM → BGMVolume
   - SFX → SFXVolume

3. ใส่ใน AudioManager:
   - ลาก `MainAudioMixer` มาใส่ Audio Mixer

4. เพิ่มไฟล์เสียง:
   - ลาก Audio Clips ไปใส่ใน AudioManager:
     - Main Menu BGM
     - Gameplay BGM
     - Attack SFX
     - Jump SFX
     - etc.

---

## 📋 Checklist:

- ✅ สร้าง AudioManager GameObject
- ✅ สร้าง Settings Panel UI
- ✅ สร้าง Volume Sliders (3 ตัว)
- ✅ สร้าง Graphics Settings (Resolution, Fullscreen, Quality, VSync)
- ✅ สร้างปุ่ม (Apply, Save, Cancel, Reset)
- ✅ เพิ่ม AudioManager Script
- ✅ เพิ่ม SettingsManager Script
- ✅ ลาก UI Elements มาใส่ Script
- ✅ เชื่อมต่อกับ MainMenuManager
- ✅ เชื่อมต่อกับ PauseMenuManager
- ✅ ทดสอบ Volume Settings
- ✅ ทดสอบ Graphics Settings
- ✅ ทดสอบ Save/Load
- ✅ ทดสอบ Reset

---

## ⚠️ หมายเหตุสำคัญ:

1. **AudioManager ต้องมีใน Scene แรก (MainMenu)**
   - มี DontDestroyOnLoad → จะอยู่ตลอดทุก Scene

2. **ถ้ายังไม่มีไฟล์เสียง**
   - AudioManager ยังใช้งานได้ แต่จะไม่มีเสียงเล่น
   - Slider ยังทำงานและบันทึกค่าได้

3. **Settings Panel ควรอยู่ใน Canvas เดียวกับ Menu**
   - Main Menu → SettingsPanel ใน MainMenu Canvas
   - Pause Menu → SettingsPanel ใน Game Canvas (คนละตัว)

4. **Resolution Dropdown**
   - จะโหลด resolution ที่ระบบรองรับอัตโนมัติ
   - ถ้าเล่นบน Monitor หลายตัว อาจมี resolution มากมาย

---

## 🐛 Troubleshooting:

**ปัญหา 1:** Slider เลื่อนแล้วไม่มีเสียง
- ✅ ยังไม่มีไฟล์เสียง → ปกติ! (ทำทีหลังได้)
- ✅ ตรวจสอบว่า AudioManager อยู่ใน Scene

**ปัญหา 2:** กด Save แล้วค่าไม่บันทึก
- ✅ ตรวจสอบ Console มี Error หรือไม่
- ✅ ตรวจสอบว่า SettingsManager ถูก Setup ครบ

**ปัญหา 3:** Resolution ไม่เปลี่ยน
- ✅ ต้องกดปุ่ม **Apply** ก่อน
- ✅ ตรวจสอบว่าเลือก Resolution ที่ Monitor รองรับ

**ปัญหา 4:** Fullscreen Toggle ไม่ทำงาน
- ✅ ต้องกด Apply หลังจากเปลี่ยน Toggle
- ✅ ใน Editor อาจทำงานไม่ถูกต้อง → ทดสอบใน Build

---

## 🎯 Next Steps:

หลังจาก Settings Menu เสร็จ:
1. ✅ ทดสอบทุก Test Case
2. ✅ ตกแต่ง UI ให้สวยงาม
3. 🎵 เพิ่มไฟล์เสียง (Audio System)
4. ✨ เพิ่ม Transition Effects
5. 🎨 เพิ่ม Visual Effects

**Settings Menu พร้อมใช้งาน!** ⚙️✨

