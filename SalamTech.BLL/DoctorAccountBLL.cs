using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using Localization;
using System.Text;
using System.Threading.Tasks;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.Patient;
using SalamTech.DTO.Appointment;

namespace SalamTech.BLL
{
    public class DoctorAccountBLL : BaseBLL, IDoctorAccountBLL
    {
        private IRepository<Doctor> _doctorRepository;
        private IRepository<HealthEntity> _healthEntityrepository;


        private IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private IRepository<Clinic_Package_History> _historyRepository;
        private IRepository<V_CurrentClinicPackages> _CurrentRepository;
        private IRepository<Package> _packageRepository;
        private IRepository<V_Packages> _VPackagesRepository;
        private IRepository<Area_Package> _areapackageRepository;
        private IRepository<PatientAppointment> _patientAppointmentRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public DoctorAccountBLL(IRepository<Clinic_Package_History> historyRepository,
            IRepository<V_CurrentClinicPackages> CurrentRepository,
            IRepository<V_Packages> V_PackagesRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<Package> packageRepository,
            IRepository<Area_Package> areapackageRepository

            , IRepository<HealthEntityDoctor> healthEntityDoctorRepository
            , IRepository<HealthEntity> healthEntityrepository,
         IRepository<PatientAppointment> patientAppointmentRepository,

        IMapper mapper,
            IUnitOfWork unitOfWork) : base(mapper)
        {
            _historyRepository = historyRepository;
            _CurrentRepository = CurrentRepository;
            _VPackagesRepository = V_PackagesRepository;
            _doctorRepository = doctorRepository;
            _packageRepository = packageRepository;
            _areapackageRepository = areapackageRepository;

            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _healthEntityrepository = healthEntityrepository;
            _patientAppointmentRepository = patientAppointmentRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }



