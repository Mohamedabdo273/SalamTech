# Health Entity Webhook API Documentation

## Overview
تم إنشاء Webhook APIs جديدة لمزامنة Health Entities (العيادات والمستشفيات) مع Zoho Products module.

## Endpoints

### 1. Create Health Entity (OnHealthEntityCreated)
يتم استدعاء هذا الـ endpoint عند إنشاء health entity جديدة.

**URL:** `POST /api/doctorwebhook/OnHealthEntityCreated`

**Query Parameters:**
- `healthEntityId` (int, required): ID الخاص بالـ Health Entity

**Request Example:**
```http
POST /api/doctorwebhook/OnHealthEntityCreated?healthEntityId=123
Content-Type: application/json
```

**Success Response (200 OK):**
```json
{
  "success": true,
  "message": "Health entity successfully synced to Zoho Products",
  "healthEntityId": 123,
  "timestamp": "2026-01-28T10:30:00Z"
}
```

**Error Responses:**

**400 Bad Request** - Invalid ID:
```json
{
  "error": "Invalid health entity ID",
  "healthEntityId": 0
}
```

**500 Internal Server Error** - Sync Failed:
```json
{
  "success": false,
  "message": "Failed to sync health entity to Zoho Products",
  "healthEntityId": 123
}
```

---

### 2. Edit Health Entity (OnHealthEntityEdit)
يتم استدعاء هذا الـ endpoint عند تعديل health entity موجودة.

**URL:** `POST /api/doctorwebhook/OnHealthEntityEdit`

**Query Parameters:**
- `healthEntityId` (int, required): ID الخاص بالـ Health Entity

**Request Example:**
```http
POST /api/doctorwebhook/OnHealthEntityEdit?healthEntityId=123
Content-Type: application/json
```

**Success Response (200 OK):**
```json
{
  "success": true,
  "message": "Health entity successfully updated in Zoho Products",
  "healthEntityId": 123,
  "timestamp": "2026-01-28T10:30:00Z"
}
```

**Features:**
- ✅ True Upsert: يبحث عن الـ record الموجود في Zoho باستخدام `ZohoRecordId` أو `Code`
- ✅ إذا وُجد: يقوم بعمل **UPDATE**
- ✅ إذا لم يُوجد: يقوم بعمل **CREATE**

---

## Implementation Details

### Data Mapping
يتم mapping الـ Health Entity fields كالتالي:

| Local Field | Zoho Field | Notes |
|------------|-----------|-------|
| Code | Product_Code | GUID converted to string |
| Name | Product_Name | English name |
| NameAr | HealthEntity_Name_Arabic | Arabic name |
| Email | Email | Validated email |
| HealthEntityPhones[0].Phone | Phone | Primary phone |
| HealthEntityPhones[1].Phone | Phone_2 | Secondary phone |
| HealthEntityPhones[2].Phone | Phone_3 | Third phone |
| City.Name | City | City name |
| Area.Name | Area | Area name |
| SubArea.NameEn | SubArea | Sub-area name |
| Address | Address | Full address |
| Logo | Record_Image | Logo/Image URL |
| HealthEntityServices | Service | Comma-separated list |
| HealthEntityFeatures | Features | Comma-separated list |
| HealthEntityDoctors[0] | Doctor | Related doctor (Zoho lookup) |
| Inactive | Product_Active | Inverted (Active = !Inactive) |
| ZohoRecordId | id | Used for updates |

### Batch Processing
- يتم معالجة الـ records في batches (100 records per batch)
- تأخير 3 ثواني بين كل batch لتجنب rate limiting
- في حالة rate limit error: تأخير 60 ثانية

### Related Data Included
يتم جلب كل البيانات المرتبطة:
- ✅ Area, City, SubArea
- ✅ HealthEntityPhones
- ✅ HealthEntityDoctors → Doctor
- ✅ HealthEntityServices → ClinicService
- ✅ HealthEntityFeatures → Feature

---

## Testing Examples

### Using cURL

**Create Health Entity:**
```bash
curl -X POST "https://your-domain.com/api/doctorwebhook/OnHealthEntityCreated?healthEntityId=123" \
  -H "Content-Type: application/json"
```

**Edit Health Entity:**
```bash
curl -X POST "https://your-domain.com/api/doctorwebhook/OnHealthEntityEdit?healthEntityId=123" \
  -H "Content-Type: application/json"
```

