# 💀 Game Over Screen Setup Guide

## ✅ ไฟล์ที่สร้างแล้ว:
- **GameOverManager.cs** - จัดการ Game Over UI

---

## 📝 ขั้นตอนการสร้าง Game Over UI:

### **Step 1: เปิด Scene เกม**
1. เปิด `SampleScene.unity` (หรือ Scene เกมหลัก)
2. ต้องมี Canvas อยู่แล้ว

---

### **Step 2: สร้าง Game Over Panel**

#### 2.1 สร้าง Panel หลัก
1. Right-click Canvas → UI → Panel
2. ตั้งชื่อ: `GameOverPanel`
3. Properties:
   - **ปิดไว้ก่อน** (Uncheck Active)
   - Color: สีดำเกือบทึบ (RGBA: 0, 0, 0, **240**)
   - Anchor: Stretch All

#### 2.2 สร้าง "YOU DIED" Text
1. Right-click GameOverPanel → UI → Text - TextMeshPro
2. ตั้งชื่อ: `GameOverText`
3. Properties:
   - Text: `"YOU DIED"`
   - Font Size: `100`
   - Alignment: Center
   - Color: **Red** (หรือสีเลือด)
   - Position: Top center (**Y: 200**)
   - Font Style: **Bold**

#### 2.3 สร้าง Stats Text (Optional)
1. Right-click GameOverPanel → UI → Text - TextMeshPro
2. ตั้งชื่อ: `StatsText`
3. Properties:
   - Text: `"Deaths: 0\nTime: 00:00"`
   - Font Size: `32`
   - Alignment: Center
   - Color: White
   - Position: Center (**Y: 50**)

#### 2.4 สร้างปุ่ม Respawn
1. Right-click GameOverPanel → UI → Button - TextMeshPro
2. ตั้งชื่อ: `RespawnButton`
3. Properties:
   - Text: `"RESPAWN"`
   - Width: `350`, Height: `80`
   - Position: Center (**Y: -50**)
   - Font Size: `36`
   - Color: `Normal: Green, Highlighted: Yellow`

#### 2.5 สร้างปุ่ม Main Menu
1. Duplicate `RespawnButton`
2. ตั้งชื่อ: `MainMenuButton`
3. Properties:
   - Text: `"MAIN MENU"`
   - Position: Center (**Y: -150**)
   - Color: `Normal: Red, Highlighted: Yellow`

---

### **Step 3: เพิ่ม GameOverManager Script**

1. สร้าง Empty GameObject ใน Scene
2. ตั้งชื่อ: `GameOverManager`
3. Add Component → `GameOverManager` Script
4. **Drag & Drop ใน Inspector:**
   - Game Over Panel → `GameOverPanel`
   - Respawn Button → `RespawnButton`
   - Main Menu Button → `MainMenuButton`
   - Game Over Text → `GameOverText` (Optional)
   - Stats Text → `StatsText` (Optional)

---

### **Step 4: เชื่อมกับ PlayerHealth**

เปิดไฟล์ `PlayerHealth.cs` และแก้ไขฟังก์ชัน `Die()`:

```csharp
void Die()
{
    if (isDead) return;
    
    isDead = true;
    Debug.Log("💀 Player Died!");
    
    // ปิดการควบคุม
    if (playerScript != null)
    {
        playerScript.enabled = false;
    }
    
    // หยุดการเคลื่อนที่
    if (rb != null)
    {
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
    }
    
    // เล่น animation ตาย
    if (animator != null)
    {
        animator.SetBool("IsDead", true);
        animator.SetTrigger("Die");
    }
    
    // แสดง Game Over Screen
    if (GameOverManager.Instance != null)
    {
        Invoke("ShowGameOverScreen", 2f); // รอ 2 วิ ให้เห็น animation ตาย
    }
    else
    {
        // Fallback: Respawn แบบเดิม
        Invoke("RespawnAtCheckpoint", 2f);
    }
}

void ShowGameOverScreen()
{
    if (GameOverManager.Instance != null)
    {
        GameOverManager.Instance.ShowGameOver();
    }
}
```

---

## 🧪 ทดสอบ:

1. กด Play ▶️
2. **ให้ตัวละครตาย** (ลด HP ให้หมด)
3. ทดสอบ:
   - ✅ เห็น "YOU DIED" สีแดง
   - ✅ เห็นสถิติ (Deaths, Time)
   - ✅ กด **Respawn** → เกิดที่ Checkpoint พร้อม HP/Stamina เต็ม
   - ✅ กด **Main Menu** → กลับหน้าเมนูหลัก

---

## 🎨 Optional: ตกแต่ง

### เพิ่ม Fade In Effect:
1. เลือก GameOverPanel → Add Component → `CanvasGroup`
2. สร้าง Script `GameOverFade.cs`:
```csharp
public class GameOverFade : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    
    void OnEnable()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            StartCoroutine(FadeIn());
        }
    }
    
    IEnumerator FadeIn()
    {
        canvasGroup.alpha = 0f;
        float duration = 1f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        canvasGroup.alpha = 1f;
    }
}
```

### เพิ่ม Sound Effect:
- เล่นเสียง "Death" เมื่อตาย
- เล่นเสียง "UI Click" เมื่อกดปุ่ม

---

## ⚙️ ฟีเจอร์ที่มี:

| ฟีเจอร์ | รายละเอียด |
|---------|------------|
| **แสดงเมื่อตาย** | หน่วงเวลา 2 วิ ให้เห็น animation |
| **Respawn** | เกิดที่ Checkpoint ล่าสุด + HP/Stamina เต็ม |
| **Main Menu** | กลับหน้าเมนูหลัก |
| **นับจำนวนครั้งที่ตาย** | แสดงสถิติ |
| **แสดงเวลาเล่น** | นับเวลาตั้งแต่เริ่มเกม |
| **Singleton** | ใช้งานได้ทั่วทั้งเกม |

---

## ⚠️ หมายเหตุ:

1. **GameOverPanel ต้องปิดไว้** (Uncheck Active) เมื่อเริ่มเกม
2. ถ้าใช้ `Time.timeScale = 0` → ต้องใช้ `Time.unscaledDeltaTime` สำหรับ UI Animation
3. **ต้องมี GameManager** และ **SceneController** ติดตั้งแล้ว
4. ถ้าไม่มี Checkpoint → จะ Respawn ที่ตำแหน่งเริ่มต้น

---

## 🐛 Troubleshooting:

**ปัญหา 1:** กดปุ่มแล้วไม่เกิดอะไร
- ✅ ตรวจสอบว่าได้ Drag Button ลง Inspector แล้ว
- ✅ ตรวจสอบว่า GameOverPanel มี `Canvas Group` (ถ้าใช้ Fade)

**ปัญหา 2:** ตายแล้วไม่แสดง Game Over
- ✅ ตรวจสอบว่ามี `GameOverManager` ใน Scene
- ✅ ตรวจสอบว่า PlayerHealth เรียก `ShowGameOver()`

**ปัญหา 3:** Respawn แล้วยังตายอยู่
- ✅ ตรวจสอบว่า `RespawnAtCheckpoint()` reset `isDead = false`
- ✅ ตรวจสอบว่า Animator reset state

---

## 🚀 Next Steps:

เมื่อทำเสร็จแล้ว:
1. ✅ ทดสอบตาย → เห็น Game Over
2. ✅ ทดสอบ Respawn → เกิดที่ Checkpoint
3. ✅ ทดสอบ Main Menu → กลับเมนูหลัก

**ขั้นต่อไป: Audio System!** 🔊
