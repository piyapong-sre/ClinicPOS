# AI Prompts - ClinicPOS Project

รวมคำสั่ง AI Prompts ที่ใช้ในการสร้างโปรเจคนี้

---

## 1. Backend Foundation

### Prompt 1.1 - Initial Setup
```
Minimum requirements:
- REST API with request validation and consistent error responses
- Persistence in PostgreSQL (migrations required)
- Tenant-safe filtering on all reads/writes
```

---

## 2. Patient Management

### Prompt 2.1 - Create Patient API
```
สร้าง api สำหรับ create patient
- PhoneNumber ต้อง unique ภายใน Tenant เดียวกัน
- ถ้า duplicate ให้ return error message ที่ปลอดภัย
- เพิ่ม PrimaryBranchId
```

---

## 3. Frontend (Next.js)

### Prompt 3.1 - Patient UI
```
สร้าง ui ของ next
- Create Patient form
- List Patients (paginated table)
- Filter by Branch
```

---

## 4. Authorization & User Management

### Prompt 4.1 - Full Auth System
```
Authorization & user management:

B1: Roles (3 บทบาท)
- Admin - สิทธิ์เต็ม
- User - สร้าง/แก้ไข แต่ลบไม่ได้
- Viewer - ดูอย่างเดียว

B2: Permissions
- patients: view, create
- appointments: view, create

B3: User Management API
- Create User
- Assign Role
- Associate Tenant/Branches

B4: Seeder
- สร้าง demo data: 1 Tenant, 2 Branches
- สร้าง Users สำหรับแต่ละ Role

Note: Viewer ต้องไม่สามารถ create patient ได้
```

---

## 5. Bug Fixes

### Prompt 5.1 - Npgsql Retry Strategy Fix
```
Fix the InvalidOperationException: 'NpgsqlRetryingExecutionStrategy does not support user-initiated transactions'. 
Wrap the seeding logic inside '_context.Database.CreateExecutionStrategy().ExecuteAsync' so it can handle retries and transactions correctly.
```

---

## 6. DevOps

### Prompt 6.1 - Git Ignore
```
create git ignore for .net api
```

---

## 7. Frontend Authentication

### Prompt 7.1 - Login Page with JWT
```
เพิ่มหน้าเว็บสำหรับ login Authorization ด้วย jwt
```
---

## 8. More Bug Fixes

### Prompt 8.1 - Soft Delete & Unique Constraint Fix
```
The INSERT fails, likely due to a Unique Constraint on PhoneNumber. Please refactor the code to check if a patient already exists using .IgnoreQueryFilters() (to include soft-deleted records). If they exist and are deleted, restore them; otherwise, prevent duplicate insertion.
```

### Prompt 8.2 - PostgreSQL DateTime UTC Fix
```
แก้ไข error: Cannot write DateTime with Kind=Unspecified to PostgreSQL type 'timestamp with time zone', only UTC is supported.
```

---

## 9. Unit Testing

### Prompt 9.1 - API Controller Unit Tests
```
create unit test cover code API Branches, Patients, Tenants, User
```

---