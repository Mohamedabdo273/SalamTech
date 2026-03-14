# 🔗 Zoho CRM Webhook Integration - دليل الإعداد

## 📋 نظرة عامة

تم إنشاء Webhook endpoint بسيط وفعال لمزامنة بيانات الأطباء من Zoho CRM إلى قاعدة البيانات المحلية تلقائيًا.

---

## 🎯 السيناريو الكامل

1. **حد يعمل Create/Update لدكتور في Zoho CRM**
2. **Zoho ينادي على Webhook عندك تلقائيًا**
3. **Endpoint يستقبل الطلب**
4. **يحدد الدكتور المقصود** (بالـ ZohoId أو Mobile)
5. **يجلب الداتا الكاملة من Zoho API** (مش من الـ Webhook payload)
6. **يعمل Upsert** (Create أو Update)
7. **يرجع 200 OK بسرعة**

---

## 🛠️ الـ Endpoint

### **URL**
```
POST /api/v1/ZohoCrm/webhook/doctor
```

### **مثال Request من Zoho**
```json
{
  "id": "589000000123456",
  "mobile": "01001234567"
}
```

أو:

```json
{
  "zoho_id": "589000000123456",
  "phone": "01001234567",
  "action": "create"
}
```

### **Response**
```json
{
  "success": true,
  "message": "Webhook received"
}
```

---

## 🔧 إعداد Webhook في Zoho CRM

### الخطوات:

1. **ادخل على Zoho CRM → Settings → Automation → Actions → Webhooks**

2. **اضغط "New Webhook"**

3. **املأ البيانات التالية:**
   - **Name:** `Doctor Sync to SalamTech`
   - **URL to Notify:** `https://your-domain.com/api/v1/ZohoCrm/webhook/doctor`
   - **Method:** `POST`
   - **Module:** `Contacts` (أو المودل اللي بتستخدمه للأطباء)

4. **في الـ Payload، اختار Custom Parameters:**
   ```
   id=${Contacts.id}
   mobile=${Contacts.Mobile}
   ```

5. **Trigger:** اختار:
   - ✅ `On Create`
   - ✅ `On Update`
   - ❌ `On Delete` (اختياري حسب احتياجك)

6. **اضغط Save**

---

## ✅ ميزات الـ Implementation

### 1️⃣ **تحديد الدكتور (Smart Identification)**
```csharp
// الأولوية:
1. ZohoId (الأفضل والأدق)
2. Mobile/Phone (كـ fallback)
3. Email (كـ fallback ثانوي)
```

### 2️⃣ **جلب الداتا الكاملة**
- **لا يعتمد** على الـ payload اللي جاي من Webhook
- يروح يجيب الداتا الكاملة من Zoho API
- يضمن عدم فقدان أي حقول (خصوصًا multi-select)

### 3️⃣ **Upsert (ليس Insert فقط)**
```csharp
if (doctor exists)
    → Update
else
    → Create new
```

### 4️⃣ **Fire and Forget (استجابة سريعة)**
- يرجع `200 OK` فورًا
- يشتغل في الـ background
- Zoho مش هيستنى شغل تقيل

### 5️⃣ **تحميل المرفقات**
- Profile Image
- Medical License Photos
- National ID Photos
- Syndicate ID Photo
- Form & Approval Documents

---

## 📊 Log Messages

سيتم تسجيل الأحداث التالية:

```
✅ Received Zoho webhook for doctor. ZohoId: xxx, Mobile: xxx
✅ Fetching doctor from Zoho with ID: xxx
✅ Successfully retrieved doctor from Zoho: xxx
✅ Creating new doctor from Zoho. ZohoId: xxx
✅ Updating existing doctor from Zoho. DoctorId: xxx, ZohoId: xxx
✅ Successfully upserted doctor from Zoho. DoctorId: xxx, ZohoId: xxx
⚠️ Webhook received without ZohoId or Mobile - cannot identify doctor
❌ Error processing webhook in background. ZohoId: xxx
```

---

## 🧪 اختبار الـ Webhook

### **1. اختبار يدوي (Postman/Curl)**

```bash
curl -X POST https://your-domain.com/api/v1/ZohoCrm/webhook/doctor \
  -H "Content-Type: application/json" \
  -d '{
    "id": "589000000123456",
    "mobile": "01001234567"
  }'
```

### **2. اختبار من Zoho**
- في صفحة الـ Webhook في Zoho، اضغط **"Test Webhook"**
- اختار أي Contact (دكتور)
- اضغط **Send**
- تحقق من الـ Logs

---

## 🔒 Security Best Practices

### **للـ Production:**

1. **إضافة Authentication:**
   ```csharp
   // مثال: Header Token
   if (Request.Headers["X-Zoho-Webhook-Token"] != expectedToken)
       return Unauthorized();
   ```

2. **إضافة IP Whitelist:**
   ```csharp
   // السماح فقط لـ IPs الخاصة بـ Zoho
   var allowedIps = new[] { "52.16.114.21", "13.232.244.134" };
   if (!allowedIps.Contains(remoteIp))
       return Forbid();
   ```

3. **استخدام Background Job Queue:**
   ```csharp
   // بدلاً من Task.Run، استخدم Hangfire أو Azure Queue
   _backgroundJobClient.Enqueue(() => 
       _zohoCrmService.UpsertDoctorFromZohoAsync(zohoId, mobile));
   ```

---

## 🐛 Troubleshooting

### **المشكلة: Webhook مش بيشتغل**
✅ تأكد إن الـ URL صحيح ومتاح من الإنترنت  
✅ تأكد إن الـ Endpoint مش محتاج Authentication  
✅ شوف الـ Logs في Zoho (Webhook History)

### **المشكلة: الدكتور مش بيتعمل Create**
✅ تأكد إن الـ ZohoId أو Mobile موجود في الـ payload  
✅ شوف الـ Application Logs عندك  
✅ تأكد من صلاحيات Zoho API Token

### **المشكلة: الصور مش بتتحمل**
✅ تأكد من permissions على الـ folder  
✅ تأكد من وجود `wwwroot/Images/Doctor/Profile`  
✅ شوف الـ Logs لأي exceptions

---

## 📁 الملفات المُعدّلة

### **1. Controller**
- `SalamTech.API/Controllers/ZohoCrmController.cs`
  - ✅ إضافة `DoctorWebhook` endpoint

### **2. Service Interface**
- `SalamTech.BLL/Interfaces/IZohoCrmService.cs`
  - ✅ إضافة `GetDoctorFromZohoByIdAsync`
  - ✅ إضافة `UpsertDoctorFromZohoAsync`

### **3. Service Implementation**
- `SalamTech.BLL/Services/ZohoCrmService.cs`
  - ✅ تنفيذ `GetDoctorFromZohoByIdAsync`
  - ✅ تنفيذ `UpsertDoctorFromZohoAsync`

### **4. DTO**
- `SalamTech.DTO/ZohoCRM/ZohoWebhookDto.cs` (جديد)
  - ✅ DTO بسيط لاستقبال Webhook payload

---

## 📞 دعم

لو في أي مشكلة أو استفسار، راجع:
- Application Logs: `/logs/`
- Zoho Webhook History
- API Documentation: `/swagger`

---

✅ **تم بنجاح!** الـ Webhook جاهز للاستخدام.
