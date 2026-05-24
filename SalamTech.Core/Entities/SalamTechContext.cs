using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class SalamTechContext : DbContext
    {
        public SalamTechContext()
        {
        }

        public SalamTechContext(DbContextOptions<SalamTechContext> options)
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
        public virtual DbSet<DoctorSubSpecialist> DoctorSubSpecialists { get; set; }
        public virtual DbSet<DoctorWorkingDay> DoctorWorkingDays { get; set; }
        public virtual DbSet<DoctorWorkingDayTime> DoctorWorkingDayTimes { get; set; }
        public virtual DbSet<FamilyRelation> FamilyRelations { get; set; }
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
        public virtual DbSet<HomeVisit> HomeVisits { get; set; }
        public virtual DbSet<LegalDocumentType> LegalDocumentTypes { get; set; }
        public virtual DbSet<MaritalStatue> MaritalStatues { get; set; }
        public virtual DbSet<MedicalExaminationType> MedicalExaminationTypes { get; set; }
        public virtual DbSet<NursingService> NursingServices { get; set; }
        public virtual DbSet<MobileClinicForm> MobileClinicForms { get; set; }
        public virtual DbSet<MobileClinicConfirmationForm> MobileClinicConfirmationForms { get; set; }
        public virtual DbSet<MilitaryStatus> MilitaryStatuses { get; set; }
        public virtual DbSet<Patient> Patients { get; set; }
        public virtual DbSet<PatientAddress> PatientAddresses { get; set; }
        public virtual DbSet<PatientAppointment> PatientAppointments { get; set; }
        public virtual DbSet<PatientFamily> PatientFamilies { get; set; }
        public virtual DbSet<PatientFavoirtDoctor> PatientFavoirtDoctors { get; set; }
        public virtual DbSet<PatientPhone> PatientPhones { get; set; }
        public virtual DbSet<PatientWallet> PatientWallets { get; set; }
        public virtual DbSet<SeniorityLevel> SeniorityLevels { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<ServicePhase2> ServicePhase2s { get; set; }
        public virtual DbSet<ServiceSpecialist> ServiceSpecialists { get; set; }
        public virtual DbSet<Specialist> Specialists { get; set; }
        public virtual DbSet<Status> Statuses { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserType> UserTypes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder
                    .UseLazyLoadingProxies()
                    .UseSqlServer(
                        "Server=.;Database=SalamTechDB;Trusted_Connection=True;",
                        sql =>
                        {
                            sql.EnableRetryOnFailure(
                                maxRetryCount: 5,
                                maxRetryDelay: TimeSpan.FromSeconds(10),
                                errorNumbersToAdd: null);
                            sql.CommandTimeout(120);
                        }
                    );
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

                entity.Property(e => e.Birthday).HasColumnType("date");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.DoctorInfo).HasMaxLength(1000);

                entity.Property(e => e.DoctorInfoAr).HasMaxLength(1000);

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.FullNameAr)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.Image)
                    .IsRequired()
                    .HasMaxLength(500);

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

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.DescriptionAr)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.DocumentUrl)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Code)
                    .HasMaxLength(50);

                entity.Property(e => e.ZohoCertificateId)
                    .HasMaxLength(100);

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

                entity.Property(e => e.DocumentUrl)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.DoctorDocuments)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoctorDocument_Doctor");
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

                entity.Property(e => e.DurationMedicalExamination).HasColumnType("decimal(4, 2)");

                entity.Property(e => e.Fees).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.DoctorWorkingDay)
                    .WithMany(p => p.DoctorWorkingDayTimes)
                    .HasForeignKey(d => d.DoctorWorkingDayId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Table_2_MedicalServiceBranchDoctorWorkingDay");
            });

            modelBuilder.Entity<FamilyRelation>(entity =>
            {
                entity.ToTable("FamilyRelation");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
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

                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Latitude).HasMaxLength(150);

                entity.Property(e => e.Logo)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Longitude).HasMaxLength(150);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.HealthEntityType)
                    .WithMany(p => p.HealthEntities)
                    .HasForeignKey(d => d.HealthEntityTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MedicalCenterBranch_MedicalCenterType");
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

            modelBuilder.Entity<HomeVisit>(entity =>
            {
                entity.ToTable("HomeVisit");

                entity.Property(e => e.Comment).HasMaxLength(1000);

                entity.HasOne(d => d.Day)
                    .WithMany(p => p.HomeVisits)
                    .HasForeignKey(d => d.DayId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_HomeVisit_Day");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.HomeVisits)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_HomeVisit_Doctor");

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.HomeVisits)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_HomeVisit_Patient");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.HomeVisits)
                    .HasForeignKey(d => d.StatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_HomeVisit_Status");
            });

            modelBuilder.Entity<LegalDocumentType>(entity =>
            {
                entity.ToTable("LegalDocumentType");

                entity.Property(e => e.Id).ValueGeneratedNever();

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

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameAr)
                    .IsRequired()
                    .HasMaxLength(50);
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

            modelBuilder.Entity<Patient>(entity =>
            {
                entity.ToTable("Patient");

                entity.Property(e => e.Birthdate).HasColumnType("date");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("date")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.Hight).HasColumnType("decimal(4, 2)");

                entity.Property(e => e.Weight).HasColumnType("decimal(4, 2)");

                entity.HasOne(d => d.BloodType)
                    .WithMany(p => p.Patients)
                    .HasForeignKey(d => d.BloodTypeId)
                    .HasConstraintName("FK_Patient_BloodType");

                entity.HasOne(d => d.Gender)
                    .WithMany(p => p.Patients)
                    .HasForeignKey(d => d.GenderId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Patient_Gender");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Patients)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Patient_User");
            });

            modelBuilder.Entity<PatientAddress>(entity =>
            {
                entity.ToTable("PatientAddress");

                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasMaxLength(400);

                entity.Property(e => e.BlockNo).HasMaxLength(50);

                entity.Property(e => e.FloorNo).HasMaxLength(50);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.Area)
                    .WithMany(p => p.PatientAddresses)
                    .HasForeignKey(d => d.AreaId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientAddress_Area");

                entity.HasOne(d => d.City)
                    .WithMany(p => p.PatientAddresses)
                    .HasForeignKey(d => d.CityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientAddress_City");

                entity.HasOne(d => d.Country)
                    .WithMany(p => p.PatientAddresses)
                    .HasForeignKey(d => d.CountryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientAddress_Country");

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.PatientAddresses)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientAddress_Patient");
            });

            modelBuilder.Entity<PatientAppointment>(entity =>
            {
                entity.ToTable("PatientAppointment");

                entity.Property(e => e.CancelReason).HasMaxLength(300);

                entity.Property(e => e.Comment).HasMaxLength(1000);

                entity.Property(e => e.Fees).HasColumnType("decimal(18, 4)");

                entity.HasOne(d => d.CancelByNavigation)
                    .WithMany(p => p.PatientAppointments)
                    .HasForeignKey(d => d.CancelBy)
                    .HasConstraintName("FK_PatientAppointment_User");

                entity.HasOne(d => d.DoctorWorkingDayTime)
                    .WithMany(p => p.PatientAppointments)
                    .HasForeignKey(d => d.DoctorWorkingDayTimeId)
                    .HasConstraintName("FK_PatientAppointment_DoctorWorkingDayTime");

                entity.HasOne(d => d.MedicalServiceClinicServiceDayTime)
                    .WithMany(p => p.PatientAppointments)
                    .HasForeignKey(d => d.MedicalServiceClinicServiceDayTimeId)
                    .HasConstraintName("FK_PatientAppointment_MedicalCenterWorkingDayTime");

                entity.HasOne(d => d.PatientFamily)
                    .WithMany(p => p.PatientAppointments)
                    .HasForeignKey(d => d.PatientFamilyId)
                    .HasConstraintName("FK_PatientAppointment_PatientFamily");

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.PatientAppointments)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientAppointment_Patient");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.PatientAppointments)
                    .HasForeignKey(d => d.StatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientAppointment_Status");
            });

            modelBuilder.Entity<PatientFamily>(entity =>
            {
                entity.ToTable("PatientFamily");

                entity.Property(e => e.Birthdate).HasColumnType("date");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.FamilyRelation)
                    .WithMany(p => p.PatientFamilies)
                    .HasForeignKey(d => d.FamilyRelationId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientFamily_FamilyRelation");

                entity.HasOne(d => d.Gender)
                    .WithMany(p => p.PatientFamilies)
                    .HasForeignKey(d => d.GenderId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientFamily_Gender");

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.PatientFamilies)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientFamily_Patient");
            });

            modelBuilder.Entity<PatientFavoirtDoctor>(entity =>
            {
                entity.ToTable("PatientFavoirtDoctor");

                entity.Property(e => e.Comment).HasMaxLength(500);

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.PatientFavoirtDoctors)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientFavoirtDoctor_Doctor");

                entity.HasOne(d => d.PatientNavigation)
                    .WithMany(p => p.PatientFavoirtDoctors)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientFavoirtDoctor_PatientFavoirtDoctor");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.PatientFavoirtDoctors)
                    .HasForeignKey(d => d.StatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientFavoirtDoctor_Status");
            });

            modelBuilder.Entity<PatientPhone>(entity =>
            {
                entity.ToTable("PatientPhone");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.PatientPhones)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PatientPhone_Patient");
            });

            modelBuilder.Entity<PatientWallet>(entity =>
            {
                entity.ToTable("PatientWallet");

                entity.Property(e => e.Balance).HasColumnType("decimal(18, 4)");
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

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(250);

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

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
