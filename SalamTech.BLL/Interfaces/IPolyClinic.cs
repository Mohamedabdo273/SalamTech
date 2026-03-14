using SalamTech.DTO.ZohoCRM;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL.Interfaces
{
    
    public interface IPolyClinic
    {
            // ============= Get Operations =============
            Task<IEnumerable<ZohoProductByIdDto>> GetAllProductsAsync();
            Task<ZohoProductByIdDto> GetProductAsync(string zohoId = null, string code = null);
            Task<ZohoProductByIdDto> GetProductByIdAsync(string productId);
            Task<ZohoProductByIdDto> GetProductByNameAsync(string productName);
            Task<ZohoProductByIdDto> GetProductByCodeAsync(string productCode);
            Task<IEnumerable<ZohoProductByIdDto>> GetProductsByCategoryAsync(string category);
            Task<IEnumerable<ZohoProductByIdDto>> GetActiveProductsAsync();

            // ============= Create/Update Operations =============
            Task<bool> UpsertProductAsync(ZohoProductByIdDto product);
            Task<bool> UpsertProductsBulkAsync(IEnumerable<ZohoProductByIdDto> products);
            Task<string> CreateProductAsync(ZohoProductByIdDto product);
            Task<bool> UpdateProductAsync(string productId, ZohoProductByIdDto product);

            // ============= Delete Operations =============
            Task<bool> DeleteProductAsync(string productId);
            Task<bool> DeleteProductsBulkAsync(IEnumerable<string> productIds);

            // ============= Zoho-side Delete (HealthEntities/Products) =============
            // Deletes Zoho Products by Zoho IDs, validating Zoho response per record (similar to DeleteDoctorsBulkAsync).
            Task<bool> DeleteHealthEntitiesFromZohoBulkAsync(IEnumerable<string> zohoProductIds, int batchSize = 100, int delayMsBetweenBatches = 1000);

            // Deletes Zoho Products for the given local HealthEntity IDs (uses ZohoRecordId), validating Zoho response per record.
            Task<bool> DeleteHealthEntitiesFromZohoByLocalIdsBulkAsync(IEnumerable<int> healthEntityIds, int batchSize = 100, int delayMsBetweenBatches = 1000);

            // Deletes ALL Zoho Products that are linked locally via HealthEntity.ZohoRecordId for clinics (TypeId=1).
            Task<bool> DeleteAllHealthEntitiesFromZohoAsync(int batchSize = 100, int delayMsBetweenBatches = 1000);

            // Same as DeleteAllHealthEntitiesFromZohoAsync but returns a diagnostic report.
            Task<ZohoDeleteReportDto> DeleteAllHealthEntitiesFromZohoWithReportAsync(int batchSize = 100, int delayMsBetweenBatches = 1000);

            // Deletes the first N Zoho Products (HealthEntities) directly from Zoho.
            Task<bool> DeleteFirstNHealthEntitiesFromZohoAsync(int count);

            // ============= Import/Sync Operations =============
            Task<int> ImportProductsFromZohoAsync();
            Task<bool> SyncProductsToLocalAsync();

            // ============= Utility Operations =============
            Task<IEnumerable<string>> GetAllCategoriesAsync();
            Task<IEnumerable<string>> GetAllManufacturersAsync();
            Task<IEnumerable<string>> GetAllServicesAsync();
            Task<bool> UpdateProductQuantityAsync(string productId, decimal newQuantity);
            Task<string> RefreshAccessTokenAsync();
            Task<bool> PushSubspecialtiesToZohoAsync();

            // ============= HealthEntity Sync =============
            // Creates or updates a local HealthEntity from a Zoho Product by ZohoId.
            // Returns the local HealthEntity Id if successful, otherwise null.
            Task<int?> UpsertHealthEntityFromProductAsync(string zohoProductId, string Code = "");

            // Creates or updates a local HealthEntity from a Zoho Product by Product_Code.
            // Returns the local HealthEntity Id if successful, otherwise null.
            Task<int?> UpsertHealthEntityByCodeAsync(string productCode);

            // ============= Upload to Zoho =============
            // Upload a single HealthEntity to Zoho Products module
            // Returns the Zoho Product ID if successful, otherwise null
            Task<string> UploadHealthEntityToZohoAsync(int healthEntityId);

            // Upload multiple HealthEntities to Zoho Products in bulk
            // Returns the count of successfully uploaded entities
            Task<int> UploadHealthEntitiesToZohoBulkAsync(IEnumerable<int> healthEntityIds);

            // Sync all HealthEntities of type 1 (Clinics) to Zoho Products
            // Returns the count of successfully synced entities
            Task<int> SyncAllHealthEntitiesToZohoAsync(int Skip, int take);

            // ============= Dangerous Operations =============
            // Deletes ALL Zoho Product records that are linked to local HealthEntities (TypeId=1) via ZohoRecordId.
            // Returns the count of records attempted to delete (best-effort).
            Task<int> TruncateAllHealthEntitiesFromZohoAsync(int batchSize = 100, int delayMsBetweenBatches = 1000);

            // Same operation, but returns a diagnostic report with Zoho status/body snippets for failed batches.
            Task<ZohoTruncateReportDto> TruncateAllHealthEntitiesFromZohoWithReportAsync(int batchSize = 100, int delayMsBetweenBatches = 1000);

            // Diagnostic: counts distinct ZohoRecordId values for HealthEntities (TypeId=1)
            Task<int> CountZohoHealthEntityTruncateCandidatesAsync();

            // Diagnostic: checks if a Zoho Product record exists (can help distinguish already-deleted vs permission issues)
            Task<bool> ZohoProductExistsAsync(string zohoProductId);

            // Maintenance: clears local ZohoRecordId for clinics (TypeId=1). If dryRun=true, returns how many would be updated.
            Task<int> ClearZohoRecordIdsForClinicsAsync(bool dryRun = true);
        
    }
}
