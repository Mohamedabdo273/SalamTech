using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// DTO for Doctors module with API name CustomModule22.
    /// Inherits the legacy doctor DTO to preserve compatibility with existing service code.
    /// </summary>
    public class ZohoRegistrationDoctorDto : ZohoDoctorDto
    {
        [JsonPropertyName("Name")]
        public string NameApi
        {
            get => FirstNameValue;
            set => FirstNameValue = value;
        }

        [JsonPropertyName("Full_Name")]
        public string FullNameApi
        {
            get => FullName;
            set => FullName = value;
        }

        [JsonPropertyName("LastName")]
        public string LastNameApi
        {
            get => LastName;
            set => LastName = value;
        }

        [JsonPropertyName("National_ID")]
        public string NationalIdApi
        {
            get => NationalId;
            set => NationalId = value;
        }

        [JsonPropertyName("Specialty_Name")]
        public string SpecialtyNameApi
        {
            get => SpecialityName;
            set => SpecialityName = value;
        }

        [JsonPropertyName("NickName")]
        public string NickNameApi
        {
            get => NickNameEnglish;
            set => NickNameEnglish = value;
        }

        [JsonPropertyName("Pick_List_1")]
        public string CountryApi
        {
            get => Country;
            set => Country = value;
        }

        [JsonPropertyName("field1")]
        public string NickNameArApi
        {
            get => NickNameArabic;
            set => NickNameArabic = value;
        }

        [JsonPropertyName("field2")]
        public string FullNameArApi
        {
            get => FullNameAr;
            set => FullNameAr = value;
        }

        [JsonPropertyName("field3")]
        public string FirstNameArApi
        {
            get => FirstNameArabic;
            set => FirstNameArabic = value;
        }

        [JsonPropertyName("field4")]
        public string MiddleNameArApi
        {
            get => MiddleNameArabic;
            set => MiddleNameArabic = value;
        }

        [JsonPropertyName("field")]
        public string LastNameArApi
        {
            get => LastNameArabic;
            set => LastNameArabic = value;
        }

        // Lookup matching fields (for resolving IDs from English names only)
        [JsonIgnore]
        public int? CountryId { get; set; }

        [JsonIgnore]
        public int? GenderId { get; set; }

        [JsonIgnore]
        public int? SeniorityLevelId { get; set; }

        [JsonIgnore]
        public int? SpecialtyId { get; set; }
    }

    /// <summary>
    /// DTO for Certificates module with API name CustomModule5.
    /// </summary>
    public class ZohoRegistrationCertificateDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonPropertyName("Certificate_Description")]
        public string CertificateDescription { get; set; }

        [JsonPropertyName("Certificate_Description_Arabic")]
        public string CertificateDescriptionArabic { get; set; }

        [JsonPropertyName("Certificate_Description_Arabic2")]
        public string CertificateDescriptionArabic2 { get; set; }

        [JsonPropertyName("Certificate_Description_Arabic3")]
        public string CertificateDescriptionArabic3 { get; set; }

        [JsonPropertyName("Certificate_Description2")]
        public string CertificateDescription2 { get; set; }

        [JsonPropertyName("Certificate_Description3")]
        public string CertificateDescription3 { get; set; }

        [JsonPropertyName("Certificate_Photo")]
        public object CertificatePhoto { get; set; }

        [JsonPropertyName("Certificate_Photo2")]
        public object CertificatePhoto2 { get; set; }

        [JsonPropertyName("Certificate_Photo3")]
        public object CertificatePhoto3 { get; set; }

        [JsonPropertyName("Owner")]
        public Owner Owner { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; }

        [JsonPropertyName("Certificate_Title_Arabic")]
        public string CertificateTitleArabic { get; set; }

        [JsonPropertyName("Certificate_Title_Arabic2")]
        public string CertificateTitleArabic2 { get; set; }

        [JsonPropertyName("Certificate_Title_Arabic3")]
        public string CertificateTitleArabic3 { get; set; }

        [JsonPropertyName("Certificate_Title2")]
        public string CertificateTitle2 { get; set; }

        [JsonPropertyName("Certificate_Title3")]
        public string CertificateTitle3 { get; set; }

        [JsonPropertyName("Connected_To__s")]
        public object ConnectedTo { get; set; }

        [JsonPropertyName("Created_By")]
        public User CreatedBy { get; set; }

        [JsonPropertyName("Doctors_Name")]
        public object DoctorsName { get; set; }

        [JsonPropertyName("Email")]
        public string Email { get; set; }

        [JsonPropertyName("Email_Opt_Out")]
        public bool? EmailOptOut { get; set; }

        [JsonPropertyName("Modified_By")]
        public User ModifiedBy { get; set; }

        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; }

        [JsonPropertyName("Secondary_Email")]
        public string SecondaryEmail { get; set; }

        [JsonPropertyName("Tag")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string Tag { get; set; }

        [JsonPropertyName("Year")]
        public object Year { get; set; }

        [JsonPropertyName("Year2")]
        public object Year2 { get; set; }

        [JsonPropertyName("Year3")]
        public object Year3 { get; set; }

        // New certificate module stage field used to sync local Doctor.StatusId.
        [JsonPropertyName("Doctor_Stage1")]
        public string DoctorStage1 { get; set; }

        // Backward-compatible fallback in case some environments still expose the old API name.
        [JsonPropertyName("Doctor_Stage")]
        public string DoctorStage { get; set; }
    }

    
    public class ZohoClinicRegistrationDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Appartment_Number")]
        public object AppartmentNumber { get; set; }

        [JsonPropertyName("Appartment")]
        public object Appartment { get; set; }

        [JsonPropertyName("Owner")]
        public object Owner { get; set; }

        [JsonPropertyName("Area")]
        public object Area { get; set; }

        [JsonPropertyName("Building")]
        public string Building { get; set; }

        [JsonPropertyName("Building1")]
        public object Building1 { get; set; }

        [JsonPropertyName("City")]
        public object City { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; }

        [JsonPropertyName("Connected_To__s")]
        public object ConnectedTo { get; set; }

        [JsonPropertyName("Created_By")]
        public object CreatedBy { get; set; }

        [JsonPropertyName("Doctor_Nme")]
        public object DoctorNme { get; set; }

        [JsonPropertyName("Email")]
        public string Email { get; set; }

        [JsonPropertyName("Email_Opt_Out")]
        public bool? EmailOptOut { get; set; }

        [JsonPropertyName("Feature")]
        public object Feature { get; set; }

        [JsonPropertyName("FixedFee")]
        public string FixedFee { get; set; }

        [JsonPropertyName("Floor")]
        public object Floor { get; set; }

        [JsonPropertyName("Formula_8")]
        public object FullAddress { get; set; }

        [JsonPropertyName("Insurance_Companies")]
        public object InsuranceCompanies { get; set; }

        [JsonPropertyName("Land_Line")]
        public string LandLine { get; set; }

        [JsonPropertyName("Land_Line_2")]
        public string LandLine2 { get; set; }

        [JsonPropertyName("Land_Mark")]
        public string LandMark { get; set; }

        [JsonPropertyName("Modified_By")]
        public object ModifiedBy { get; set; }

        [JsonPropertyName("Phone_1")]
        public string Phone1 { get; set; }

        [JsonPropertyName("Phone_Number_2")]
        public string Phone2 { get; set; }

        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; }

        [JsonPropertyName("Secondary_Email")]
        public string SecondaryEmail { get; set; }

        [JsonPropertyName("Service")]
        public object Service { get; set; }

        [JsonPropertyName("Street")]
        public string Street { get; set; }

        [JsonPropertyName("Street1")]
        public object Street1 { get; set; }

        [JsonPropertyName("Tag")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string Tag { get; set; }

        [JsonPropertyName("field6")]
        public string ClinicNameAr { get; set; }

        [JsonPropertyName("field5")]
        public object ServicesAr { get; set; }

        [JsonPropertyName("field9")]
        public object FloorAr { get; set; }

        [JsonPropertyName("field")]
        public object InsuranceCompaniesAr { get; set; }

        [JsonPropertyName("field15")]
        public object FullAddressAr { get; set; }

        [JsonPropertyName("field11")]
        public object GovernorateAr { get; set; }

        [JsonPropertyName("field10")]
        public object CityAr { get; set; }

        [JsonPropertyName("field3")]
        public object FeaturesAr { get; set; }

        [JsonPropertyName("field2")]
        public string FixedFeeAr { get; set; }

        [JsonPropertyName("field8")]
        public string StreetAr { get; set; }

        [JsonPropertyName("field13")]
        public object StreetArFormula { get; set; }

        [JsonPropertyName("field4")]
        public object AppartmentNumberAr { get; set; }

        [JsonPropertyName("field14")]
        public object AppartmentNumberArFormula { get; set; }

        [JsonPropertyName("field7")]
        public string BuildingAr { get; set; }

        [JsonPropertyName("field12")]
        public object BuildingArFormula { get; set; }

        [JsonPropertyName("field1")]
        public string LandmarkAr { get; set; }
    }
}

