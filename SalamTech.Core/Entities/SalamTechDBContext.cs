using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class SalamTechDBContext : DbContext
    {
        public SalamTechDBContext()
        {
        }

        public SalamTechDBContext(DbContextOptions<SalamTechDBContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Area> Areas { get; set; }
        public virtual DbSet<BloodType> BloodTypes { get; set; }
        public virtual DbSet<City> Cities { get; set; }
        public virtual DbSet<Contract> Contracts { get; set; }
        public virtual DbSet<ContractDurationType> ContractDurationTypes { get; set; }
        public virtual DbSet<ContractPackage> ContractPackages { get; set; }
        public virtual DbSet<ContractService> ContractServices { get; set; }
        public virtual DbSet<Country> Countries { get; set; }
        public virtual DbSet<Day> Days { get; set; }
        public virtual DbSet<Doctor> Doctors { get; set; }
        public virtual DbSet<DoctorCertificate> DoctorCertificates { get; set; }
        public virtual DbSet<DoctorDocument> DoctorDocuments { get; set; }
        public virtual DbSet<DoctorMedicalExaminationType> DoctorMedicalExaminationTypes { get; set; }
        public virtual DbSet<DoctorRate> DoctorRates { get; set; }
        public virtual DbSet<DoctorSubSpecialist> DoctorSubSpecialists { get; set; }
        public virtual DbSet<DoctorWorkingDay> DoctorWorkingDays { get; set; }
        public virtual DbSet<DoctorWorkingDayTime> DoctorWorkingDayTimes { get; set; }
        public virtual DbSet<DurationMedicalExamination> DurationMedicalExaminations { get; set; }
        public virtual DbSet<FoodAllergy> FoodAllergies { get; set; }
        public virtual DbSet<Gender> Genders { get; set; }
        public virtual DbSet<HealthEntity> HealthEntities { get; set; }
        public virtual DbSet<HealthEntityDoctor> HealthEntityDoctors { get; set; }
        public virtual DbSet<HealthEntityGallery> HealthEntityGalleries { get; set; }
        public virtual DbSet<HealthEntityPhone> HealthEntityPhones { get; set; }
        public virtual DbSet<HealthEntityService> HealthEntityServices { get; set; }
        public virtual DbSet<HealthEntityServiceDay> HealthEntityServiceDays { get; set; }
        public virtual DbSet<HealthEntityServiceDayTime> HealthEntityServiceDayTimes { get; set; }
        public virtual DbSet<HealthEntityType> HealthEntityTypes { get; set; }
        public virtual DbSet<HealthEntityWorkingDay> HealthEntityWorkingDays { get; set; }
        public virtual DbSet<HealthEntityWorkingDayTime> HealthEntityWorkingDayTimes { get; set; }
        public virtual DbSet<HospitalDepartment> HospitalDepartments { get; set; }
        public virtual DbSet<HospitalBranch> HospitalBranches { get; set; }
        public virtual DbSet<LegalDocumentType> LegalDocumentTypes { get; set; }
        public virtual DbSet<MaritalStatue> MaritalStatues { get; set; }
        public virtual DbSet<MedicalExaminationType> MedicalExaminationTypes { get; set; }
        public virtual DbSet<NursingService> NursingServices { get; set; }
        public virtual DbSet<MobileClinicForm> MobileClinicForms { get; set; }
        public virtual DbSet<MedicineAllergy> MedicineAllergies { get; set; }
        public virtual DbSet<MilitaryStatus> MilitaryStatuses { get; set; }
        public virtual DbSet<Occupation> Occupations { get; set; }
        public virtual DbSet<Patient> Patients { get; set; }
        public virtual DbSet<PatientQueueTicket> PatientQueueTickets { get; set; }
        public virtual DbSet<PatientAccount> PatientAccounts { get; set; }
        public virtual DbSet<PatientRelationshipType> PatientRelationshipTypes { get; set; }
        public virtual DbSet<PatientEmr> PatientEmrs { get; set; }
        public virtual DbSet<PatientEmrdetail> PatientEmrdetails { get; set; }
        public virtual DbSet<PatientEmrdocument> PatientEmrdocuments { get; set; }
        public virtual DbSet<PatientFavoirtDoctor> PatientFavoirtDoctors { get; set; }
        public virtual DbSet<PatientFoodAllergy> PatientFoodAllergies { get; set; }
        public virtual DbSet<PatientMedicalInfo> PatientMedicalInfos { get; set; }
        public virtual DbSet<PatientMedicineAllergy> PatientMedicineAllergies { get; set; }
        public virtual DbSet<PatientWallet> PatientWallets { get; set; }
        public virtual DbSet<PaymentType> PaymentTypes { get; set; }
        public virtual DbSet<Supplier> Suppliers { get; set; }
        public virtual DbSet<InventoryItem> InventoryItems { get; set; }
        public virtual DbSet<StockBalance> StockBalances { get; set; }
        public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public virtual DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
        public virtual DbSet<PurchaseRequest> PurchaseRequests { get; set; }
        public virtual DbSet<PurchaseRequestItem> PurchaseRequestItems { get; set; }
        public virtual DbSet<SupplierQuotation> SupplierQuotations { get; set; }
        public virtual DbSet<SupplierQuotationItem> SupplierQuotationItems { get; set; }
        public virtual DbSet<GoodsReceipt> GoodsReceipts { get; set; }
        public virtual DbSet<GoodsReceiptItem> GoodsReceiptItems { get; set; }
        public virtual DbSet<CashReceipt> CashReceipts { get; set; }
        public virtual DbSet<StockMovement> StockMovements { get; set; }
        public virtual DbSet<SupplierInvoice> SupplierInvoices { get; set; }
        public virtual DbSet<SupplierPayment> SupplierPayments { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Attendance> Attendances { get; set; }
        public virtual DbSet<LeaveRequest> LeaveRequests { get; set; }
        public virtual DbSet<PayrollSlip> PayrollSlips { get; set; }
        public virtual DbSet<ExpenseTransaction> ExpenseTransactions { get; set; }
        public virtual DbSet<ClinicServicePrice> ClinicServicePrices { get; set; }
        public virtual DbSet<SeniorityLevel> SeniorityLevels { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<ServicePhase2> ServicePhase2s { get; set; }
        public virtual DbSet<ServiceSpecialist> ServiceSpecialists { get; set; }
        public virtual DbSet<Specialist> Specialists { get; set; }
        public virtual DbSet<Status> Statuses { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserType> UserTypes { get; set; }
        public virtual DbSet<PostSection> PostSections { get; set; }
        public DbSet<PatientSymptomDetails> PatientSymptomDetails { get; set; }
        public DbSet<PatientSymptoms> PatientSymptoms { get; set; }
        public DbSet<Symptoms> Symptoms { get; set; }
        public DbSet<AreaOrderOverride> AreaOrderOverrides { get; set; }
        public virtual DbSet<RoyalMediaFormcs> RoyalMediaFormcs { get; set; }
        public virtual DbSet<RequestTypeRoyalMedia> RequestTypeRoyalMedia { get; set; }
        public virtual DbSet<MedicalConsultationForm> MedicalConsultationForms { get; set; }
        public virtual DbSet<MobileClinicConfirmationForm> MobileClinicConfirmationForms { get; set; }
        public virtual DbSet<NursingConfirmation> NursingConfirmations { get; set; }
        public virtual DbSet<MonitoringDeviceLevel> MonitoringDeviceLevels { get; set; }
        public virtual DbSet<MonitoringDevice> MonitoringDevices { get; set; }
        public virtual DbSet<MonitoringDeviceRequest> MonitoringDeviceRequests { get; set; }
        public virtual DbSet<MonitoringDeviceConfirmation> MonitoringDeviceConfirmations { get; set; }
        public virtual DbSet<DailyInformation> DailyInformation { get; set; }
        public virtual DbSet<Hospital_Owner> Hospital_Owners { get; set; }
        public virtual DbSet<Hospital_Info> Hospital_Infos { get; set; }
        public virtual DbSet<Labs> Labs { get; set; }
        public virtual DbSet<LabOwner> LabOwners { get; set; }
        public virtual DbSet<LabBranches> LabBranches { get; set; }
        public virtual DbSet<LabServices> LabServices { get; set; }
        public virtual DbSet<LabServicePrice> LabServicePrices { get; set; }
        public virtual DbSet<LabAvailability> LabAvailabilities { get; set; }
        public virtual DbSet<Services_Tests> Services_Tests { get; set; }
        public virtual DbSet<Appointments> Appointments { get; set; }
        public virtual DbSet<AppointmentDetails> AppointmentDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder
                    .UseLazyLoadingProxies()
                    .UseSqlServer(
                        "Data source=.;initial catalog=SalamTechDB;Integrated security=True",
                        sql =>
                        {
                            sql.EnableRetryOnFailure(
                                maxRetryCount: 5,
                                maxRetryDelay: TimeSpan.FromSeconds(10),
                                errorNumbersToAdd: null);
                            sql.CommandTimeout(120);
                        }
                    );
                optionsBuilder.EnableSensitiveDataLogging();
              
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Area>(entity =>
            {
                entity.ToTable("Area");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.City)
                    .WithMany(p => p.Areas)
                    .HasForeignKey(d => d.CityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Area_City");
            });
            modelBuilder.Entity<PatientSymptoms>(entity =>
            {
                entity.ToTable("PatientSymptoms");

                // تعيين المفتاح الأساسي
                entity.HasKey(e => e.Id);

                // العلاقات
                entity.HasMany(e => e.PatientSymptomDetails)
                    .WithOne(d => d.PatientSymptoms)
                    .HasForeignKey(d => d.PatientSymptomsId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<AreaOrderOverride>(entity =>
            {
                entity.ToTable("AreaOrderOverrides", "dbo"); // غيّر السكيمـا لو مختلفة
                entity.HasKey(e => new { e.RequestAreaId, e.AreaId }); // ← PK مركّب

                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);

                // فهرس لمسرّعة القراءة حسب RequestAreaId
                entity.HasIndex(e => e.RequestAreaId)
                      .IncludeProperties(e => new { e.AreaId, e.Rank }); // مدعوم مع SQL Server
            });

            modelBuilder.Entity<RequestTypeRoyalMedia>(entity =>
            {
                entity.ToTable("RequestTypeRoyalMedia");

                entity.Property(e => e.Name)
                    .HasMaxLength(200);

                entity.Property(e => e.NameAr)
                    .HasMaxLength(200);
            });

            modelBuilder.Entity<RoyalMediaFormcs>(entity =>
            {
                entity.ToTable("RoyalMediaFormcs");

                entity.Property(e => e.FullName).HasMaxLength(250);
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.MiddleName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
                entity.Property(e => e.MobileOrPhone).HasMaxLength(50);
                entity.Property(e => e.CountryCode).HasMaxLength(10);
                entity.Property(e => e.Email).HasMaxLength(250);
                entity.Property(e => e.Profession).HasMaxLength(150);
                entity.Property(e => e.CompanyName).HasMaxLength(250);
                entity.Property(e => e.FullCompanyAddress).HasMaxLength(500);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.Area).HasMaxLength(100);
                entity.Property(e => e.BuildingNumber).HasMaxLength(50);
                entity.Property(e => e.Street).HasMaxLength(200);
                entity.Property(e => e.RequestDetails).HasMaxLength(500);
                entity.Property(e => e.AdditionalRequirementsOrSuggestionsOrComplaints).HasMaxLength(500);

                entity.HasOne(d => d.RequestTypeRoyalMedia)
                    .WithMany(p => p.RoyalMediaFormcs)
                    .HasForeignKey(d => d.RequestTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RoyalMediaFormcs_RequestTypeRoyalMedia");
            });

            modelBuilder.Entity<MedicalConsultationForm>(entity =>
            {
                entity.ToTable("MedicalConsultationForm");

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.MobileNumber)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.Symptoms)
                    .HasMaxLength(500);

                entity.Property(e => e.Question)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.HasIndex(e => e.SpecialityId)
                    .HasDatabaseName("IX_MedicalConsultationForm_SpecialityId");

                entity.HasIndex(e => e.CreatedAt)
                    .HasDatabaseName("IX_MedicalConsultationForm_CreatedAt");
            });

            modelBuilder.Entity<MobileClinicForm>(entity =>
            {
                entity.ToTable("MobileClinicForm");

                entity.Property(e => e.FullName)
                    .HasMaxLength(150);

                entity.Property(e => e.MobailPhone)
                    .HasMaxLength(20);

                entity.Property(e => e.BuildingNumber)
                    .HasMaxLength(50);

                entity.Property(e => e.Street)
                    .HasMaxLength(200);

                entity.Property(e => e.Floor)
                    .HasMaxLength(50);

                entity.Property(e => e.Aparment)
                    .HasMaxLength(50);

                entity.Property(e => e.Describtion)
                    .HasMaxLength(1000);

                entity.Property(e => e.Symptoms)
                    .HasMaxLength(1000);

                entity.Property(e => e.SepcialRecuirements)
                    .HasMaxLength(1000);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.MobileClinicForms)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_MobileClinicForm_User");

                entity.HasOne(d => d.City)
                    .WithMany(p => p.MobileClinicForms)
                    .HasForeignKey(d => d.CityId)
                    .HasConstraintName("FK_MobileClinicForm_City");

                entity.HasOne(d => d.Area)
                    .WithMany(p => p.MobileClinicForms)
                    .HasForeignKey(d => d.AreaId)
                    .HasConstraintName("FK_MobileClinicForm_Area");

                entity.HasOne(d => d.Speciality)
                    .WithMany(p => p.MobileClinicFormSpecialities)
                    .HasForeignKey(d => d.SpecialityId)
                    .HasConstraintName("FK_MobileClinicForm_Speciality");

                entity.HasOne(d => d.SubSpecialisty)
                    .WithMany(p => p.MobileClinicFormSubSpecialities)
                    .HasForeignKey(d => d.SubSpecialistyId)
                    .HasConstraintName("FK_MobileClinicForm_SubSpeciality");

                entity.HasOne(d => d.Gender)
                    .WithMany(p => p.MobileClinicForms)
                    .HasForeignKey(d => d.GenderId)
                    .HasConstraintName("FK_MobileClinicForm_Gender");

                entity.HasOne(d => d.SeniorityLevel)
                    .WithMany(p => p.MobileClinicForms)
                    .HasForeignKey(d => d.SeniorityLevelId)
                    .HasConstraintName("FK_MobileClinicForm_SeniorityLevel");
            });

            modelBuilder.Entity<MobileClinicConfirmationForm>(entity =>
            {
                entity.ToTable("MobileClinicConfirmationForm");

                entity.Property(e => e.DoctorName)
                    .HasMaxLength(250);

                entity.Property(e => e.ExtraMedicationAndEquipmentFees)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.EstimatedArrivalText)
                    .HasMaxLength(200);

                entity.Property(e => e.ConsultationFees)
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TotalAmount)
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Currency)
                    .HasMaxLength(20);

                entity.Property(e => e.PayNowUrl)
                    .HasMaxLength(1000);

                entity.Property(e => e.IsPaid)
                    .HasDefaultValue(false);

                entity.Property(e => e.IsShow)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime");

                entity.HasOne(d => d.User)
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_MobileClinicConfirmationForm_User");

                entity.HasOne(d => d.MobileClinicForm)
                    .WithMany()
                    .HasForeignKey(d => d.MobileClinicFormId)
                    .HasConstraintName("FK_MobileClinicConfirmationForm_MobileClinicForm");

                entity.HasOne(d => d.Gender)
                    .WithMany()
                    .HasForeignKey(d => d.GenderId)
                    .HasConstraintName("FK_MobileClinicConfirmationForm_Gender");

                entity.HasOne(d => d.Speciality)
                    .WithMany()
                    .HasForeignKey(d => d.SpecialityId)
                    .HasConstraintName("FK_MobileClinicConfirmationForm_Specialist");

                entity.HasOne(d => d.SeniorityLevel)
                    .WithMany()
                    .HasForeignKey(d => d.SeniorityLevelId)
                    .HasConstraintName("FK_MobileClinicConfirmationForm_SeniorityLevel");
            });

            modelBuilder.Entity<NursingService>(entity =>
            {
                entity.ToTable("NursingService");

                entity.Property(e => e.FullName)
                    .HasMaxLength(150);

                entity.Property(e => e.MobailPhone)
                    .HasMaxLength(20);

                entity.Property(e => e.BuildingNumber)
                    .HasMaxLength(50);

                entity.Property(e => e.Street)
                    .HasMaxLength(200);

                entity.Property(e => e.Floor)
                    .HasMaxLength(50);

                entity.Property(e => e.Apartment)
                    .HasMaxLength(50);

                entity.Property(e => e.FromDay)
                    .HasColumnType("date");

                entity.Property(e => e.ToDay)
                    .HasColumnType("date");

                entity.Property(e => e.FromHour)
                    .HasColumnType("time(3)");

                entity.Property(e => e.ToHour)
                    .HasColumnType("time(3)");

                entity.Property(e => e.Service)
                    .HasMaxLength(500);

                entity.Property(e => e.SpecialRequiremets)
                    .HasMaxLength(1000);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime");

                entity.HasOne(d => d.User)
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_NursingService_User");

                entity.HasOne(d => d.City)
                    .WithMany()
                    .HasForeignKey(d => d.CityId)
                    .HasConstraintName("FK_NursingService_City");

                entity.HasOne(d => d.Area)
                    .WithMany()
                    .HasForeignKey(d => d.AreaId)
                    .HasConstraintName("FK_NursingService_Area");

                entity.HasOne(d => d.Gender)
                    .WithMany()
                    .HasForeignKey(d => d.GenderId)
                    .HasConstraintName("FK_NursingService_Gender");

                entity.HasOne(d => d.ServiceNavigation)
                    .WithMany(p => p.NursingServices)
                    .HasForeignKey(d => d.ServiceId)
                    .HasConstraintName("FK_NursingService_ServicePhase2");
            });

            modelBuilder.Entity<NursingConfirmation>(entity =>
            {
                entity.ToTable("NursingConfirmation");

                entity.Property(e => e.Text)
                    .HasMaxLength(500);

                entity.Property(e => e.FullName)
                    .HasMaxLength(150);

                entity.Property(e => e.FromDay)
                    .HasColumnType("date");

                entity.Property(e => e.ToDay)
                    .HasColumnType("date");

                entity.Property(e => e.FromHour)
                    .HasColumnType("time(3)");

                entity.Property(e => e.ToHour)
                    .HasColumnType("time(3)");

                entity.Property(e => e.ServiceLevel)
                    .HasMaxLength(300);

                entity.Property(e => e.FeesPerDay)
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TotalFees)
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ExtraMedicationAndEquipmentFees)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.PayNowUrl)
                    .HasMaxLength(1000);

                entity.Property(e => e.IsPaid)
                    .HasDefaultValue(false);

                entity.Property(e => e.IsShow)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime");

                entity.HasOne(d => d.User)
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_NursingConfirmation_User");

                entity.HasOne(d => d.NursingService)
                    .WithMany()
                    .HasForeignKey(d => d.NursingServiceId)
                    .HasConstraintName("FK_NursingConfirmation_NursingService");

                entity.HasOne(d => d.Gender)
                    .WithMany()
                    .HasForeignKey(d => d.GenderId)
                    .HasConstraintName("FK_NursingConfirmation_Gender");
            });

            modelBuilder.Entity<MonitoringDeviceLevel>(entity =>
            {
                entity.ToTable("MonitoringDeviceLevel");
            });

            modelBuilder.Entity<MonitoringDevice>(entity =>
            {
                entity.ToTable("MonitoringDevice");

                entity.Property(e => e.Price)
                    .HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.MonitoringDeviceLevel)
                    .WithMany()
                    .HasForeignKey(d => d.MonitoringDeviceLevelId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_MonitoringDevice_MonitoringDeviceLevel");
            });

            modelBuilder.Entity<MonitoringDeviceRequest>(entity =>
            {
                entity.ToTable("MonitoringDeviceRequest");

                entity.HasOne(d => d.MonitoringDevice)
                    .WithMany()
                    .HasForeignKey(d => d.MonitoringDeviceId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_MonitoringDeviceRequest_MonitoringDevice");

                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_MonitoringDeviceRequest_User");

                entity.HasOne(d => d.City)
                    .WithMany()
                    .HasForeignKey(d => d.CityId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_MonitoringDeviceRequest_City");

                entity.HasOne(d => d.Area)
                    .WithMany()
                    .HasForeignKey(d => d.AreaId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_MonitoringDeviceRequest_Area");
            });

            modelBuilder.Entity<MonitoringDeviceConfirmation>(entity =>
            {
                entity.ToTable("MonitoringDeviceConfirmation");

                entity.Property(e => e.Text)
                    .HasMaxLength(500);

                entity.Property(e => e.DoctorOrAgentName)
                    .HasMaxLength(200);

                entity.Property(e => e.MonitoringDevicesLevel)
                    .HasMaxLength(300);

                entity.Property(e => e.FromDay)
                    .HasColumnType("date");

                entity.Property(e => e.ToDay)
                    .HasColumnType("date");

                entity.Property(e => e.FromHour)
                    .HasColumnType("time(3)");

                entity.Property(e => e.ToHour)
                    .HasColumnType("time(3)");

                entity.Property(e => e.FeesPerDay)
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TotalFees)
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PayNowUrl)
                    .HasMaxLength(1000);

                entity.Property(e => e.IsPaid)
                    .HasDefaultValue(false);

                entity.Property(e => e.IsShow)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime");

                entity.HasOne(d => d.User)
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_MonitoringDeviceConfirmation_User");

                entity.HasOne(d => d.MonitoringDeviceRequest)
                    .WithMany()
                    .HasForeignKey(d => d.MonitoringDeviceRequestId)
                    .HasConstraintName("FK_MonitoringDeviceConfirmation_MonitoringDeviceRequest");

                entity.HasOne(d => d.MonitoringDeviceLevel)
                    .WithMany()
                    .HasForeignKey(d => d.MonitoringDeviceLevelId)
                    .HasConstraintName("FK_MonitoringDeviceConfirmation_MonitoringDeviceLevel");
            });

            modelBuilder.Entity<PatientSymptomDetails>(entity =>
            {
                entity.ToTable("PatientSymptomDetails");

                // تعيين المفتاح الأساسي
                entity.HasKey(e => e.Id);

                // العلاقات
                entity.HasOne(d => d.PatientSymptoms)
                    .WithMany(p => p.PatientSymptomDetails)
                    .HasForeignKey(d => d.PatientSymptomsId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Symptoms)
                    .WithMany(s => s.PatientSymptomDetails)
                    .HasForeignKey(d => d.SymptomId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Symptoms>(entity =>
            {
                entity.ToTable("Symptoms");

                // تعيين المفتاح الأساسي
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<BloodType>(entity =>
            {
                entity.ToTable("BloodType");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<City>(entity =>
            {
                entity.ToTable("City");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.Country)
                    .WithMany(p => p.Cities)
                    .HasForeignKey(d => d.CountryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_City_Country");
            });

            modelBuilder.Entity<Contract>(entity =>
            {
                entity.ToTable("Contract");

                entity.Property(e => e.EndDate).HasColumnType("date");

                entity.Property(e => e.StartDate).HasColumnType("date");

                entity.HasOne(d => d.ContractPackage)
                    .WithMany(p => p.Contracts)
                    .HasForeignKey(d => d.ContractPackageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Contract_Contract");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.Contracts)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Contract_Doctor");
            });

            modelBuilder.Entity<ContractDurationType>(entity =>
            {
                entity.ToTable("ContractDurationType");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<ContractPackage>(entity =>
            {
                entity.ToTable("ContractPackage");

                entity.Property(e => e.Fees).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.ContractDuration)
                    .WithMany(p => p.ContractPackages)
                    .HasForeignKey(d => d.ContractDurationId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RegisterPackage_RegisterDurationType");

                entity.HasOne(d => d.ContractService)
                    .WithMany(p => p.ContractPackages)
                    .HasForeignKey(d => d.ContractServiceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RegisterPackage_RegisterService");
            });

            modelBuilder.Entity<ContractService>(entity =>
            {
                entity.ToTable("ContractService");

                entity.Property(e => e.Fees).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.ToTable("Country");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Day>(entity =>
            {
                entity.ToTable("Day");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.ToTable("Doctor");

                entity.HasIndex(e => e.Code, "IX_Doctor")
                    .IsUnique();

                entity.HasIndex(e => e.UserId, "IX_Doctor_1");

                entity.Property(e => e.Birthday).HasColumnType("date");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("");

                entity.Property(e => e.DoctorInfo).HasMaxLength(1000);

                entity.Property(e => e.DoctorInfoAr).HasMaxLength(1000);

                entity.Property(e => e.FacebookAccount).HasMaxLength(250);

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.FullNameAr)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.Image)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.LicenseNumber).HasMaxLength(50);

                entity.Property(e => e.NationalId)
                    .HasMaxLength(50)
                    .HasColumnName("NationalID");

                entity.Property(e => e.SyndicateId)
                    .HasMaxLength(50)
                    .HasColumnName("SyndicateID");

                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

                entity.Property(e => e.Website).HasMaxLength(250);

                entity.HasOne(d => d.Gender)
                    .WithMany(p => p.Doctors)
                    .HasForeignKey(d => d.GenderId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Doctor_Gender");

                entity.HasOne(d => d.Nationality)
                    .WithMany(p => p.Doctors)
                    .HasForeignKey(d => d.NationalityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Doctor_Country");

                entity.HasOne(d => d.SeniorityLevel)
                    .WithMany(p => p.Doctors)
                    .HasForeignKey(d => d.SeniorityLevelId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Doctor_SeniorityLevel");

                entity.HasOne(d => d.Specialist)
                    .WithMany(p => p.Doctors)
                    .HasForeignKey(d => d.SpecialistId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Doctor_Specialist");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.Doctors)
                    .HasForeignKey(d => d.StatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Doctor_Status");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Doctors)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Doctor_User");
            });

            modelBuilder.Entity<DoctorCertificate>(entity =>
            {
                entity.ToTable("DoctorCertificate");

                entity.Property(e => e.CertificateUrl)
                    .HasMaxLength(150);

                entity.Property(e => e.Code)
                    .HasMaxLength(50);

                entity.Property(e => e.ZohoCertificateId)
                    .HasMaxLength(100);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Description)

                    .HasMaxLength(150);

                entity.Property(e => e.DescriptionAr).HasMaxLength(150);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.TitleAr)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.DoctorCertificates)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoctorCertificate_Doctor");
            });

            modelBuilder.Entity<DoctorDocument>(entity =>
            {
                entity.ToTable("DoctorDocument");

                entity.Property(e => e.CrreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DocumentUrl)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.DoctorDocuments)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoctorDocument_Doctor");

                entity.HasOne(d => d.LegalDocumentType)
                    .WithMany(p => p.DoctorDocuments)
                    .HasForeignKey(d => d.LegalDocumentTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoctorDocument_LegalDocumentType");
            });

            modelBuilder.Entity<DoctorMedicalExaminationType>(entity =>
            {
                entity.ToTable("DoctorMedicalExaminationType");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.DoctorMedicalExaminationTypes)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoctorMedicalExaminationType_Doctor");

                entity.HasOne(d => d.MedicalExaminationType)
                    .WithMany(p => p.DoctorMedicalExaminationTypes)
                    .HasForeignKey(d => d.MedicalExaminationTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoctorMedicalExaminationType_MedicalExaminationType");
            });

            modelBuilder.Entity<DoctorRate>(entity =>
            {
                entity.ToTable("DoctorRate");

                entity.Property(e => e.Comment).HasMaxLength(150);

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.DoctorRates)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoctorRate_Doctor");

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.DoctorRates)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoctorRate_Patient");

                 
            });

            modelBuilder.Entity<DoctorSubSpecialist>(entity =>
            {
                entity.ToTable("DoctorSubSpecialist");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.DoctorSubSpecialists)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoctorSubSpecialist_Doctor");

                entity.HasOne(d => d.SubSpecialist)
                    .WithMany(p => p.DoctorSubSpecialists)
                    .HasForeignKey(d => d.SubSpecialistId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoctorSubSpecialist_Specialist");
            });

            modelBuilder.Entity<DoctorWorkingDay>(entity =>
            {
                entity.ToTable("DoctorWorkingDay");

                entity.HasOne(d => d.Day)
                    .WithMany(p => p.DoctorWorkingDays)
                    .HasForeignKey(d => d.DayId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalServiceBranchDoctorWorkingDay_Day");

                entity.HasOne(d => d.DoctorMedicalExaminationType)
                    .WithMany(p => p.DoctorWorkingDays)
                    .HasForeignKey(d => d.DoctorMedicalExaminationTypeId)
                    .HasConstraintName("FK_DoctorWorkingDay_DoctorMedicalExaminationType");

                entity.HasOne(d => d.HealthEntityDoctor)
                    .WithMany(p => p.DoctorWorkingDays)
                    .HasForeignKey(d => d.HealthEntityDoctorId)
                    .HasConstraintName("FK_MedicalServiceBranchDoctorWorkingDay_MedicalServiceBranchDoctor");
            });

            modelBuilder.Entity<DoctorWorkingDayTime>(entity =>
            {
                entity.ToTable("DoctorWorkingDayTime");

                entity.Property(e => e.Fees).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TimeFrom).HasColumnType("time(4)");

                entity.Property(e => e.TimeTo).HasColumnType("time(4)");

                entity.HasOne(d => d.DoctorWorkingDay)
                    .WithMany(p => p.DoctorWorkingDayTimes)
                    .HasForeignKey(d => d.DoctorWorkingDayId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Table_2_MedicalServiceBranchDoctorWorkingDay");

                entity.HasOne(d => d.DurationMedicalExamination)
                    .WithMany(p => p.DoctorWorkingDayTimes)
                    .HasForeignKey(d => d.DurationMedicalExaminationId)
                    .HasConstraintName("FK_DoctorWorkingDayTime_DurationMedicalExamination");
            });

            modelBuilder.Entity<DurationMedicalExamination>(entity =>
            {
                entity.ToTable("DurationMedicalExamination");
            });

            modelBuilder.Entity<FoodAllergy>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Gender>(entity =>
            {
                entity.ToTable("Gender");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<HealthEntity>(entity =>
            {
                entity.ToTable("HealthEntity");

                //entity.Property(e => e.Address)
                //    .IsRequired()
                //    .HasMaxLength(500);

                //  entity.Property(e => e.ApartmentNo).HasMaxLength(50);

                //  entity.Property(e => e.BlockNo).HasMaxLength(50);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Email).HasMaxLength(100);

                // entity.Property(e => e.FixedFee).HasColumnType("decimal(18, 4)");

                // entity.Property(e => e.Latitude).HasMaxLength(150);

                entity.Property(e => e.Logo)
                    .HasMaxLength(100);

                entity.Property(e => e.Longitude).HasMaxLength(150);

                entity.Property(e => e.Name)
                    .HasMaxLength(100);

                entity.Property(e => e.NameAr)
                    .HasMaxLength(100);

                //entity.HasOne(d => d.Area)
                //    .WithMany(p => p.HealthEntities)
                //    .HasForeignKey(d => d.AreaId)
                //    .OnDelete(DeleteBehavior.ClientSetNull)
                //    .HasConstraintName("FK_HealthEntity_Area");

                //entity.HasOne(d => d.City)
                //    .WithMany(p => p.HealthEntities)
                //    .HasForeignKey(d => d.CityId)
                //    .OnDelete(DeleteBehavior.ClientSetNull)
                //    .HasConstraintName("FK_HealthEntity_City");

                //entity.HasOne(d => d.Country)
                //    .WithMany(p => p.HealthEntities)
                //    .HasForeignKey(d => d.CountryId)
                //    .OnDelete(DeleteBehavior.ClientSetNull)
                //    .HasConstraintName("FK_HealthEntity_Country");

                entity.HasOne(d => d.HealthEntityType)
                    .WithMany(p => p.HealthEntities)
                    .HasForeignKey(d => d.HealthEntityTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_HealthEntity_HealthEntityType");
            });

            modelBuilder.Entity<HealthEntityDoctor>(entity =>
            {
                entity.ToTable("HealthEntityDoctor");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.HealthEntityDoctors)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalServiceBranchDoctor_Doctor");

                entity.HasOne(d => d.HealthEntity)
                    .WithMany(p => p.HealthEntityDoctors)
                    .HasForeignKey(d => d.HealthEntityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalServiceBranchDoctor_MedicalServiceBranch");
            });

            modelBuilder.Entity<HealthEntityGallery>(entity =>
            {
                entity.ToTable("HealthEntityGallery");

                entity.Property(e => e.ImageUrl)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.HasOne(d => d.HealthEntity)
                    .WithMany(p => p.HealthEntityGalleries)
                    .HasForeignKey(d => d.HealthEntityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalCenterGallery_MedicalCenter");
            });

            modelBuilder.Entity<HealthEntityPhone>(entity =>
            {
                entity.ToTable("HealthEntityPhone");

                entity.Property(e => e.Name).HasMaxLength(50);

                entity.Property(e => e.NameAr).HasMaxLength(50);

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.HealthEntity)
                    .WithMany(p => p.HealthEntityPhones)
                    .HasForeignKey(d => d.HealthEntityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalServiceBrachPhone_MedicalServiceBranch");
            });

            modelBuilder.Entity<HealthEntityService>(entity =>
            {
                entity.ToTable("HealthEntityService");

                entity.Property(e => e.Fees)
                    .HasColumnType("decimal(18, 2)")
                    .HasDefaultValueSql("((0))");

                entity.HasOne(d => d.ClinicService)
                    .WithMany(p => p.HealthEntityServices)
                    .HasForeignKey(d => d.ClinicServiceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalServiceBranchClinicService_ClinicService");

                entity.HasOne(d => d.HealthEntity)
                    .WithMany(p => p.HealthEntityServices)
                    .HasForeignKey(d => d.HealthEntityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalServiceBranchClinicService_MedicalServiceBranch");
            });
 
            modelBuilder.Entity<HealthEntityServiceDay>(entity =>
            {
                entity.ToTable("HealthEntityServiceDay");

                entity.HasOne(d => d.Day)
                    .WithMany(p => p.HealthEntityServiceDays)
                    .HasForeignKey(d => d.DayId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalCenterClinicServiceDay_Day");

                entity.HasOne(d => d.HealthEntityService)
                    .WithMany(p => p.HealthEntityServiceDays)
                    .HasForeignKey(d => d.HealthEntityServiceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalCenterClinicServiceDay_MedicalCenterClinicService");
            });

            modelBuilder.Entity<HealthEntityServiceDayTime>(entity =>
            {
                entity.ToTable("HealthEntityServiceDayTime");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.DurationMedicalExamination).HasColumnType("decimal(4, 2)");

                entity.Property(e => e.Fees).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.HealthEntityServiceDay)
                    .WithMany(p => p.HealthEntityServiceDayTimes)
                    .HasForeignKey(d => d.HealthEntityServiceDayId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalCenterClinicServiceDayTime_MedicalCenterClinicServiceDay");
            });

            modelBuilder.Entity<HealthEntityType>(entity =>
            {
                entity.ToTable("HealthEntityType");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<HealthEntityWorkingDay>(entity =>
            {
                entity.ToTable("HealthEntityWorkingDay");

                entity.HasOne(d => d.Day)
                    .WithMany(p => p.HealthEntityWorkingDays)
                    .HasForeignKey(d => d.DayId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalServiceBrachWorkingDay_Day");

                entity.HasOne(d => d.HealthEntity)
                    .WithMany(p => p.HealthEntityWorkingDays)
                    .HasForeignKey(d => d.HealthEntityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalServiceBrachWorkingDay_MedicalServiceBranch");
            });

            modelBuilder.Entity<HealthEntityWorkingDayTime>(entity =>
            {
                entity.ToTable("HealthEntityWorkingDayTime");

                entity.HasOne(d => d.HealthEntityWorkingDay)
                    .WithMany(p => p.HealthEntityWorkingDayTimes)
                    .HasForeignKey(d => d.HealthEntityWorkingDayId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalServiceBranchWorkingDayTime_MedicalServiceBrachWorkingDay");
            });

            modelBuilder.Entity<LegalDocumentType>(entity =>
            {
                entity.ToTable("LegalDocumentType");

                entity.Property(e => e.Csdocumnet).HasColumnName("CSDocumnet");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<MaritalStatue>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<MedicalExaminationType>(entity =>
            {
                entity.ToTable("MedicalExaminationType");

                entity.Property(e => e.Image).HasMaxLength(100);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<MedicineAllergy>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<MilitaryStatus>(entity =>
            {
                entity.ToTable("MilitaryStatus");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Occupation>(entity =>
            {
                entity.ToTable("Occupation");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Patient>(entity =>
            {
                entity.ToTable("Patient");

                entity.Property(e => e.Address).HasMaxLength(500);

                entity.Property(e => e.ApartmentNo).HasMaxLength(50);

                entity.Property(e => e.Birthdate).HasColumnType("date");

                entity.Property(e => e.BlockNo).HasMaxLength(50);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("date")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.EmergencyContact)

                    .HasMaxLength(50);

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.FullNameAr)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.Image).HasMaxLength(150);

                entity.Property(e => e.Latitude).HasMaxLength(150);

                entity.Property(e => e.Longitude).HasMaxLength(150);

                entity.HasOne(d => d.Area)
                    .WithMany(p => p.Patients)
                    .HasForeignKey(d => d.AreaId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Patient_Area");

                entity.HasOne(d => d.City)
                    .WithMany(p => p.Patients)
                    .HasForeignKey(d => d.CityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Patient_City");

                entity.HasOne(d => d.Country)
                    .WithMany(p => p.PatientCountries)
                    .HasForeignKey(d => d.CountryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Patient_Country1");

                entity.HasOne(d => d.Gender)
                    .WithMany(p => p.Patients)
                    .HasForeignKey(d => d.GenderId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Patient_Gender");

                entity.HasOne(d => d.Nationality)
                    .WithMany(p => p.PatientNationalities)
                    .HasForeignKey(d => d.NationalityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Patient_Country");

                //entity.HasOne(d => d.Occupation)
                //    .WithMany(p => p.Patients)
                //    .HasForeignKey(d => d.OccupationId)
                //    .OnDelete(DeleteBehavior.ClientSetNull)
                //    .HasConstraintName("FK_Patient_Occupation");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Patients)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Patient_User");
            });

            modelBuilder.Entity<PatientAppointment>(entity =>
            {
                entity.ToTable("PatientAppointment");

                entity.Property(e => e.AppointmentDate).HasColumnType("datetime");

                entity.Property(e => e.CancelReason).HasMaxLength(300);

                entity.Property(e => e.Comment).HasMaxLength(1000);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Fees).HasColumnType("decimal(18, 4)");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.PatientAppointments)
                    .HasForeignKey(d => d.DoctorId)
                    .HasConstraintName("FK_PatientAppointment_Doctor");

                entity.HasOne(d => d.DoctorWorkingDayTime)
                    .WithMany(p => p.PatientAppointments)
                    .HasForeignKey(d => d.DoctorWorkingDayTimeId)
                    .HasConstraintName("FK_PatientAppointment_DoctorWorkingDayTime");

                entity.HasOne(d => d.HealthEntityServiceDayTime)
                    .WithMany(p => p.PatientAppointments)
                    .HasForeignKey(d => d.HealthEntityServiceDayTimeId)
                    .HasConstraintName("FK_PatientAppointment_HealthEntityServiceDayTime");

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.PatientAppointments)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientAppointment_Patient");
            });

            modelBuilder.Entity<PatientEmr>(entity =>
            {
                entity.ToTable("PatientEMR");

                entity.Property(e => e.Instructions).HasMaxLength(150);

                entity.HasOne(d => d.Appointment)
                    .WithMany(p => p.PatientEmrs)
                    .HasForeignKey(d => d.AppointmentId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientEMR_PatientAppointment");
            });

            modelBuilder.Entity<PatientEmrdetail>(entity =>
            {
                entity.ToTable("PatientEMRDetail");

                entity.Property(e => e.Description).HasMaxLength(150);

                entity.Property(e => e.PatientEmrid).HasColumnName("PatientEMRId");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.PatientEmr)
                    .WithMany(p => p.PatientEmrdetails)
                    .HasForeignKey(d => d.PatientEmrid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientEMRDetail_PatientEMR");
            });

            modelBuilder.Entity<PatientEmrdocument>(entity =>
            {
                entity.ToTable("PatientEMRDocument");

                entity.Property(e => e.DocumentUrl)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.PatientEmrid).HasColumnName("PatientEMRId");

                entity.HasOne(d => d.PatientEmr)
                    .WithMany(p => p.PatientEmrdocuments)
                    .HasForeignKey(d => d.PatientEmrid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientEMRDocument_PatientEMR");
            });

            modelBuilder.Entity<PatientFavoirtDoctor>(entity =>
            {
                entity.ToTable("PatientFavoirtDoctor");

                

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.PatientFavoirtDoctors)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientFavoirtDoctor_Doctor");

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.PatientFavoirtDoctors)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientFavoirtDoctor_Patient");

                
            });

            modelBuilder.Entity<PatientFoodAllergy>(entity =>
            {
                entity.HasOne(d => d.FoodAllergies)
                    .WithMany(p => p.PatientFoodAllergies)
                    .HasForeignKey(d => d.FoodAllergiesId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientFoodAllergies_FoodAllergies");

                entity.HasOne(d => d.PatientNavigation)
                    .WithMany(p => p.PatientFoodAllergies)
                    .HasForeignKey(d => d.Patient)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientFoodAllergies_Patient");
            });

            modelBuilder.Entity<PatientMedicalInfo>(entity =>
            {
                entity.ToTable("PatientMedicalInfo");

                entity.Property(e => e.ChronicDiseases).HasMaxLength(200);

                entity.Property(e => e.CurrentMedication).HasMaxLength(200);

                entity.Property(e => e.Iinjuries).HasMaxLength(200);

                entity.Property(e => e.OtherAllergies).HasMaxLength(200);

                entity.Property(e => e.PastMedication).HasMaxLength(200);

                entity.Property(e => e.Prescriptions).HasMaxLength(200);

                entity.Property(e => e.Pressure)
                    //.IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.SugarLevel)
                    //.IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.Surgeries).HasMaxLength(200);

                entity.HasOne(d => d.BloodType)
                    .WithMany(p => p.PatientMedicalInfos)
                    .HasForeignKey(d => d.BloodTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientMedicalInfo_BloodType");

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.PatientMedicalInfos)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientMedicalInfo_Patient");
            });

            modelBuilder.Entity<PatientMedicineAllergy>(entity =>
            {
                entity.HasOne(d => d.MedicineAllergies)
                    .WithMany(p => p.PatientMedicineAllergies)
                    .HasForeignKey(d => d.MedicineAllergiesId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientMedicineAllergies_MedicineAllergies");

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.PatientMedicineAllergies)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientMedicineAllergies_Patient");
            });

            modelBuilder.Entity<PatientWallet>(entity =>
            {
                entity.ToTable("PatientWallet");

                entity.Property(e => e.Balance).HasColumnType("decimal(18, 4)");
            });

            modelBuilder.Entity<PaymentType>(entity =>
            {
                entity.ToTable("PaymentType");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<SeniorityLevel>(entity =>
            {
                entity.ToTable("SeniorityLevel");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Service>(entity =>
            {
                entity.ToTable("Service");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.Parent)
                    .WithMany(p => p.InverseParent)
                    .HasForeignKey(d => d.ParentId)
                    .HasConstraintName("FK_ClinicService_ClinicService");
            });

            modelBuilder.Entity<ServicePhase2>(entity =>
            {
                entity.ToTable("ServicePhase2");

                entity.Property(e => e.Name)
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<ServiceSpecialist>(entity =>
            {
                entity.ToTable("ServiceSpecialist");

                entity.HasOne(d => d.Service)
                    .WithMany(p => p.ServiceSpecialists)
                    .HasForeignKey(d => d.ServiceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ServiceSpecialist_Service");

                entity.HasOne(d => d.Specialist)
                    .WithMany(p => p.ServiceSpecialists)
                    .HasForeignKey(d => d.SpecialistId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ServiceSpecialist_Specialist");
            });

            modelBuilder.Entity<Specialist>(entity =>
            {
                entity.ToTable("Specialist");

                entity.Property(e => e.Image).HasMaxLength(150);

                entity.Property(e => e.Inactive).HasColumnName("inactive");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.Parent)
                    .WithMany(p => p.InverseParent)
                    .HasForeignKey(d => d.ParentId)
                    .HasConstraintName("FK_Specialist_Specialist");
            });

            modelBuilder.Entity<Status>(entity =>
            {
                entity.ToTable("Status");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");

                entity.HasIndex(e => e.Phone, "IX_User")
                    .IsUnique();

                entity.HasIndex(e => e.Email, "IX_User_1")
                    .IsUnique();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(250);

                entity.Property(e => e.IsVerified).HasDefaultValueSql("((0))");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.InverseCreatedByNavigation)
                    .HasForeignKey(d => d.CreatedBy)
                    .HasConstraintName("FK_User_User");

                entity.HasOne(d => d.UserType)
                    .WithMany(p => p.Users)
                    .HasForeignKey(d => d.UserTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_User_UserType");
            });

            modelBuilder.Entity<UserType>(entity =>
            {
                entity.ToTable("UserType");

                entity.Property(e => e.UserTypeNmae)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<HospitalDepartment>(entity =>
            {
                entity.ToTable("HospitalDepartment");
            });

            modelBuilder.Entity<HospitalBranch>(entity =>
            {
                entity.ToTable("HospitalBranch");

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.City)
                      .WithMany()
                      .HasForeignKey(d => d.CityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Area)
                      .WithMany()
                      .HasForeignKey(d => d.AreaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PatientQueueTicket>(entity =>
            {
                entity.ToTable("PatientQueueTicket");

                entity.Property(e => e.QueuePosition).HasColumnType("decimal(18, 4)");

                entity.HasIndex(e => new { e.HealthEntityId, e.HealthEntityDoctorId, e.QueueDate, e.QueuePosition })
                      .HasDatabaseName("IX_PatientQueueTicket_Queue");

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.HospitalDepartment)
                      .WithMany()
                      .HasForeignKey(d => d.HospitalDepartmentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.HealthEntityDoctor)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityDoctorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Patient)
                      .WithMany()
                      .HasForeignKey(d => d.PatientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.PatientAppointment)
                      .WithMany()
                      .HasForeignKey(d => d.PatientAppointmentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("Supplier");

                entity.HasOne(d => d.Doctor)
                      .WithMany()
                      .HasForeignKey(d => d.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<InventoryItem>(entity =>
            {
                entity.ToTable("InventoryItem");

                entity.Property(e => e.Sku).HasMaxLength(50);
                entity.Property(e => e.Unit).HasMaxLength(50);
                entity.Property(e => e.UnitAr).HasMaxLength(50);
                entity.Property(e => e.PurchasePrice).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.ReorderQuantity).HasColumnType("decimal(18, 2)");

                entity.HasIndex(e => new { e.DoctorId, e.Sku })
                      .HasDatabaseName("IX_InventoryItem_Doctor_Sku");

                entity.HasOne(d => d.Doctor)
                      .WithMany()
                      .HasForeignKey(d => d.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<StockBalance>(entity =>
            {
                entity.ToTable("StockBalance");

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");

                entity.HasIndex(e => new { e.HealthEntityId, e.InventoryItemId })
                      .IsUnique()
                      .HasDatabaseName("UQ_StockBalance_Entity_Item");

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.InventoryItem)
                      .WithMany()
                      .HasForeignKey(d => d.InventoryItemId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PurchaseOrder>(entity =>
            {
                entity.ToTable("PurchaseOrder");

                entity.HasOne(d => d.Supplier)
                      .WithMany()
                      .HasForeignKey(d => d.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(d => d.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PurchaseOrderItem>(entity =>
            {
                entity.ToTable("PurchaseOrderItem");

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.ReceivedQuantity).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.PurchaseOrder)
                      .WithMany(p => p.PurchaseOrderItems)
                      .HasForeignKey(d => d.PurchaseOrderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.InventoryItem)
                      .WithMany()
                      .HasForeignKey(d => d.InventoryItemId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PurchaseRequest>(entity =>
            {
                entity.ToTable("PurchaseRequest");

                entity.HasIndex(e => new { e.HealthEntityId, e.Status })
                      .HasDatabaseName("IX_PurchaseRequest_Entity_Status");

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.RequestedByUser)
                      .WithMany()
                      .HasForeignKey(d => d.RequestedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.ReviewedByUser)
                      .WithMany()
                      .HasForeignKey(d => d.ReviewedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PurchaseRequestItem>(entity =>
            {
                entity.ToTable("PurchaseRequestItem");

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.PurchaseRequest)
                      .WithMany(p => p.PurchaseRequestItems)
                      .HasForeignKey(d => d.PurchaseRequestId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.InventoryItem)
                      .WithMany()
                      .HasForeignKey(d => d.InventoryItemId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SupplierQuotation>(entity =>
            {
                entity.ToTable("SupplierQuotation");

                entity.Property(e => e.SupplierReference).HasMaxLength(100);

                entity.HasOne(d => d.PurchaseRequest)
                      .WithMany(p => p.SupplierQuotations)
                      .HasForeignKey(d => d.PurchaseRequestId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Supplier)
                      .WithMany()
                      .HasForeignKey(d => d.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(d => d.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SupplierQuotationItem>(entity =>
            {
                entity.ToTable("SupplierQuotationItem");

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.SupplierQuotation)
                      .WithMany(p => p.SupplierQuotationItems)
                      .HasForeignKey(d => d.SupplierQuotationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.InventoryItem)
                      .WithMany()
                      .HasForeignKey(d => d.InventoryItemId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<GoodsReceipt>(entity =>
            {
                entity.ToTable("GoodsReceipt");

                entity.Property(e => e.SupplierDeliveryNumber).HasMaxLength(100);

                entity.HasOne(d => d.PurchaseOrder)
                      .WithMany()
                      .HasForeignKey(d => d.PurchaseOrderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.ReceivedByUser)
                      .WithMany()
                      .HasForeignKey(d => d.ReceivedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<GoodsReceiptItem>(entity =>
            {
                entity.ToTable("GoodsReceiptItem");

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.BatchNumber).HasMaxLength(100);

                entity.HasOne(d => d.GoodsReceipt)
                      .WithMany(p => p.GoodsReceiptItems)
                      .HasForeignKey(d => d.GoodsReceiptId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.PurchaseOrderItem)
                      .WithMany()
                      .HasForeignKey(d => d.PurchaseOrderItemId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.InventoryItem)
                      .WithMany()
                      .HasForeignKey(d => d.InventoryItemId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CashReceipt>(entity =>
            {
                entity.ToTable("CashReceipt");

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.ReceiptNumber).HasMaxLength(100);
                entity.Property(e => e.PaymentMethod).HasMaxLength(50);

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(d => d.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<StockMovement>(entity =>
            {
                entity.ToTable("StockMovement");

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");

                entity.HasIndex(e => new { e.HealthEntityId, e.InventoryItemId, e.MovementDate })
                      .HasDatabaseName("IX_StockMovement_Entity_Item");

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.InventoryItem)
                      .WithMany()
                      .HasForeignKey(d => d.InventoryItemId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.PatientName).HasMaxLength(200);
                entity.Property(e => e.PrescriptionNumber).HasMaxLength(100);

                entity.HasOne(d => d.Patient)
                      .WithMany()
                      .HasForeignKey(d => d.PatientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(d => d.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.GoodsReceipt)
                      .WithMany()
                      .HasForeignKey(d => d.GoodsReceiptId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SupplierInvoice>(entity =>
            {
                entity.ToTable("SupplierInvoice");

                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

                entity.HasIndex(e => new { e.SupplierId, e.Status })
                      .HasDatabaseName("IX_SupplierInvoice_Supplier");

                entity.HasOne(d => d.Supplier)
                      .WithMany()
                      .HasForeignKey(d => d.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.PurchaseOrder)
                      .WithMany()
                      .HasForeignKey(d => d.PurchaseOrderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.GoodsReceipt)
                      .WithMany()
                      .HasForeignKey(d => d.GoodsReceiptId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SupplierPayment>(entity =>
            {
                entity.ToTable("SupplierPayment");

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.PaymentMethod).HasMaxLength(50);
                entity.Property(e => e.ReferenceNumber).HasMaxLength(100);

                entity.HasOne(d => d.SupplierInvoice)
                      .WithMany(p => p.SupplierPayments)
                      .HasForeignKey(d => d.SupplierInvoiceId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employee");

                entity.Property(e => e.BaseSalary).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.InsuranceSalary).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.EmployeeCode).HasMaxLength(50);
                entity.Property(e => e.NationalId).HasMaxLength(20);
                entity.Property(e => e.InsuranceNumber).HasMaxLength(50);

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.User)
                      .WithMany()
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.ToTable("Attendance");

                entity.HasIndex(e => new { e.EmployeeId, e.AttendanceDate })
                      .IsUnique()
                      .HasDatabaseName("UQ_Attendance_Employee_Date");

                entity.HasOne(d => d.Employee)
                      .WithMany()
                      .HasForeignKey(d => d.EmployeeId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<LeaveRequest>(entity =>
            {
                entity.ToTable("LeaveRequest");

                entity.HasIndex(e => new { e.EmployeeId, e.Status })
                      .HasDatabaseName("IX_LeaveRequest_Employee_Status");

                entity.HasOne(d => d.Employee)
                      .WithMany()
                      .HasForeignKey(d => d.EmployeeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.ReviewedByUser)
                      .WithMany()
                      .HasForeignKey(d => d.ReviewedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PayrollSlip>(entity =>
            {
                entity.ToTable("PayrollSlip");

                entity.Property(e => e.BaseSalary).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.AutoDeductionAmount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.ExtraDeductions).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.NetSalary).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.InsuranceEmployeeShare).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.InsuranceEmployerShare).HasColumnType("decimal(18, 2)");

                entity.HasIndex(e => new { e.EmployeeId, e.Year, e.Month })
                      .IsUnique()
                      .HasDatabaseName("UQ_PayrollSlip_Employee_Month_Year");

                entity.HasOne(d => d.Employee)
                      .WithMany()
                      .HasForeignKey(d => d.EmployeeId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ExpenseTransaction>(entity =>
            {
                entity.ToTable("ExpenseTransaction");

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.ReceiptNumber).HasMaxLength(100);
                entity.Property(e => e.PaymentMethod).HasMaxLength(50);

                entity.HasIndex(e => new { e.HealthEntityId, e.ExpenseDate })
                      .HasDatabaseName("IX_ExpenseTransaction_Entity_Date");

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(d => d.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ClinicServicePrice>(entity =>
            {
                entity.ToTable("ClinicServicePrice");

                entity.Property(e => e.Name).HasMaxLength(300);
                entity.Property(e => e.NameAr).HasMaxLength(300);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.DescriptionAr).HasMaxLength(1000);
                entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");

                entity.HasIndex(e => new { e.DoctorId, e.HealthEntityId, e.IsActive })
                      .HasDatabaseName("IX_ClinicServicePrice_Doctor_Entity");

                entity.HasOne(d => d.Doctor)
                      .WithMany()
                      .HasForeignKey(d => d.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.HealthEntity)
                      .WithMany()
                      .HasForeignKey(d => d.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Hospital_Owner>(entity =>
            {
                entity.ToTable("Hospital_Owner");
            });

            modelBuilder.Entity<Hospital_Info>(entity =>
            {
                entity.ToTable("Hospital_Info");

                entity.HasOne(h => h.Owner)
                      .WithMany()
                      .HasForeignKey(h => h.OwnerID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(h => h.HealthEntity)
                      .WithMany()
                      .HasForeignKey(h => h.HealthEntityId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
