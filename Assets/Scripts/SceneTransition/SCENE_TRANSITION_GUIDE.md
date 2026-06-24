# 🚪 Scene Transition System - คู่มือการใช้งาน

## ✅ ไฟล์ที่สร้างแล้ว:
1. **Portal.cs** - Script สำหรับเปลี่ยน Scene (ประตู/พอร์ทัล)
2. **SpawnPoint.cs** - จุดเกิดของ Player ใน Scene ใหม่

---

## 📝 ขั้นตอนการตั้งค่า:

### **Part 1: สร้าง Scene ใหม่**

#### 1.1 สร้าง Scene
1. File → New Scene → Basic (Built-In)
2. Save Scene: `Assets/Scenes/Level_2.unity` (ชื่ออะไรก็ได้)

#### 1.2 เพิ่ม Scene ลง Build Settings
1. File → Build Settings
2. กด **Add Open Scenes** (ขณะเปิด Level_2)
3. ตรวจสอบว่ามี:
   ```
   ☑ Scenes/MainMenu       Index: 0
   ☑ Scenes/SampleScene    Index: 1
   ☑ Scenes/Level_2        Index: 2  ← ใหม่!
   ```

---

### **Part 2: สร้าง Portal ใน Scene เดิม (SampleScene)**

#### 2.1 สร้าง Portal Object
1. เปิด **SampleScene.unity**
2. Right-click Hierarchy → Create Empty
3. ตั้งชื่อ: `Portal_ToLevel2`
4. Position: วางไว้ตำแหน่งที่ต้องการ (เช่น ปลายด่าน)

#### 2.2 เพิ่ม Component
1. Add Component → **Sprite Renderer**
   - Sprite: เลือก Sprite ประตู/พอร์ทัล (หรือใช้ Square ชั่วคราว)
   - Color: สีฟ้าหรือสีม่วง
   
2. Add Component → **Box Collider 2D**
   - Is Trigger: ✅ **เปิด**
   - Size: ปรับให้พอดีกับ Sprite (เช่น 2x3)

3. Add Component → **Portal** Script

#### 2.3 ตั้งค่า Portal
ใน Inspector → Portal (Script):
- **Target Scene Name:** `Level_2` (ชื่อ Scene ปลายทาง)
- **Spawn Point Name:** `SpawnPoint_1` (ชื่อจุดเกิดใน Scene ใหม่)
- **Interact Key:** `E`
- **Require Key:** ❌ (ถ้าต้องการให้มีกุญแจก่อนเข้า ให้เปิด)
- **Show Prompt:** ✅
- **Prompt Text:** `"Press [E] to Enter"`
- **Auto Save Before Transition:** ✅ (บันทึกอัตโนมัติก่อนเปลี่ยน Scene)

---

### **Part 3: สร้าง Spawn Point ใน Scene ใหม่ (Level_2)**

#### 3.1 สร้าง Spawn Point
1. เปิด **Level_2.unity**
2. Right-click Hierarchy → Create Empty
3. ตั้งชื่อ: `SpawnPoint_1`
4. Position: วางไว้ตำแหน่งที่ต้องการให้ Player เกิด (เช่น ทางเข้าด่าน)

#### 3.2 เพิ่ม Component
1. Add Component → **SpawnPoint** Script

#### 3.3 ตั้งค่า SpawnPoint
ใน Inspector → SpawnPoint (Script):
- **Spawn Point Name:** `SpawnPoint_1` (ต้องตรงกับที่ตั้งใน Portal!)
- **Is Default Spawn:** ✅ (ถ้าเป็นจุดเกิดเริ่มต้นของ Scene นี้)

---

### **Part 4: เพิ่ม GameManager และ SceneController ใน Scene ใหม่**

⚠️ **สำคัญ:** ทุก Scene ต้องมี GameManager!

#### วิธีที่ 1: ใช้ DontDestroyOnLoad (แนะนำ)
- ไม่ต้องทำอะไร! GameManager และ SceneController จะอยู่ต่อจาก Scene เดิม

#### วิธีที่ 2: สร้างใหม่ในทุก Scene
1. สร้าง Empty GameObject → ตั้งชื่อ `GameManager`
2. Add Component → **GameManager** Script
3. สร้าง Empty GameObject → ตั้งชื่อ `SceneController`
4. Add Component → **SceneController** Script

---

## 🧪 ทดสอบ:

### Test Case 1: เปลี่ยน Scene ไป Level_2
1. เล่นเกม (SampleScene)
2. เดินไปที่ Portal
3. ✅ เห็นข้อความ "Press [E] to Enter"
4. กด **E**
5. ✅ Scene เปลี่ยนเป็น Level_2
6. ✅ Player เกิดที่ SpawnPoint_1
7. ✅ HP/Stamina/Inventory ยังเหมือนเดิม (ถ้าเปิด Auto Save)