### Using Postman
1. Method: `POST`
2. URL: `https://your-domain.com/api/doctorwebhook/OnHealthEntityCreated`
3. Params: 
   - Key: `healthEntityId`
   - Value: `123`
4. Send

---

## Error Handling

### Common Errors

**1. Health Entity Not Found:**
- Logs: `❌ HealthEntity with ID {HealthEntityId} not found`
- Response: 500 with `Failed to sync health entity`

**2. Rate Limiting:**
- يتم التعامل تلقائياً مع rate limiting
- تأخير 60 ثانية ثم retry

**3. Invalid Data:**
- يتم validation على:
  - Email format
  - Phone numbers
  - Required fields

---

## Integration with Existing System

### C# Integration Example
```csharp
// في الكود الخاص بك بعد إنشاء Health Entity
var healthEntity = new HealthEntity 
{
    Name = "Cairo Clinic",
    // ... other fields
};

await _healthEntityRepository.AddAsync(healthEntity);
await _unitOfWork.SaveChangesAsync();

// استدعاء الـ webhook
await _doctorWebhookService.OnHealthEntityCreatedAsync(healthEntity.Id);
```

### Entity Framework Interceptor (Optional)
يمكن إضافة interceptor لاستدعاء الـ webhook تلقائياً:

```csharp
public override async Task<int> SaveChangesAsync(
    bool acceptAllChangesOnSuccess, 
    CancellationToken cancellationToken = default)
{
    var entries = ChangeTracker.Entries<HealthEntity>()
        .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
        .ToList();

    var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

    // Call webhooks after successful save
    foreach (var entry in entries)
    {
        if (entry.State == EntityState.Added)
            await _webhookService.OnHealthEntityCreatedAsync(entry.Entity.Id);
        else if (entry.State == EntityState.Modified)
            await _webhookService.OnHealthEntityEditAsync(entry.Entity.Id);
    }

    return result;
}
```

---

## Monitoring & Logging

### Log Levels
- **Information**: عمليات ناجحة
- **Warning**: فشل في المزامنة، health entity مش موجودة
- **Error**: أخطاء في الـ API، exceptions

### Log Messages
```
🏥 Starting HealthEntity sync to Zoho Products
📦 Processing HealthEntity batch 1/5
✅ Successfully synced HealthEntity batch
🔄 UPDATE mode: Using existing Zoho Product ID
➕ CREATE mode: No Zoho Product ID provided
❌ HealthEntity with ID {id} not found
⚠️ Failed to sync HealthEntity batch
```

---

## Performance Considerations

### Rate Limits
- Zoho API: ~150 requests/minute
- Token refresh: minimum 2 seconds between calls
- Product API calls: minimum 300ms between calls

### Optimization
- ✅ Batch processing (100 records)
- ✅ Caching (doctor lookups)
- ✅ Connection pooling
- ✅ Async/await throughout

### Expected Performance
- Single health entity: ~2-3 seconds
- Batch of 100: ~45-60 seconds (with delays)
- Image upload: +1-2 seconds per image

---

## Security

### Authentication
- Controller marked with `[AllowAnonymous]` - يمكن تغييرها للـ `[Authorize]` حسب الحاجة
- يُفضل إضافة API Key او Bearer Token authentication

### Recommended Security
```csharp
[Authorize(Roles = "Admin,System")]
[ApiKey] // Custom attribute
public class DoctorWebhookController : BaseController
```

---

## Support & Troubleshooting

### Check Logs
```bash
# في الـ logs ابحث عن
grep "HealthEntity" application.log
grep "🏥" application.log
```

### Common Issues

**1. No data synced:**
- تأكد من وجود الـ health entity بالـ ID
- تأكد من وجود related data (services, features)

**2. UPDATE not working:**
- تأكد من وجود `ZohoRecordId` في الـ database
- أو تأكد من وجود `Code` صحيح

**3. Rate limiting:**
- طبيعي! الـ system يتعامل معها تلقائياً
- انتظر دقيقة وأعد المحاولة

---

## Next Steps

### Future Enhancements
- [ ] Bulk sync endpoint (multiple health entities)
- [ ] Delete webhook (soft delete in Zoho)
- [ ] Retry mechanism for failed syncs
- [ ] Queue-based processing for high volume
- [ ] Real-time status dashboard

### Related Documentation
- See `DoctorWebhookService.cs` for implementation details
- See `ZohoProductService.cs` for Zoho API integration
- See `WEBHOOK_INTEGRATION_COMPLETE.md` for Doctor webhook docs