        public async Task<IResponse<PackageDTO>> GetClinicPackage(int ClinicID, int month, int year, string lang)
        {
            var response = new Response<PackageDTO>();
            var packages = new PackageDTO();
            var clinic = _healthEntityrepository.Where(a => a.Id == ClinicID).FirstOrDefault();
            if (clinic == null)
            {
                response.Message = "Invalid Clinic";
                response.Success = false;
            }
            else
            {
                var clinicDTO = _mapper.Map<GetDoctorClinicDto>(clinic, opts => opts.Items["Lang"] = lang);
                var doctor = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == ClinicID).FirstOrDefault().Doctor;




                var docDTO = _mapper.Map<GetDoctorDto>(doctor, opts => opts.Items["Lang"] = lang);

                packages.AreaName = clinicDTO.AreaName;
                packages.CityName = clinicDTO.CityName;
                packages.Month = month;
                packages.Year = year;
                packages.SpecName = docDTO.SpecialistName;
                packages.PackageID = clinicDTO.Area_PackageID;
                if (clinicDTO.Area_PackageID != null)
                {
                    var Araepackage = _areapackageRepository.Where(a => a.Id == clinicDTO.Area_PackageID).FirstOrDefault();
                    var Package = _packageRepository.Where(a => a.Id == Araepackage.PackageID).FirstOrDefault();
                    if (Package != null)
                    {
                        if (lang == "en")
                        {
                            packages.Packagename = Package.Name;
                        }
                        else
                        {
                            packages.Packagename = Package.NameAr;
                        }
                        //packages.Packagename = Package.Name;
                        packages.PackagePrice = Araepackage.Price;
                        packages.Package_inclinic_insurance = Package.inclinic_insurance_Petients;
                        packages.Package_inclinic_patient = Package.inclinic_patients;
                        packages.Package_teleconsultation = Package.tele_consultations;
                        packages.Extra_inclinic_insurancePrice = Araepackage.Extra_inclinic_insurance_Price;
                        packages.Extra_inclinic_patientPrice = Araepackage.Extra_inclinic_patientPrice;
                        packages.Extra_teleconsultationPrice = Araepackage.Extra_teleconsultationPrice;
                        packages.PackageCashBackValue = Package.cashback_on_repeat_patient;
                    }
                }
                var CompleteAppointments = _patientAppointmentRepository.Where(a =>  a.IsCompleted.Value == true &&
                  a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == ClinicID
                 ).ToList();
                var MonthAppointments = _patientAppointmentRepository.Where(a => a.AppointmentDate.Month == month
                   && a.AppointmentDate.Year == year && a.IsCompleted.Value == true &&
                   a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == ClinicID
                  ).ToList();

                //var OldAppointments = _patientAppointmentRepository.Where(a => a.AppointmentDate.Month != month
                //  && a.IsCompleted.Value == true &&
                // a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == ClinicID
                //);
                int CashBack = 0;
                List<int> CashBackpatients= new List<int>();    
                foreach (var item in MonthAppointments)
                {
                    var patientCompleteAppointments =
                          CompleteAppointments.Where(a => a.PatientId == item.PatientId && a.Id != item.Id &&
                          a.AppointmentDate.AddYears(1) > DateTime.Now);

                    if (patientCompleteAppointments.Count() > 0)
                    {
                        if (item.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 1)
                        {
                            CashBack += 1;
                            CashBackpatients.Add(item.PatientId);
                        }
                    }


                }
                var CalcAppointments = MonthAppointments.Where(p => !CashBackpatients.Contains(p.PatientId) );
               // var CashBackAppointments = Allappointments.Where(p => appointments.Any(o => p.PatientId == o.PatientId));
                packages.CashBack_Patient_Count = CashBack; 
                packages.Complete_inclinic_insurance = MonthAppointments.Where(a => a.Patient_InsuranceID != null
                 && a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 1
                ).Count();
                var insuranceappointment = MonthAppointments.Where(a => a.Patient_InsuranceID != null
                 && a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 1
                ).ToList();
                packages.insuranceAppointments = _mapper.Map<List<DoctorSearchAppointmentOutPutDto>>
                    (insuranceappointment, opts => opts.Items["Lang"] = lang);


                packages.Complete_inclinic_patientCount = CalcAppointments.Where(a => a.Patient_InsuranceID == null
                 && a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 1
                ).Count();
                var inclinicappointments = MonthAppointments.Where(a => a.Patient_InsuranceID == null
                  && a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 1
                ).ToList();
                packages.InclinicAppointments = _mapper.Map<List<DoctorSearchAppointmentOutPutDto>>
                    (inclinicappointments, opts => opts.Items["Lang"] = lang);

                packages.Complete_teleconsultation = MonthAppointments.Where(a => a.Patient_InsuranceID == null
                 && (a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 3
                 || a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 4
                 )
                ).Count();
                var teleApointments = MonthAppointments.Where(a => a.Patient_InsuranceID == null
                  && (a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 3
                  || a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 4
                  )).ToList();
                packages.TeleCommunicationAppointments = _mapper.Map<List<DoctorSearchAppointmentOutPutDto>>
                    (teleApointments, opts => opts.Items["Lang"] = lang);

                packages.DoctorMobile = docDTO.Phone;
                packages.Doctorname = docDTO.FullName;
                packages.DoctornameAr = docDTO.FullNameAr;
                packages.Extra_inclinic_insuranceCount = Math.Max(0, (packages.Complete_inclinic_insurance - packages.Package_inclinic_insurance));
                packages.Extra_inclinic_patientCount = Math.Max(0, (packages.Complete_inclinic_patientCount - packages.Package_inclinic_patient));
                packages.Extra_teleconsultationCount = Math.Max(0, (packages.Complete_teleconsultation - packages.Package_teleconsultation));
               
             var PrevMonth=  _historyRepository.Where(a=>a.ClinicID==ClinicID && a.Month==month-1&& a.Year==year).FirstOrDefault();
                if (PrevMonth != null)
                {
                    packages.PrevMonth_Patient_Count = Math.Max(0, PrevMonth.Complete_inclinic_patientCount - packages.Package_inclinic_patient);

                }
                else
                    packages.PrevMonth_Patient_Count = 0;
                //packages.LastMonth_inclinic_patientCount = 1;
                if (month == DateTime.Now.Month && year == DateTime.Now.Year)
                {
                    //packages.Extra_inclinic_insurancePrice = 20;
                    //packages.Complete_inclinic_insurance = 5;
                    //packages.Complete_inclinic_patientCount = 5;
                    //packages.Complete_teleconsultation = 7;
                    //packages.DoctorMobile = docDTO.Phone;
                    //packages.Extra_inclinic_insuranceCount = 0;
                    //packages.Extra_inclinic_insurancePrice = 30;
                    //packages.Extra_inclinic_patientCount = 0;
                    //packages.Extra_inclinic_patientPrice = 208;
                    //packages.Extra_teleconsultationCount = 0;
                    //packages.Extra_teleconsultationPrice = 50;
                    //packages.LastMonth_inclinic_patientCount = 1;


                }
                else
                {

                }
                response.Data = packages;
                response.Success = true;
            }
            return response;
        }
        public async Task<IResponse<OperationStatues>> AddClinicPackage(int ClinicID, int PackageID)
        {

            var response = new Response<OperationStatues>();


            var clinic = _healthEntityrepository.Where(a => a.Id == ClinicID).FirstOrDefault();
            if (clinic == null)
            {
                response.Message = "Invalid Clinic";
                response.Success = false;
            }
            else
            {
                clinic.Area_PackageID = PackageID;
                _unitOfWork.Commit();

                response.Success = true;
            }
            return response;
        }

