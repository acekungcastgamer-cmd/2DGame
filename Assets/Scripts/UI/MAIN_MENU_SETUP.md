# 🎮 Main Menu Setup Guide

## ✅ ไฟล์ที่สร้างแล้ว:
1. **MainMenuManager.cs** - จัดการหน้า Main Menu
2. **SceneController.cs** - จัดการการเปลี่ยน Scene

---

## 📝 ขั้นตอนการสร้าง Main Menu Scene:

### **Step 1: สร้าง Scene ใหม่**
1. File → New Scene → Basic (Built-In)
2. Save Scene: `Assets/Scenes/MainMenu.unity`

---

### **Step 2: สร้าง Canvas**
1. Right-click Hierarchy → UI → Canvas
2. Canvas Settings:
   - Render Mode: `Screen Space - Overlay`
   - Canvas Scaler → UI Scale Mode: `Scale With Screen Size`
   - Reference Resolution: `1920 x 1080`

---

### **Step 3: สร้าง Main Menu Panel**

#### 3.1 สร้าง Panel หลัก
1. Right-click Canvas → UI → Panel (ชื่อ: `MainMenuPanel`)
2. Color: สีดำโปร่งใส (Alpha: 150-200)

#### 3.2 สร้าง Title Text
1. Right-click MainMenuPanel → UI → Text - TextMeshPro
2. ตั้งชื่อ: `TitleText`
3. Properties:
   - Text: `"PROJECT END GAME"` (หรือชื่อเกมของคุณ)
   - Font Size: `80`
   - Alignment: Center
   - Color: White
   - Position: Top center (Y: 300)

#### 3.3 สร้างปุ่ม New Game
1. Right-click MainMenuPanel → UI → Button - TextMeshPro
2. ตั้งชื่อ: `NewGameButton`
3. Properties:
   - Text: `"NEW GAME"`
   - Width: `400`, Height: `80`
   - Position: Center (Y: 100)
   - Font Size: `36`
   - Color: `Normal: White, Highlighted: Yellow, Pressed: Green`

#### 3.4 สร้างปุ่ม Continue
1. Duplicate `NewGameButton` (Ctrl+D)
2. ตั้งชื่อ: `ContinueButton`
3. Properties:
   - Text: `"CONTINUE"`
   - Position: Center (Y: 0)

#### 3.5 สร้างปุ่ม Settings
1. Duplicate `ContinueButton`
2. ตั้งชื่อ: `SettingsButton`
3. Properties:
   - Text: `"SETTINGS"`
   - Position: Center (Y: -100)

#### 3.6 สร้างปุ่ม Quit
1. Duplicate `SettingsButton`
2. ตั้งชื่อ: `QuitButton`
3. Properties:
   - Text: `"QUIT"`
   - Position: Center (Y: -200)
   - Color: `Normal: Red, Highlighted: Yellow`

---

### **Step 4: สร้าง Settings Panel**

1. Right-click Canvas → UI → Panel (ชื่อ: `SettingsPanel`)
2. **ปิดไว้ก่อน** (Uncheck Active)
3. Color: สีดำโปร่งใน (Alpha: 200)

#### 4.1 สร้าง Settings Title
1. Right-click SettingsPanel → UI → Text - TextMeshPro
2. Text: `"SETTINGS"`
3. Font Size: `60`, Position: Top center (Y: 300)

#### 4.2 สร้างปุ่ม Back
1. Right-click SettingsPanel → UI → Button - TextMeshPro
2. ตั้งชื่อ: `BackButton`
3. Properties:
   - Text: `"BACK"`
   - Width: `300`, Height: `70`
   - Position: Bottom (Y: -300)

---

### **Step 5: เพิ่ม MainMenuManager Script**

1. สร้าง Empty GameObject ในฉาก
2. ตั้งชื่อ: `MainMenuManager`
3. Add Component → `MainMenuManager` Script
4. Drag & Drop ใน Inspector:
   - Main Menu Panel → `MainMenuPanel`
   - Settings Panel → `SettingsPanel`
   - New Game Button → `NewGameButton`
   - Continue Button → `ContinueButton`
   - Settings Button → `SettingsButton`
   - Quit Button → `QuitButton`
   - Back Button → `BackButton`
5. ตั้งชื่อ Scene เกม:
   - Game Scene Name: `"SampleScene"` (หรือชื่อ Scene เกมของคุณ)

---

### **Step 6: เพิ่ม SceneController**

1. สร้าง Empty GameObject ในฉาก MainMenu
2. ตั้งชื่อ: `SceneController`
3. Add Component → `SceneController` Script
4. (Optional) ตั้งค่า Loading:
   - Show Loading Screen: `false` (ใช้ภายหลัง)
   - Minimum Load Time: `0.5`
 
---

### **Step 7: เพิ่ม Scene ลง Build Settings**

1. File → Build Settings
2. กดปุ่ม `Add Open Scenes` (ขณะที่เปิด MainMenu.unity)
3. เปิด Scene เกม (`SampleScene.unity`)
4. กดปุ่ม `Add Open Scenes` อีกครั้ง
5. **ลำดับ Scene:**
   - **Index 0:** `MainMenu` ⭐ (ต้องอยู่อันดับแรก!)
   - **Index 1:** `SampleScene`

---

## 🧪 ทดสอบ:

1. เปิด Scene `MainMenu`
2. กด Play ▶️
3. ทดสอบปุ่ม:
   - ✅ **New Game** → โหลด Scene เกม
   - ✅ **Continue** → สีเทา (ถ้ายังไม่มี Save) หรือ โหลด Scene พร้อม Save
   - ✅ **Settings** → เปิด Settings Panel
   - ✅ **Back** (ใน Settings) → กลับ Main Menu
   - ✅ **Quit** → ปิดเกม (ใน Build) หรือหยุด Play Mode (ใน Editor)

---

## 🎨 Optional: ตกแต่ง UI

### เพิ่ม Background Image:
1. Right-click Canvas → UI → Image (ชื่อ: `Background`)
2. Move to Top (ลาก ไปอยู่บนสุดใน Hierarchy)
3. Anchor: Stretch ทั้ง 4 ด้าน
4. เพิ่มรูปภาพ Background (ลาก Sprite ลงช่อง `Source Image`)

### เพิ่ม Button Effects:
1. เลือก Button → Add Component → `Shadow`
2. Effect Distance: `X: 3, Y: -3`

---

## ⚠️ หมายเหตุสำคัญ:

1. **MainMenu Scene ต้องอยู่ Index 0** ใน Build Settings!
2. ชื่อ Scene ใน `gameSceneName` ต้องตรงกับชื่อจริง
3. ถ้าปุ่ม Continue ไม่ทำงาน → ตรวจสอบว่ามี `SaveSystem.cs` แล้ว
4. SceneController เป็น Singleton → จะไม่ถูกทำลายเมื่อเปลี่ยน Scene

---

## 🚀 Next Steps:

เมื่อทำเสร็จแล้ว:
1. ✅ ทดสอบปุ่มทุกปุ่ม
2. ✅ ทดสอบกด New Game → เล่นเกม → ตาย → Main Menu
3. ✅ ทดสอบ Save → กลับ Main Menu → Continue

**พร้อมทำขั้นต่อไป: Pause Menu!** 🎯
