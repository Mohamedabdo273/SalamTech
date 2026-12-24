using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure.Configurations;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace SalamTech.Core.Infrastructure
{
    public static class ModelBuilderExtension
    {
        public static void ApplyGlobalFilters<TInterface>(this ModelBuilder modelBuilder, Expression<Func<TInterface, bool>> expression)
        {
            var entities = modelBuilder.Model
                .GetEntityTypes()
                .Where(e => e.ClrType.GetInterface(typeof(TInterface).Name) != null)
                .Select(e => e.ClrType);
            foreach (var entity in entities)
            {
                var newParam = Expression.Parameter(entity);
                var newbody = ReplacingExpressionVisitor.Replace(expression.Parameters.Single(), newParam, expression.Body);
                modelBuilder.Entity(entity).HasQueryFilter(Expression.Lambda(newbody, newParam));
            }
        }
    }
    public class ApplicationDbContext : SalamTechDBContext
    {
        //public ApplicationDbContext(DbContextOptions<SalamTechContext> options) : base(options)
        //{

        //}
        public ApplicationDbContext()
        {
            this.Database.SetCommandTimeout(1800) ;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            base.OnModelCreating(modelBuilder);
            #region Dynamic Filters

            //modelBuilder.ApplyGlobalFilters<EntityBase>(e => e.IsDeleted == false);
            //modelBuilder.ApplyGlobalFilters<EntityBase>(e => e.Inactive == false);
            //modelBuilder.Entity<Specialist>().HasQueryFilter("IsDeleted", (EntityBase d) => d.IsDeleted, false);
            modelBuilder.Entity<Area>().HasQueryFilter(p => !p.Inactive);
            modelBuilder.Entity<City>().HasQueryFilter(p => !p.Inactive);
            modelBuilder.Entity<Contract>().HasQueryFilter(p => !p.Inactive);
            modelBuilder.Entity<Contract>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<ContractDurationType>().HasQueryFilter(p => !p.Inactive);
            modelBuilder.Entity<Specialist>().HasQueryFilter(p => !p.Inactive);
            modelBuilder.Entity<SeniorityLevel>().HasQueryFilter(p => !p.Inactive);

            #endregion

            // IntegrationState unique key
            modelBuilder.ApplyConfiguration(new PatientRelationshipTypeConfiguration());
            modelBuilder.Entity<IntegrationState>()
                        .HasIndex(x => x.Key)
                        .IsUnique();

            // Doctor.ZohoId unique index (allow nulls but unique when not null)
            modelBuilder.Entity<Doctor>()
                        .HasIndex(d => d.ZohoId)
                        .IsUnique();

            #region Ignore Dynamic Filter Fields
            modelBuilder.Entity<Country>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<City>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Area>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<User>().Ignore(s => s.IsDeleted);
 
            modelBuilder.Entity<Specialist>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Doctor>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Doctor>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Service>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<DoctorCertificate>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<DoctorCertificate>().Ignore(s => s.Inactive);
            modelBuilder.Entity<DoctorSubSpecialist>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<DoctorSubSpecialist>().Ignore(s => s.Inactive);
            modelBuilder.Entity<DoctorDocument>().Ignore(s => s.Inactive);
            modelBuilder.Entity<DoctorDocument>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<HealthEntity>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<HealthEntity>().Ignore(s => s.Inactive);
            modelBuilder.Entity<HealthEntityPhone>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<HealthEntityPhone>().Ignore(s => s.Inactive);
            modelBuilder.Entity<HealthEntityDoctor>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<HealthEntityDoctor>().Ignore(s => s.Inactive);
            modelBuilder.Entity<HealthEntityGallery>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<HealthEntityGallery>().Ignore(s => s.Inactive);
            modelBuilder.Entity<DoctorWorkingDay>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<DoctorWorkingDayTime>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<SeniorityLevel>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<PatientAppointment>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<PatientAppointment>().Ignore(s => s.Inactive);
            modelBuilder.Entity<DoctorMedicalExaminationType>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<DoctorMedicalExaminationType>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Gender>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Gender>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Country>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Day>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Day>().Ignore(s => s.Inactive);
            modelBuilder.Entity<LegalDocumentType>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<DurationMedicalExamination>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<DurationMedicalExamination>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Service>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Service>().Ignore(s => s.Inactive);
            modelBuilder.Entity<ServiceSpecialist>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<ServiceSpecialist>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Patient>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Patient>().Ignore(s => s.Inactive);
            modelBuilder.Entity<PatientMedicalInfo>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<PatientMedicalInfo>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Status>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Status>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Occupation>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Occupation>().Ignore(s => s.Inactive);
            modelBuilder.Entity<MedicalExaminationType>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<MedicalExaminationType>().Ignore(s => s.Inactive);
            modelBuilder.Entity<PatientFavoirtDoctor>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<PatientFavoirtDoctor>().Ignore(s => s.Inactive);
            modelBuilder.Entity<HealthEntityService>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<HealthEntityService>().Ignore(s => s.Inactive);
            modelBuilder.Entity<PatientEmr>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<PatientEmr>().Ignore(s => s.Inactive);
            modelBuilder.Entity<PatientEmrdetail>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<PatientEmrdetail>().Ignore(s => s.Inactive);
            modelBuilder.Entity<PatientEmrdocument>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<PatientEmrdocument>().Ignore(s => s.Inactive);
            modelBuilder.Entity<DoctorRate>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<DoctorRate>().Ignore(s => s.Inactive);
            modelBuilder.Entity<BloodType>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<BloodType>().Ignore(s => s.Inactive);
            modelBuilder.Entity<MedicineAllergy>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<MedicineAllergy>().Ignore(s => s.Inactive);
            modelBuilder.Entity<FoodAllergy>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<FoodAllergy>().Ignore(s => s.Inactive);
            modelBuilder.Entity<PatientMedicineAllergy>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<PatientMedicineAllergy>().Ignore(s => s.Inactive);
            modelBuilder.Entity<PatientFoodAllergy>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<PatientFoodAllergy>().Ignore(s => s.Inactive);
            modelBuilder.Entity<AppVersion>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<AppVersion>().Ignore(s => s.Inactive);
           
            modelBuilder.Entity<PatientAccount>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<PatientAccount>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Ads>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Ads>().Ignore(s => s.Inactive);
            modelBuilder.Entity<NationalVacations>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<NationalVacations>().Ignore(s => s.Inactive);
            modelBuilder.Entity<DoctorVacations>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<DoctorVacations>().Ignore(s => s.Inactive);
            modelBuilder.Entity<ChangeLog>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<ChangeLog>().Ignore(s => s.Inactive);
            modelBuilder.Entity<ChangeLog_Details>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<ChangeLog_Details>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Survey>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Survey>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Highlights>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Highlights>().Ignore(s => s.Inactive);
            modelBuilder.Entity<ContactUs>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<ContactUs>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Blog>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Blog>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Related_Areas>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Related_Areas>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Highlights_Reference>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Highlights_Reference>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Insurance_Companies>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Insurance_Companies>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<HealthEntity_InsuranceCompanies>().Ignore(s => s.Inactive);
            modelBuilder.Entity<HealthEntity_InsuranceCompanies>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Package>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Package>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Area_Package>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Area_Package>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Clinic_Package_History>().Ignore(s => s.Inactive);
            modelBuilder.Entity<Clinic_Package_History>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<V_CurrentClinicPackages>().Ignore(s => s.Inactive);
            modelBuilder.Entity<V_CurrentClinicPackages>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<QandA>().Ignore(s => s.Inactive);
            modelBuilder.Entity<QandA>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<SalamtakGate>().Ignore(s => s.Inactive);
            modelBuilder.Entity<SalamtakGate>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<Notifications>().Ignore(s => s.Inactive).Ignore(a => a.IsDeleted);
            modelBuilder.Entity<HealthEntityOffer_Images>().Ignore(s => s.Inactive).Ignore(a => a.IsDeleted);
            modelBuilder.Entity<SubArea>().Ignore(s => s.IsDeleted);
            modelBuilder.Entity<SubArea>().Ignore(s => s.Inactive);

            modelBuilder.Entity<V_Packages>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive).HasNoKey();
            modelBuilder.Entity<Blog_Links>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Offer_Categories>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive).HasKey(x => x.id);
            modelBuilder.Entity<Offer_Categories>().Property(x => x.id).ValueGeneratedOnAdd().UseIdentityColumn();
            modelBuilder.Entity<CRM_Activities>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<CRM_Tickets>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<CRM_Ticket_Reply>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<CRM_Inqury>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<ActiveOffers_Totals>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<ActiveOffers>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Related_Spec>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Poly_owner>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Poly_info>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<features>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<HealthEntityFeatures>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<HealthEntityVideos>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Doctor_Videos>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<QandA_Answers>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<V_test>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Invoice>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<InvoiceItems>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Symptoms>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<PatientSymptoms>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<PatientSymptomDetails>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<DoctorResponses>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Labs>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<LabBranches>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<HospitalBranch>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Services_Tests>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<LabServices>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<LabAvailability>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Appointments>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<AppointmentDetails>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<LabServicePrice>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<UserTypes>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<LabOwner>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<HomeService>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<PatientQueueTicket>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Supplier>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<InventoryItem>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<StockBalance>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<PurchaseOrder>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<PurchaseOrderItem>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<StockMovement>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<SupplierInvoice>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<SupplierPayment>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Employee>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<Attendance>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<LeaveRequest>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<PayrollSlip>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<ExpenseTransaction>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<ClinicServicePrice>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<CashReceipt>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<GoodsReceiptItem>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<GoodsReceipt>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<SupplierQuotationItem>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<SupplierQuotation>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<PurchaseRequestItem>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);
            modelBuilder.Entity<PurchaseRequest>().Ignore(s => s.IsDeleted).Ignore(s => s.Inactive);

            #endregion

        }

        public virtual void Commit()
        {
            SaveChanges();
        }
        public override int SaveChanges()
        {
            return base.SaveChanges();
        }
    }
}