        public async Task<IResponse<List<GetPackageDTO>>> getPackagesBySpecAndArea(int specID, int areaID, string lang)
        {
            var packages = _VPackagesRepository.Where(a => a.AreaID == areaID && a.SpecID == specID).ToList();
            var DTO = _mapper.Map<List<GetPackageDTO>>(packages, opts => opts.Items["Lang"] = lang);
            var response = new Response<List<GetPackageDTO>>();
            response.Data = DTO;
            response.Success = true;
            return response;
        }
        public async Task<IResponse<List<GetPackageDTO>>> getOtherPackagesByClinicID(int clinicID, string lang)
        {
            //var response = new Response<GetPackageDTO>();
            var response = new Response<List<GetPackageDTO>>();
            var clinic = _healthEntityrepository.Where(a => a.Id == clinicID).FirstOrDefault();
            if (clinic == null)
            {
                response.Message = "Invalid Clinic";
                response.Success = false;
            }
            else
            {
                var clinicPack = _VPackagesRepository.Where(a => a.PackageID == clinic.Area_PackageID).FirstOrDefault();
                var packages = _VPackagesRepository.Where(a => a.AreaID == clinicPack.AreaID && a.SpecID == clinicPack.SpecID).ToList();
                var DTO = _mapper.Map<List<GetPackageDTO>>(packages, opts => opts.Items["Lang"] = lang);
                foreach (var item in DTO)
                {
                    switch (item.tele_consultations)
                    {
                        default:
                            break;
                    }
                }
                response.Data = DTO;
                response.Success = true;
            }

            return response;
        }

        public async Task<IResponse<OperationStatues>> PayClinicPackage(int ClinicID, int month, int year)
        {
            var response = new Response<OperationStatues>();

            var clinic = _healthEntityrepository.Where(a => a.Id == ClinicID).FirstOrDefault();
            if (clinic == null)
            {
                response.Message = "Invalid Clinic";
                response.Success = false;
                response.Data = new OperationStatues { Statues = true };

                response.MessageCode = 400;

            }
            else
            {
                var clinicPackageHistory = new Clinic_Package_History();
                var Araepackage = _areapackageRepository.Where(a => a.Id == clinic.Area_PackageID).FirstOrDefault();
                var Package = _packageRepository.Where(a => a.Id == Araepackage.PackageID).FirstOrDefault();
                if (Package != null)
                {
                    clinicPackageHistory.Packagename = Package.Name;
                    clinicPackageHistory.PackagePrice = Araepackage.Price;
                    clinicPackageHistory.Package_inclinic_insurance = Package.inclinic_insurance_Petients;
                    clinicPackageHistory.Package_inclinic_patient = Package.inclinic_patients;
                    clinicPackageHistory.Package_teleconsultation = Package.tele_consultations;
                    clinicPackageHistory.Extra_inclinic_insurancePrice = Araepackage.Extra_inclinic_insurance_Price;
                    clinicPackageHistory.Extra_inclinic_patientPrice = Araepackage.Extra_inclinic_patientPrice;
                    clinicPackageHistory.Extra_teleconsultationPrice = Araepackage.Extra_teleconsultationPrice;
                }
                var appointments = _patientAppointmentRepository.Where(a => a.AppointmentDate.Month == month
                     && a.AppointmentDate.Year == year && a.IsCompleted.Value == true &&
                     a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == ClinicID
                    );


                var Complete_inclinic_insurance = appointments.Where(a => a.Patient_InsuranceID != null
                 && a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 1
                ).Count();
                var insuranceappointment = appointments.Where(a => a.Patient_InsuranceID != null
                 && a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 1
                ).ToList();



                var Complete_inclinic_patientCount = appointments.Where(a => a.Patient_InsuranceID == null
                 && a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 1
                ).Count();
                var inclinicappointments = appointments.Where(a => a.Patient_InsuranceID == null
                  && a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 1
                ).ToList();


                var Complete_teleconsultation = appointments.Where(a => a.Patient_InsuranceID == null
                 && (a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 3
                 || a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 4
                 )
                ).Count();
                var teleApointments = appointments.Where(a => a.Patient_InsuranceID == null
                  && (a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 3
                  || a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 4
                  )).ToList();



                clinicPackageHistory.Extra_inclinic_insuranceCount = Math.Max(0, (Complete_inclinic_insurance - clinicPackageHistory.Package_inclinic_insurance));
                clinicPackageHistory.Extra_inclinic_patientCount = Math.Max(0, (Complete_inclinic_patientCount - clinicPackageHistory.Package_inclinic_patient));
                clinicPackageHistory.Extra_teleconsultationCount = Math.Max(0, (Complete_teleconsultation - clinicPackageHistory.Package_teleconsultation));


                _historyRepository.Add(clinicPackageHistory);
                response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.MessageCode = 200;
                response.Message = "";
            }
            return response;
        }
    }
}
