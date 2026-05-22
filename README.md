# Frosty TTF Font Import/Export Plugin 🇹🇭

**Frosty TTF Font Import/Export Plugin** เป็นปลั๊กอินส่วนขยายสำหรับ **Frosty Editor** (สำหรับม็อดเกมค่าย EA เช่น Mass Effect: Andromeda, Dragon Age: Inquisition, FIFA, Star Wars Battlefront) ที่พัฒนามาเพื่อช่วยเหลือชาวม็อดเดอร์ในการ **Import (นำเข้า)** และ **Export (ส่งออก)** ไฟล์ฟอนต์ `.ttf` ได้โดยตรงผ่านหน้าต่างจัดการ Asset 

ปลั๊กอินตัวนี้ถูกสร้างขึ้นมาเพื่ออุดช่องโหว่ของโปรแกรม Frosty Editor ต้นฉบับ ซึ่งปกติแล้วจะไม่เปิดโอกาสให้ม็อดเดอร์แก้ไขหรือเปลี่ยนไฟล์ฟอนต์ต้นฉบับได้ง่ายๆ ทำให้การทำม็อดแปลภาษาไทย (หรือภาษาอื่นๆ ที่ต้องการฟอนต์เฉพาะ) เป็นเรื่องยาก 

ด้วยปลั๊กอินนี้ คุณจะสามารถดึงไฟล์ฟอนต์ออกจากเกม และยัดไฟล์ฟอนต์ภาษาไทยของคุณกลับเข้าไปในเกมได้อย่างง่ายดาย!

---

## 🛠️ โปรแกรมหลักที่จำเป็นต้องใช้ (Requirements)
1. **[Frosty Editor](https://frostytoolsuite.com/)** (แนะนำเวอร์ชันล่าสุด หรือเวอร์ชัน 1.0.6.3 ขึ้นไป) - เป็นเครื่องมือหลักในการเปิดและแก้ไขไฟล์เกมของค่าย EA (Frostbite Engine)
2. **ตัวเกมค่าย EA ที่ใช้ Frostbite Engine** เช่น Mass Effect: Andromeda, Dragon Age, FIFA

## ✨ ฟีเจอร์หลัก (Features)
- **Export TTF:** คลิกขวาที่ไฟล์ `UITtfFontFamilyAsset` ใน Frosty Editor แล้วเลือกเมนู **Export to TTF** เพื่อดึงฟอนต์ที่ซ่อนอยู่ในเกมออกมาเป็นไฟล์ `.ttf`
- **Import TTF:** คลิกขวาที่ไฟล์ `UITtfFontFamilyAsset` เดิม แล้วเลือกเมนู **Import from TTF** เพื่อนำไฟล์ฟอนต์ที่คุณดัดแปลง (เช่น ฟอนต์ภาษาไทย) ใส่กลับเข้าไปทับของเดิม

## 🚀 วิธีติดตั้งปลั๊กอิน (Installation)
1. ดาวน์โหลดไฟล์ `TtfFontPlugin.dll` จากหน้า Releases (หรือนำ Source Code ไปคอมไพล์เอง)
2. นำไฟล์ `TtfFontPlugin.dll` ไปวางไว้ในโฟลเดอร์ `Plugins` ที่อยู่ในไดเรกทอรีเดียวกันกับโปรแกรม `FrostyEditor.exe`
3. เปิดโปรแกรม Frosty Editor ขึ้นมา ปลั๊กอินจะถูกโหลดโดยอัตโนมัติ

## 🎮 วิธีใช้งาน (How to Use)
1. เปิด Frosty Editor และโหลดโปรเจกต์เกมของคุณ
2. ค้นหาไฟล์ Asset ประเภทฟอนต์ (มักจะอยู่ในโฟลเดอร์ `UI` หรือใช้ช่อง Search พิมพ์หาคำว่า `font`)
3. มองหาไฟล์ที่มีนามสกุล/ประเภทเป็น `UITtfFontFamilyAsset`
4. **คลิกขวา** ที่ไฟล์นั้น คุณจะเห็นเมนูใหม่เพิ่มขึ้นมา 2 อัน คือ:
   - `Export to TTF...`
   - `Import from TTF...`
5. จัดการเปลี่ยนฟอนต์ตามใจชอบ แล้วกด Save Project และ Launch เกมเพื่อดูผลลัพธ์ได้เลย!

---
*Created for the Modding Community. Special thanks to the Frosty Tool Suite developers.*