### Test Case 2: กลับ Scene เดิม
1. สร้าง Portal ใน Level_2 ที่ชี้กลับไป SampleScene
2. ตั้งค่า **Target Scene Name:** `SampleScene`
3. สร้าง SpawnPoint ใน SampleScene (ถ้ายังไม่มี)
4. ทดสอบเดินผ่านไป-กลับ

---

## 🎨 ตัวอย่างการใช้งาน:

### Portal ที่ต้องมีกุญแจ (Locked Portal):
```
Portal Settings:
- Require Key: ✅
- Required Key Name: "Golden Key"
```
→ Player ต้องมี Item ชื่อ "Golden Key" ใน Inventory ก่อนเข้าได้

### Portal หลายทางออก:
สร้าง Portal หลายตัวในฉากเดียวกัน:
- `Portal_ToLevel2` → ไป Level_2
- `Portal_ToLevel3` → ไป Level_3
- `Portal_BackToMainHub` → กลับ Hub

### SpawnPoint หลายจุด:
ใน Level ใหญ่มีหลายจุดเกิด:
- `SpawnPoint_North` (จาก Portal ทางเหนือ)
- `SpawnPoint_South` (จาก Portal ทางใต้)
- `SpawnPoint_Default` (จุดเริ่มต้น)

---

## ⚙️ ฟีเจอร์ที่มี:

| ฟีเจอร์ | รายละเอียด |
|---------|------------|
| **Auto Save** | บันทึกอัตโนมัติก่อนเปลี่ยน Scene |
| **Spawn Point** | กำหนดจุดเกิดได้ |
| **Locked Portal** | ต้องมีกุญแจ/Item ก่อนเข้า |
| **UI Prompt** | แสดงข้อความเมื่อเข้าใกล้ |
| **Visual Feedback** | เปลี่ยนสีเมื่อเข้าใกล้ |
| **Portal Effect** | แสดง Effect (Optional) |

---

## 🎯 ขั้นสูง:

### เพิ่ม Loading Screen:
แก้ไข `SceneController.cs`:
```csharp
public bool showLoadingScreen = true; // เปลี่ยนเป็น true
```
→ จะมี Loading bar ตอนโหลด Scene

### เพิ่ม Fade Effect:
สร้าง Script `SceneFade.cs` (ทำภายหลัง)

### บันทึกตำแหน่งที่มาจาก Scene ไหน:
เพิ่มใน Portal.cs:
```csharp
PlayerPrefs.SetString("LastScene", SceneManager.GetActiveScene().name);
```

---

## ⚠️ หมายเหตุสำคัญ:

1. **ชื่อ Scene ต้องตรงกับใน Build Settings!**
2. **Spawn Point Name ต้องตรงกับที่ตั้งใน Portal!**
3. **Portal ต้องมี Collider 2D + Is Trigger = true**
4. **Player ต้องมี Tag "Player"**
5. **ทุก Scene ควรมี GameManager** (หรือใช้ DontDestroyOnLoad)

---

## 🐛 Troubleshooting:

**ปัญหา 1:** กด E แล้วไม่เปลี่ยน Scene
- ✅ ตรวจสอบว่า Scene อยู่ใน Build Settings
- ✅ ตรวจสอบชื่อ Scene ถูกต้อง
- ✅ ตรวจสอบ Console มี Error หรือไม่

**ปัญหา 2:** เปลี่ยน Scene แล้ว Player ไม่เกิด
- ✅ ตรวจสอบว่ามี Player ใน Scene ใหม่
- ✅ ตรวจสอบว่า SpawnPoint Name ตรงกับ Portal
- ✅ ตรวจสอบว่า SpawnPoint มี Script แนบ

**ปัญหา 3:** เปลี่ยน Scene แล้ว HP/Stamina หาย
- ✅ เปิด Auto Save ใน Portal
- ✅ ตรวจสอบว่ามี GameManager ใน Scene ใหม่

**ปัญหา 4:** Locked Portal แต่มีกุญแจแล้วยังไม่เปิด
- ✅ ตรวจสอบว่า Item Name ตรงกับ Required Key Name
- ✅ ตรวจสอบว่า Item อยู่ใน Inventory

---

## 🚀 Next Steps:

หลังจากตั้งค่าเสร็จแล้ว:
1. ✅ ทดสอบเปลี่ยน Scene ไป-กลับ
2. ✅ ทดสอบ Auto Save
3. ✅ ทดสอบ Spawn Point หลายจุด
4. ✅ ทดสอบ Locked Portal

**พร้อมสร้าง Level ใหม่ๆ ได้เลย!** 🎮
