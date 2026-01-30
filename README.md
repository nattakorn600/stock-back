# Stock Management System

ระบบจัดการสินค้าและสต็อก (Stock Management System)  
พัฒนาในรูปแบบ **Back-end API** เชื่อมต่อกับ **Database** สำหรับจัดเก็บข้อมูลสินค้าและจำนวนคงเหลือ

---

## 📌 Features
- จัดการข้อมูลสินค้า (Products)
- จัดการข้อมูลสต็อกสินค้า (Stock)
- รองรับการเพิ่ม / แก้ไข / ลบ / ดึงข้อมูล (CRUD)
- แยกโครงสร้าง Back-end และ Database ชัดเจน
- รองรับการเชื่อมต่อกับ Front-end (เช่น React / Next.js)

---

## 🧱 Back-end Architecture
Back-end ถูกออกแบบเป็น API สำหรับให้ Front-end เรียกใช้งาน

![Back-end](https://github.com/user-attachments/assets/f3df04f5-0e07-4498-bb59-076567c49ad2)

**Technology Stack**
- .NET Core Web API
- RESTful API
- Entity Framework Core
- JSON Response

---

## 🗄️ Database Design
โครงสร้างฐานข้อมูลถูกออกแบบให้แยกระหว่างข้อมูลสินค้าและสต็อกอย่างชัดเจน

### 📦 Products Table
ใช้สำหรับเก็บข้อมูลสินค้า

![Products Table](https://github.com/user-attachments/assets/6bba44c0-32ed-4e32-a0c1-cb3a2735b559)

**Fields**
- `Product_Id` (Primary Key)
- `Product_Name`
- `Unit_Price`

---

### 📊 Stock Table
ใช้สำหรับเก็บจำนวนสินค้าคงเหลือ

![Stock Table](https://github.com/user-attachments/assets/f54aacb1-890f-4253-9500-0c0e3402eeee)

**Fields**
- `Stock_Id` (Primary Key)
- `Product_Id` (Foreign Key)
- `Amount`

---

## 🔗 Relationship
- 1 Product สามารถมีข้อมูล Stock ได้
- Stock เชื่อมกับ Product ผ่าน `Product_Id`

---

## 🚀 API Example
ตัวอย่าง Endpoint พื้นฐาน

- `GET /api/products`
- `POST /api/products`
- `PUT /api/products/{id}`
- `DELETE /api/products/{id}`

- `GET /api/stock`
- `POST /api/stock`
- `PUT /api/stock/{id}`
- `DELETE /api/stock/{id}`

---
