using AutoMapper;
using Localization;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Extensions;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.DoctorDashboard;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class DoctorDashboardBLL : IDoctorDashboardBLL
    {

        private IRepository<PatientAppointment> _patientAppointmentRepository;
        private IRepository<MedicalExaminationType> _medicalExaminationTypeRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDoctorBLL _doctorBLL;
        private readonly IMapper _mapper;
        private IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private IRepository<Doctor> _doctorRepository;
        private IRepository<Notifications> _notificationsRepository;
        private IRepository<Poly_owner> _Poly_ownerRepository;
        private IRepository<Poly_info> _Poly_infoRepository;
        private IRepository<HealthEntity> _HealthEntityRepository;
        public DoctorDashboardBLL(IUnitOfWork unitOfWork, IMapper mapper, IDoctorBLL doctorBLL,
            IRepository<MedicalExaminationType> medicalExaminationTypeRepository,
            IRepository<PatientAppointment> patientAppointmentRepository,
                        IRepository<HealthEntityDoctor> healthEntityDoctorRepository, 
                        IRepository<Notifications> notificationsRepository,
                    IRepository<Poly_owner> Poly_ownerRepository,
                    IRepository<Poly_info> Poly_infoRepository,
                    IRepository<HealthEntity> HealthEntityRepository,
                    IRepository<Doctor> doctorRepository


            )
        {

            _unitOfWork = unitOfWork;
            _doctorBLL = doctorBLL;
            _mapper = mapper;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _medicalExaminationTypeRepository = medicalExaminationTypeRepository;
            _patientAppointmentRepository = patientAppointmentRepository;
            _Poly_ownerRepository = Poly_ownerRepository;
            _Poly_infoRepository = Poly_infoRepository;
            _HealthEntityRepository = HealthEntityRepository;
            _notificationsRepository = notificationsRepository;
            _doctorRepository = doctorRepository;
        }


        private string UpdateImagePath(string imagePath)
        {
            return ImagePathHelper.ToBlobImageUrl(imagePath);
        }

        public async Task<IResponse<GetDoctorDashboardDto>> GetDoctorDashboard(int userId, DateTime DateFrom, DateTime DateTo, int clinicID, string lang)
        {
            var response = new Response<GetDoctorDashboardDto>();


            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);

            if (doctorId != null)
            {
                var medicalExaminationTypes = _medicalExaminationTypeRepository.GetAll();
                var data = await _patientAppointmentRepository.Where(sa => sa.DoctorId == doctorId &&
                sa.DoctorWorkingDayTime != null && sa.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType != null
                && sa.AppointmentDate.Date >= DateFrom.Date && sa.AppointmentDate.Date <= DateTo.Date
                ).ToListAsync();
                var ret = new GetDoctorDashboardDto();


                if (clinicID == 0)
                {
                    ret.ClinicId = clinicID;
                    ret.TodayAppointmentCount = data.Where(a => a.AppointmentDate.Date >= DateFrom && a.AppointmentDate.Date <= DateTo).Count();
                    ret.TotalAppointmentCount = data.Where(s => s.AppointmentDate.Date >= DateFrom && s.AppointmentDate.Date <= DateTo
                    && (s.IsCancel == true || s.IsNoShow.Value == true || s.IsCompleted.Value == true)
                    ).Count();
                    ret.UpComingAppointmentCount = Convert.ToInt32(ret.TodayAppointmentCount - ret.TotalAppointmentCount);

                    if (lang == "ar")
                    {
                        ret.getMedicalEximationListDtos = data.Where(s => s.AppointmentDate.Date >= DateFrom && s.AppointmentDate.Date <= DateTo).GroupBy(r => new
                        {
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr

                                            ,
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id
                                                ,
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image


                        })
                                              .Select(r => new GetMedicalEximationListDto
                                              {
                                                  MedicalTypeName = r.Key.NameAr,
                                                  MedicalTypeId = r.Key.Id,
                                                  MedicalTypeCount = r.Count(),
                                                  //   ClinicId=r.Key.ClinicId,
                                                  Image = UpdateImagePath(r.Key.Image)

                                              }).ToList();
                    }
                    else
                    {
                        ret.getMedicalEximationListDtos = data.Where(s => s.AppointmentDate.Date >= DateFrom && s.AppointmentDate.Date <= DateTo).GroupBy(r => new
                        {
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name

                                        ,
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id
                                            ,
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image


                        })
                                          .Select(r => new GetMedicalEximationListDto
                                          {
                                              MedicalTypeName = r.Key.Name,
                                              MedicalTypeId = r.Key.Id,
                                              MedicalTypeCount = r.Count(),
                                                //   ClinicId=r.Key.ClinicId,
                                                Image = UpdateImagePath(r.Key.Image)

                                          }).ToList();
                    }
                }

                else
                {
                    var clinicdata = data.Where(a => a.DoctorWorkingDayTime != null && a.DoctorWorkingDayTime.DoctorWorkingDay != null
                    && a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null

                  && a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicID);
                    //if (c == clinicdata)
                    //{

                    ret.ClinicId = clinicID;
                    ret.TodayAppointmentCount = clinicdata.Where(a => a.AppointmentDate.Date >= DateFrom && a.AppointmentDate.Date <= DateTo).Count();
                    ret.TotalAppointmentCount = clinicdata.Where(s => s.AppointmentDate.Date >= DateFrom && s.AppointmentDate.Date <= DateTo
                      && (s.IsCancel == true || s.IsNoShow.Value == true || s.IsCompleted.Value == true)
                    ).Count();
                    ret.UpComingAppointmentCount = Convert.ToInt32(ret.TodayAppointmentCount - ret.TotalAppointmentCount);
                    // var c = _patientAppointmentRepository.GetAll().Where(s => s.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId==clinicID);
                    if (lang == "ar")
                    {


                        ret.getMedicalEximationListDtos = clinicdata.GroupBy(r => new
                        {
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr
                                          ,
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id
                                              ,
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image


                        })
                                            .Select(r => new GetMedicalEximationListDto
                                            {
                                                MedicalTypeName = r.Key.NameAr,
                                                MedicalTypeId = r.Key.Id,
                                                MedicalTypeCount = r.Count(),
                                                //   ClinicId=r.Key.ClinicId,
                                                Image = r.Key.Image

                                            }).ToList();
                        // }
                        //else{
                        //    response.Success = false;
                        //    response.Message = ErrorMessage.CreateDoctorProfileFirst;
                        //    response.MessageCode = 400;
                        //}
                    }
                    else
                    {


                        ret.getMedicalEximationListDtos = clinicdata.GroupBy(r => new
                        {
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name
                                        ,
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id
                                            ,
                            r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image


                        })
                                          .Select(r => new GetMedicalEximationListDto
                                          {
                                              MedicalTypeName = r.Key.Name,
                                              MedicalTypeId = r.Key.Id,
                                              MedicalTypeCount = r.Count(),
                                                //   ClinicId=r.Key.ClinicId,
                                                Image = r.Key.Image

                                          }).ToList();
                        // }
                        //else{
                        //    response.Success = false;
                        //    response.Message = ErrorMessage.CreateDoctorProfileFirst;
                        //    response.MessageCode = 400;
                        //}
                    }
                }
                if (ret.getMedicalEximationListDtos == null)
                    ret.getMedicalEximationListDtos = new List<GetMedicalEximationListDto>();
                if (lang == "ar")
                {
                    foreach (var item in medicalExaminationTypes)
                    {
                        if (!ret.getMedicalEximationListDtos.Any(a => a.MedicalTypeId == item.Id))
                        {
                            var types = new GetMedicalEximationListDto();
                            types.MedicalTypeId = item.Id;
                            types.MedicalTypeCount = 0;
                            types.MedicalTypeName = item.NameAr;
                            types.Image = UpdateImagePath(item.Image);
                            ret.getMedicalEximationListDtos.Add(types);
                        }
                    }
                }
                else
                {
                    foreach (var item in medicalExaminationTypes)
                    {
                        if (!ret.getMedicalEximationListDtos.Any(a => a.MedicalTypeId == item.Id))
                        {
                            var types = new GetMedicalEximationListDto();
                            types.MedicalTypeId = item.Id;
                            types.MedicalTypeCount = 0;
                            types.MedicalTypeName = item.Name;
                            types.Image = UpdateImagePath(item.Image);
                            ret.getMedicalEximationListDtos.Add(types);
                        }
                    }
                }
                var lst = ret.getMedicalEximationListDtos;
                lst = lst.OrderBy(a => a.MedicalTypeId).ToList();
                ret.getMedicalEximationListDtos = lst;
                var doctorClinics = await _healthEntityDoctorRepository.Where(doc => doc.Doctor.UserId == userId).Select(doc => doc.HealthEntity).ToListAsync();
                var dto = _mapper.Map<List<GetDoctorClinicDto>>(doctorClinics, opts => opts.Items["Lang"] = lang);
                ret.Clinics = dto;
                ret.Notification_Count = _notificationsRepository.Where(a => a.IsSeen == false && a.UserID == userId).Count();
                response.Data = ret;

            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;
        }
        public async Task<IResponse<GetDoctorDashboardDto>> GetPolyClinicDashboard( int PolyInfoID, int? DoctorID, DateTime DateFrom, DateTime DateTo, int? clinicID, string lang)
        {
            var response = new Response<GetDoctorDashboardDto>();


            var doctorId = DoctorID;


            
                var medicalExaminationTypes = _medicalExaminationTypeRepository.GetAll();
                 
                var ret = new GetDoctorDashboardDto();
            var App = from app in _patientAppointmentRepository.Where(sa => sa.AppointmentDate.Date >= DateFrom.Date && sa.AppointmentDate.Date <= DateTo.Date)
                      join doc in _doctorRepository.GetAll() on app.DoctorId equals doc.Id
                      join hd in _healthEntityDoctorRepository.GetAll() on doc.Id equals hd.DoctorId
                      join h in _HealthEntityRepository.Where(a => a.Poly_infoID == PolyInfoID) 
                      on hd.HealthEntityId equals h.Id
                      select new {app,doc,h,hd }
                       
                      ;
            if (clinicID.HasValue)
                App = App.Where(a => a.h.Id == clinicID.Value);
            if(doctorId.HasValue)
                App = App.Where(a => a.doc.Id == doctorId.Value);
            var clinics = _HealthEntityRepository.Where(a => a.Poly_infoID == PolyInfoID);
          
         
                
                    //ret.ClinicId = clinicID;
                    ret.TodayAppointmentCount = App.Where(a => a.app.AppointmentDate.Date >= DateFrom && a.app.AppointmentDate.Date <= DateTo).Count();
                    ret.TotalAppointmentCount = App.Where(s => s.app.AppointmentDate.Date >= DateFrom && s.app.AppointmentDate.Date <= DateTo
                    && (s.app.IsCancel == true || s.app.IsNoShow.Value == true || s.app.IsCompleted.Value == true)
                    ).Count();
                    ret.UpComingAppointmentCount = Convert.ToInt32(ret.TodayAppointmentCount - ret.TotalAppointmentCount);

                    if (lang == "ar")
                    {
                        ret.getMedicalEximationListDtos = App.Where(s => s.app.AppointmentDate.Date >= DateFrom 
                        && s.app.AppointmentDate.Date <= DateTo).GroupBy(r => new
                        {
                            r.app. DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr                                 ,
                            r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id
                                                ,
                            r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image


                        })
                                              .Select(r => new GetMedicalEximationListDto
                                              {
                                                  MedicalTypeName = r.Key.NameAr,
                                                  MedicalTypeId = r.Key.Id,
                                                  MedicalTypeCount = r.Count(),
                                                  //   ClinicId=r.Key.ClinicId,
                                                  Image = UpdateImagePath(r.Key.Image)

                                              }).ToList();
                    }
                    else
                    {
                        ret.getMedicalEximationListDtos = App.Where(s => s.app.AppointmentDate.Date >= DateFrom && s.app.AppointmentDate.Date <= DateTo).GroupBy(r => new
                        {
                            r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name

                                        ,
                            r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id
                                            ,
                            r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image


                        })
                                          .Select(r => new GetMedicalEximationListDto
                                          {
                                              MedicalTypeName = r.Key.Name,
                                              MedicalTypeId = r.Key.Id,
                                              MedicalTypeCount = r.Count(),
                                              //   ClinicId=r.Key.ClinicId,
                                              Image = r.Key.Image

                                          }).ToList();
                    }
                 

              
                if (ret.getMedicalEximationListDtos == null)
                    ret.getMedicalEximationListDtos = new List<GetMedicalEximationListDto>();
                if (lang == "ar")
                {
                    foreach (var item in medicalExaminationTypes)
                    {
                        if (!ret.getMedicalEximationListDtos.Any(a => a.MedicalTypeId == item.Id))
                        {
                            var types = new GetMedicalEximationListDto();
                            types.MedicalTypeId = item.Id;
                            types.MedicalTypeCount = 0;
                            types.MedicalTypeName = item.NameAr;
                            types.Image = UpdateImagePath(item.Image);
                            ret.getMedicalEximationListDtos.Add(types);
                        }
                    }
                }
                else
                {
                    foreach (var item in medicalExaminationTypes)
                    {
                        if (!ret.getMedicalEximationListDtos.Any(a => a.MedicalTypeId == item.Id))
                        {
                            var types = new GetMedicalEximationListDto();
                            types.MedicalTypeId = item.Id;
                            types.MedicalTypeCount = 0;
                            types.MedicalTypeName = item.Name;
                            types.Image = UpdateImagePath(item.Image);
                            ret.getMedicalEximationListDtos.Add(types);
                        }
                    }
                }
                var lst = ret.getMedicalEximationListDtos;
                lst = lst.OrderBy(a => a.MedicalTypeId).ToList();
                ret.getMedicalEximationListDtos = lst;
                //var doctorClinics = await _healthEntityDoctorRepository.Where(doc => doc.Doctor.UserId == userId).Select(doc => doc.HealthEntity).ToListAsync();
                //var dto = _mapper.Map<List<GetDoctorClinicDto>>(doctorClinics, opts => opts.Items["Lang"] = lang);
                //ret.Clinics = dto;
                //ret.Notification_Count = _notificationsRepository.Where(a => a.IsSeen == false && a.UserID == userId).Count();
                response.Data = ret;

           
            return response;
        }

        public async Task<IResponse<GetDoctorDashboardDto>> GetHospitalDashboard(int HospitalInfoID, int? DoctorID, DateTime DateFrom, DateTime DateTo, int? clinicID, string lang)
        {
            var response = new Response<GetDoctorDashboardDto>();

            var medicalExaminationTypes = _medicalExaminationTypeRepository.GetAll();
            var ret = new GetDoctorDashboardDto();

            var App = from app in _patientAppointmentRepository.Where(sa => sa.AppointmentDate.Date >= DateFrom.Date && sa.AppointmentDate.Date <= DateTo.Date)
                      join doc in _doctorRepository.GetAll() on app.DoctorId equals doc.Id
                      join hd in _healthEntityDoctorRepository.GetAll() on doc.Id equals hd.DoctorId
                      join h in _HealthEntityRepository.Where(a => a.Hospital_InfoID == HospitalInfoID)
                      on hd.HealthEntityId equals h.Id
                      select new { app, doc, h, hd };

            if (clinicID.HasValue)
                App = App.Where(a => a.h.Id == clinicID.Value);
            if (DoctorID.HasValue)
                App = App.Where(a => a.doc.Id == DoctorID.Value);

            ret.TodayAppointmentCount = App.Where(a => a.app.AppointmentDate.Date >= DateFrom && a.app.AppointmentDate.Date <= DateTo).Count();
            ret.TotalAppointmentCount = App.Where(s => s.app.AppointmentDate.Date >= DateFrom && s.app.AppointmentDate.Date <= DateTo
                && (s.app.IsCancel == true || s.app.IsNoShow.Value == true || s.app.IsCompleted.Value == true)).Count();
            ret.UpComingAppointmentCount = Convert.ToInt32(ret.TodayAppointmentCount - ret.TotalAppointmentCount);

            if (lang == "ar")
            {
                ret.getMedicalEximationListDtos = App.Where(s => s.app.AppointmentDate.Date >= DateFrom && s.app.AppointmentDate.Date <= DateTo)
                    .GroupBy(r => new
                    {
                        r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr,
                        r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id,
                        r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image
                    })
                    .Select(r => new GetMedicalEximationListDto
                    {
                        MedicalTypeName = r.Key.NameAr,
                        MedicalTypeId = r.Key.Id,
                        MedicalTypeCount = r.Count(),
                        Image = UpdateImagePath(r.Key.Image)
                    }).ToList();
            }
            else
            {
                ret.getMedicalEximationListDtos = App.Where(s => s.app.AppointmentDate.Date >= DateFrom && s.app.AppointmentDate.Date <= DateTo)
                    .GroupBy(r => new
                    {
                        r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name,
                        r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id,
                        r.app.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image
                    })
                    .Select(r => new GetMedicalEximationListDto
                    {
                        MedicalTypeName = r.Key.Name,
                        MedicalTypeId = r.Key.Id,
                        MedicalTypeCount = r.Count(),
                        Image = r.Key.Image
                    }).ToList();
            }

            if (ret.getMedicalEximationListDtos == null)
                ret.getMedicalEximationListDtos = new List<GetMedicalEximationListDto>();

            foreach (var item in medicalExaminationTypes)
            {
                if (!ret.getMedicalEximationListDtos.Any(a => a.MedicalTypeId == item.Id))
                {
                    ret.getMedicalEximationListDtos.Add(new GetMedicalEximationListDto
                    {
                        MedicalTypeId = item.Id,
                        MedicalTypeCount = 0,
                        MedicalTypeName = lang == "ar" ? item.NameAr : item.Name,
                        Image = UpdateImagePath(item.Image)
                    });
                }
            }

            ret.getMedicalEximationListDtos = ret.getMedicalEximationListDtos.OrderBy(a => a.MedicalTypeId).ToList();

            var clinics = await _HealthEntityRepository
                .Where(h => h.Hospital_InfoID == HospitalInfoID)
                .Include(h => h.HealthEntityPhones)
                .ToListAsync();

            ret.ClinicsCount = clinics.Count;
            ret.Clinics = null;

            response.Data = ret;
            return response;
        }

        public async Task<IResponse<GetDoctorDashboardDtoo>> GetDashboard(int userId, DateTime DateFrom, DateTime DateTo, string lang)
        {
            var response = new Response<GetDoctorDashboardDtoo>();
            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);

            if (doctorId != null)
            {
                var clinics = _doctorBLL.GetDoctorClinics(userId, lang).Result.Data.ToList();
                var medicalExaminationTypes = _medicalExaminationTypeRepository.GetAll();

                var data = await _patientAppointmentRepository.Where(sa => sa.DoctorId == doctorId).ToListAsync();
                var ret = new GetDoctorDashboardDtoo();
                ret.getMedicalEximationListDtosMain = new List<GetDoctorDashboardDtoDet>();

                for (int i = 0; i < clinics.Count; i++)
                {
                    var clinicdata = data.Where(a => a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinics[i].ClinicId);

                    GetDoctorDashboardDtoDet getDoctorDashboardDtoDet = new GetDoctorDashboardDtoDet();
                    getDoctorDashboardDtoDet.ClinicId = clinics[i].ClinicId.Value;
                    getDoctorDashboardDtoDet.TodayAppointmentCount = clinicdata.Where(a => a.AppointmentDate.Date == DateTime.Now.Date).Count();
                    getDoctorDashboardDtoDet.TotalAppointmentCount = clinicdata.Where(s => s.AppointmentDate.Date >= DateFrom && s.AppointmentDate.Date <= DateTo).Count();
                    getDoctorDashboardDtoDet.UpComingAppointmentCount = clinicdata.Where(a => a.AppointmentDate.Date > DateTo).Count();
                    getDoctorDashboardDtoDet.getMedicalEximationListDtos = clinicdata.Where(s => s.AppointmentDate.Date >= DateFrom && s.AppointmentDate.Date <= DateTo).GroupBy(r => new
                    {
                        r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name
                                      ,
                        r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id
                                          ,
                        r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image


                    })
                                        .Select(r => new GetMedicalEximationListDto
                                        {
                                            MedicalTypeName = r.Key.Name,
                                            MedicalTypeId = r.Key.Id,
                                            MedicalTypeCount = r.Count(),
                                            //   ClinicId=r.Key.ClinicId,
                                            Image = r.Key.Image

                                        }).ToList();
                    foreach (var item in medicalExaminationTypes)
                    {
                        if (!getDoctorDashboardDtoDet.getMedicalEximationListDtos.Any(a => a.MedicalTypeId == item.Id))
                        {
                            var types = new GetMedicalEximationListDto();
                            types.MedicalTypeId = item.Id;
                            types.MedicalTypeCount = 0;
                            types.MedicalTypeName = item.Name;
                            types.Image = UpdateImagePath(item.Image);
                            getDoctorDashboardDtoDet.getMedicalEximationListDtos.Add(types);
                        }
                    }
                    ret.getMedicalEximationListDtosMain.Add(getDoctorDashboardDtoDet);
                }
                GetDoctorDashboardDtoDet getDoctorDashboardDtoDet0 = new GetDoctorDashboardDtoDet();
                getDoctorDashboardDtoDet0.ClinicId = 0;
                getDoctorDashboardDtoDet0.TodayAppointmentCount = data.Where(a => a.AppointmentDate.Date == DateTime.Now.Date).Count();
                getDoctorDashboardDtoDet0.TotalAppointmentCount = data.Count();
                getDoctorDashboardDtoDet0.UpComingAppointmentCount = data.Where(a => a.AppointmentDate.Date > DateTo).Count();
                getDoctorDashboardDtoDet0.getMedicalEximationListDtos = data.GroupBy(r => new
                {
                    r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name
                                  ,
                    r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id
                                      ,
                    r.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image


                })
                                    .Select(r => new GetMedicalEximationListDto
                                    {
                                        MedicalTypeName = r.Key.Name,
                                        MedicalTypeId = r.Key.Id,
                                        MedicalTypeCount = r.Count(),
                                        //   ClinicId=r.Key.ClinicId,
                                        Image = r.Key.Image

                                    }).ToList();
                foreach (var item in medicalExaminationTypes)
                {
                    if (!getDoctorDashboardDtoDet0.getMedicalEximationListDtos.Any(a => a.MedicalTypeId == item.Id))
                    {
                        var types = new GetMedicalEximationListDto();
                        types.MedicalTypeId = item.Id;
                        types.MedicalTypeCount = 0;
                        types.MedicalTypeName = item.Name;
                        types.Image = item.Image;
                        getDoctorDashboardDtoDet0.getMedicalEximationListDtos.Add(types);
                    }
                }
                ret.getMedicalEximationListDtosMain.Add(getDoctorDashboardDtoDet0);



                response.Data = ret;

            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> UpdateSeen(int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity =   _notificationsRepository.Where(a=>a.UserID== userId).ToList();



                outputEntity.ForEach(a => a.IsSeen = true);
                  
                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.MessageCode = 200;
                response.Message = "";
            }
            catch
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }
    }










}


