# ⏸️ Pause Menu Setup Guide

## ✅ ไฟล์ที่สร้างแล้ว:
- **PauseMenuManager.cs** - จัดการ Pause Menu

---

## 📝 ขั้นตอนการสร้าง Pause Menu UI:

### **Step 1: เปิด Scene เกม**
1. เปิด Scene `SampleScene.unity` (หรือ Scene เกมหลัก)
2. ต้องมี Canvas อยู่แล้ว (ถ้าไม่มีให้สร้าง: Right-click Hierarchy → UI → Canvas)

---

### **Step 2: สร้าง Pause Menu Panel**

#### 2.1 สร้าง Panel หลัก
1. Right-click Canvas → UI → Panel
2. ตั้งชื่อ: `PauseMenuPanel`
3. Properties:
   - **ปิดไว้ก่อน** (Uncheck Active ใน Inspector)
   - Color: สีดำโปร่งใส (RGBA: 0, 0, 0, **220**)
   - Anchor: Stretch (กดปุ่ม Anchor Presets → เลือก Stretch All)

#### 2.2 สร้าง Title Text
1. Right-click PauseMenuPanel → UI → Text - TextMeshPro
2. ตั้งชื่อ: `PauseTitle`
3. Properties:
   - Text: `"PAUSED"`
   - Font Size: `80`
   - Alignment: Center
   - Color: White
   - Position: Top center (**Y: 250**)

#### 2.3 สร้างปุ่ม Resume
1. Right-click PauseMenuPanel → UI → Button - TextMeshPro
2. ตั้งชื่อ: `ResumeButton`
3. Properties:
   - Text: `"RESUME"`
   - Width: `350`, Height: `70`
   - Position: Center (**Y: 80**)
   - Font Size: `32`
   - Color: `Normal: Green, Highlighted: Yellow`

#### 2.4 สร้างปุ่ม Settings
1. Duplicate `ResumeButton` (Ctrl+D)
2. ตั้งชื่อ: `SettingsButton`
3. Properties:
   - Text: `"SETTINGS"`
   - Position: Center (**Y: 0**)
   - Color: `Normal: White, Highlighted: Yellow`

#### 2.5 สร้างปุ่ม Save
1. Duplicate `SettingsButton`
2. ตั้งชื่อ: `SaveButton`
3. Properties:
   - Text: `"SAVE GAME"`
   - Position: Center (**Y: -80**)
   - Color: `Normal: Cyan, Highlighted: Yellow`

#### 2.6 สร้างปุ่ม Main Menu
1. Duplicate `SaveButton`
2. ตั้งชื่อ: `MainMenuButton`
3. Properties:
   - Text: `"MAIN MENU"`
   - Position: Center (**Y: -160**)
   - Color: `Normal: Red, Highlighted: Yellow`

---

### **Step 3: สร้าง Settings Panel (ใช้ร่วมกับ Pause)**

1. Right-click Canvas → UI → Panel
2. ตั้งชื่อ: `SettingsPanel` (ถ้ายังไม่มี)
3. **ปิดไว้ก่อน** (Uncheck Active)
4. Color: สีดำโปร่งใส (RGBA: 0, 0, 0, **220**)

#### 3.1 สร้าง Settings Title
1. Right-click SettingsPanel → UI → Text - TextMeshPro
2. Text: `"SETTINGS"`
3. Font Size: `60`, Position: Top (**Y: 250**)

#### 3.2 สร้างปุ่ม Back
1. Right-click SettingsPanel → UI → Button - TextMeshPro
2. ตั้งชื่อ: `BackButton`
3. Properties:
   - Text: `"BACK"`
   - Width: `300`, Height: `70`
   - Position: Bottom (**Y: -250**)

#### 3.3 (Optional) เพิ่ม Volume Sliders
1. Right-click SettingsPanel → UI → Slider
2. ตั้งชื่อ: `MasterVolumeSlider`
3. Position: Center (**Y: 100**)
4. เพิ่ม Text label: `"Master Volume"`

*(ทำซ้ำสำหรับ BGM และ SFX)*

---

### **Step 4: เพิ่ม PauseMenuManager Script**

1. สร้าง Empty GameObject ใน Scene
2. ตั้งชื่อ: `PauseMenuManager`
3. Add Component → `PauseMenuManager` Script
4. **Drag & Drop ใน Inspector:**
   - Pause Menu Panel → `PauseMenuPanel`
   - Settings Panel → `SettingsPanel`
   - Resume Button → `ResumeButton`
   - Settings Button → `SettingsButton`
   - Save Button → `SaveButton`
   - Main Menu Button → `MainMenuButton`
   - Back Button → `BackButton`
5. ตั้งค่า:
   - Pause Key: `Escape` (ค่าเริ่มต้น)

---

### **Step 5: ตรวจสอบ Canvas Settings**

1. เลือก Canvas
2. Inspector → Canvas:
   - Render Mode: `Screen Space - Overlay`
3. Inspector → Canvas Scaler:
   - UI Scale Mode: `Scale With Screen Size`
   - Reference Resolution: `1920 x 1080`
   - Screen Match Mode: `Match Width Or Height`
   - Match: `0.5`

---

## 🧪 ทดสอบ:

1. กด Play ▶️
2. **กด ESC** → เห็น Pause Menu
3. ทดสอบปุ่ม:
   - ✅ **Resume** → ปิด Pause Menu, เกมเล่นต่อ
   - ✅ **Settings** → เปิด Settings Panel
   - ✅ **Back** (ใน Settings) → กลับ Pause Menu
   - ✅ **Save** → บันทึกเกม (ดู Console)
   - ✅ **Main Menu** → บันทึกอัตโนมัติ + กลับหน้า Main Menu
4. ตรวจสอบ:
   - ✅ ตัวละครหยุดเคลื่อนไหว (Time.timeScale = 0)
   - ✅ กด ESC อีกครั้ง → Resume เกม

---

## 🎨 Optional: ตกแต่ง

### เพิ่ม Blur Effect:
1. เลือก PauseMenuPanel
2. เพิ่ม Component: `Image` (ถ้ายังไม่มี)
3. Color: สีดำ Alpha ~200
4. *(Advanced)* ใช้ Post-Processing Blur

### เพิ่ม Sound Effect:
1. Add Component: `Audio Source` ให้กับ PauseMenuManager
2. เล่นเสียง "เปิด/ปิด menu" ในฟังก์ชัน Pause()/Resume()

---

## ⚙️ ฟีเจอร์ที่มี:

| ฟีเจอร์ | รายละเอียด |
|---------|------------|
| **กด ESC** | Pause/Resume เกม |
| **Time.timeScale = 0** | หยุดเวลาทั้งหมด (Animation, Physics, Timer) |
| **Resume** | เล่นต่อ |
| **Settings** | เปิดหน้า Settings (ยังไม่มีฟังก์ชัน - เพิ่มภายหลัง) |
| **Save Game** | บันทึกเกมทันที |
| **Main Menu** | บันทึกอัตโนมัติ + กลับ Main Menu |

---

## ⚠️ หมายเหตุสำคัญ:

1. **PauseMenuPanel ต้องปิดไว้** (Uncheck Active) เมื่อเริ่มเกม
2. **Time.timeScale = 0** หยุดทุกอย่างที่ใช้ `Time.deltaTime`
3. ถ้าต้องการให้บาง Animation/UI ทำงานต่อขณะ Pause → ใช้ `Time.unscaledDeltaTime`
4. ต้องมี **SceneController** และ **GameManager** ติดตั้งแล้ว

---

## 🐛 Troubleshooting:

**ปัญหา 1:** กด ESC แล้วไม่เกิดอะไร
- ✅ ตรวจสอบว่า PauseMenuManager มี Script แนบอยู่
- ✅ ดู Console มี Error หรือไม่

**ปัญหา 2:** ตัวละครยังเคลื่อนไหวได้ขณะ Pause
- ✅ ตรวจสอบว่า Player Script ใช้ `Time.deltaTime` (ไม่ใช่ `Time.unscaledDeltaTime`)

**ปัญหา 3:** กดปุ่มไม่ทำงาน
- ✅ ตรวจสอบว่าได้ Drag Button ลง Inspector แล้ว
- ✅ ตรวจสอบว่า Button มี Component `Button` และ `TextMeshProUGUI`

**ปัญหา 4:** Main Menu ไม่ทำงาน
- ✅ ตรวจสอบว่า Scene "MainMenu" อยู่ใน Build Settings
- ✅ ตรวจสอบว่ามี SceneController ใน Scene

---

## 🚀 Next Steps:

เมื่อทำเสร็จแล้ว:
1. ✅ ทดสอบ Pause/Resume
2. ✅ ทดสอบกด Save ขณะ Pause
3. ✅ ทดสอบกลับ Main Menu

**ขั้นต่อไป: Game Over Screen!** 💀
