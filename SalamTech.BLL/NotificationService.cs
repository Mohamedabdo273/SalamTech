using AutoMapper;
using SalamTech.Core.Entities;
using System;
using System.Threading.Tasks;
using System.Net.Http;
using CorePush.Google;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using static SalamTech.Core.Entities.GoogleNotification;
using CorePush.Apple;
using Newtonsoft.Json;
using System.Linq;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using FirebaseAdmin.Messaging;
using System.Collections.Generic;
using SalamTech.BLL.BaseReponse;

using SalamTech.Repositroy.Base;
using SalamTech.Core.Infrastructure;
using System.Linq;
using Newtonsoft.Json.Linq;
using SalamTech.DTO;
using SalamTech.DTO.Patient;
using AgoraIO.Media;
namespace SalamTech.BLL
{
    public interface INotificationService
    {
        Task<ResponseModel> SendNotification(NotificationModel notificationModel);
        Task<IResponse<AgoraObject>> GetAgoraMeeting(string lang, int AppointmentID);
        Task<ResponseModel> Send24HNotification(NotificationModel notificationModel);
        Task<IResponse<List<NotificationsDto>>> GetUserNotifications(int userID);
        Task<IResponse<OperationStatues>> Sendreminder(string title, string body, string fcm, int UserID);
    }

    public class NotificationService : BaseBLL, INotificationService
    {
        const string _appId = "8c6a0bb92eb943b28327bb286bd0b03f";
        const string _appCertificate = "e9a3e126443e4c278e349b7f15e82028";

        private readonly FcmNotificationSetting _fcmNotificationSetting;
        private IRepository<Doctor> _doctorRepository;
        private IRepository<Notifications> _notificationsRepository;
        private IRepository<Patient> _patientRepository;
        private IRepository<User> _userRepository;
        private IRepository<PatientAppointment> _appointmentRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly Agoura_Setting _agoura_Setting;

        public NotificationService(IOptions<FcmNotificationSetting> settings, IRepository<Doctor> doctorRepository,
            IRepository<Patient> patientRepository, IRepository<User> userRepository,
            IRepository<PatientAppointment> appointmentRepository, IMapper mapper, IUnitOfWork unitOfWork
            , IOptions<Agoura_Setting> agoura_Setting, IRepository<Notifications> notificationsRepository) : base(mapper)
        {
            _fcmNotificationSetting = settings.Value;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
            _userRepository = userRepository;
            _appointmentRepository = appointmentRepository;
            _notificationsRepository = notificationsRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _agoura_Setting = agoura_Setting.Value;
        }
        public class AppleNotification
        {
            [JsonProperty("aps")]
            public ApsPayload Aps { get; set; }
            // Your custom properties as needed

            [JsonProperty("data")]
            public string Data { get; set; }

        }
        public class ApsPayload
        {
            [JsonProperty("alert")]
            public string AlertBody { get; set; }
        }
        public async Task<ResponseModel> Send24HNotification(NotificationModel notificationModel)
        {

            ResponseModel response = new ResponseModel();
            try
            {
                var notifications = new Notifications()
                {
                    IsSeen = false,
                    Message = notificationModel.Body,
                    SentDate = DateTime.Now.AddHours(3),
                    Title = notificationModel.Title,
                    UserID = notificationModel.UserID
                };
                _notificationsRepository.Add(notifications);
                _unitOfWork.Commit();
                try
                {
                    if (FirebaseApp.DefaultInstance == null)
                    {
                        FirebaseApp.Create(new AppOptions()
                        {
                            Credential = GoogleCredential.FromFile("salamtak-7541a-firebase-adminsdk-9z2dj-aadcc11107.json")
                        });
                    }



                    var message = new Message()
                    {


                        Token = notificationModel.DeviceId,

                        Notification = new Notification()
                        {
                            Body = notificationModel.Body,
                            Title = notificationModel.Title,
                        },

                    };
                    string res = FirebaseMessaging.DefaultInstance.SendAsync(message).Result;
                    response.IsSuccess = true;
                    response.Message = res;

                }
                catch (Exception ex)
                {

                    response.IsSuccess = false;
                    response.Message = "Notif" + ex.Message;
                }
                return response;

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Something went wrong";
                return response;
            }
        }



        async Task<IResponse<OperationStatues>> INotificationService.Sendreminder(string title, string body, string fcm, int UserID)
        {

            var response = new Response<OperationStatues>();


            NotificationModel notification = new NotificationModel()
            {
                Body = body,
                Title = title,
                UserID = UserID,
                DeviceId = fcm
            };
            await this.Send24HNotification(notification);
            response.Data = new OperationStatues { Statues = true };
            response.Success = true;
            response.MessageCode = 200;




            return response;
        }

        async Task<IResponse<AgoraObject>> INotificationService.GetAgoraMeeting(string lang, int AppointmentID)
        {
            var response = new Response<AgoraObject>();
            var AgoraObject = new AgoraObject();
            string Channelname = Guid.NewGuid().ToString();
            //var url = "https://agora-token-service-production-c7c0.up.railway.app/rtc/" + Channelname + "/1/uid/0/?expiry=3000";

            try
            {

                var Appointment = _appointmentRepository.Where(a => a.Id == AppointmentID).FirstOrDefault();
                var patient = _patientRepository.Where(a => a.Id == Appointment.PatientId).FirstOrDefault();
                var user = _userRepository.Where(a => a.Id == patient.UserId).FirstOrDefault();
                var doc = _doctorRepository.Where(a => a.Id == Appointment.DoctorId).FirstOrDefault();
                //if (Appointment.AgoraToken == null)
                //{
                // string expected = "006970CA35de60c44645bbae8a215061b33IACV0fZUBw+72cVoL9eyGGh3Q6Poi8bgjwVLnyKSJyOXR7dIfRBXoFHlEAABAAAAR/QQAAEAAQCvKDdW";

                //Assert.Equal(expected, result);


                AccessToken token = new AccessToken(_appId, _appCertificate, Channelname, "0");
                //  token.message.ts = 1111111;
                //  token.message.salt = 1;
                //   token.addPrivilege(Privileges.kJoinChannel, 1446455471);
                var AuthToken = token.build();
                AgoraObject.Token = AuthToken;
                //  HttpClient client = new HttpClient();
                //client.DefaultRequestHeaders.Add("Accept", "application/json");

                //RailWay

                //var response2 = client.GetAsync(url).Result;
                //if (response2.IsSuccessStatusCode)
                //{
                //    var res = response2.Content.ReadAsStringAsync().Result;
                //    JObject jObject = JObject.Parse(res);
                //    var jUser = jObject["rtcToken"];
                //    AgoraObject.Token = jUser.ToString();
                //}

                AgoraObject.AppointmentId = AppointmentID;
                AgoraObject.channelName = Channelname;
                AgoraObject.PatientName = lang == "en" ? patient.FullName : patient.FullNameAr;
                AgoraObject.PatientImage = patient.Image;
                Appointment.AgoraChannelName = Channelname;
                Appointment.AgoraToken = AgoraObject.Token;
                Appointment.AgoraThreadId = Guid.NewGuid().ToString();
                AgoraObject.ThreadID = Appointment.AgoraThreadId;
                _unitOfWork.Commit();

                //}
                //else
                //{
                //    AgoraObject.AppointmentId = AppointmentID;
                //    AgoraObject.channelName = Appointment.AgoraChannelName;
                //    AgoraObject.PatientName = lang == "en" ? patient.FullName : patient.FullNameAr;
                //    AgoraObject.PatientImage = patient.Image;
                //    AgoraObject.Token = Appointment.AgoraToken;
                //    AgoraObject.ThreadID = Appointment.AgoraThreadId;



                //}
                NotificationModel notification = new NotificationModel()
                {
                    Body = lang == "en" ? "Doctor :" + doc.FullName + " Started the meeting" : "دكتور : " + doc.FullNameAr + "بدء الاجتماع",
                    Title = lang == "en" ? "Call Started" : "تم بدء الاجتماع",
                    channelName = Channelname,
                    DeviceId = user.FCM,
                    DoctorImage = doc.Image,
                    DoctorName = lang == "en" ? doc.FullName : doc.FullNameAr,
                    ThreadID = AgoraObject.ThreadID,
                    PatientID = Appointment.PatientId.ToString(),
                    ServiceType = Appointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId.ToString(),
                    agouratoken = AgoraObject.Token,
                    UserID = user.Id

                };
                await this.SendNotification(notification);
                response.Data = AgoraObject;
                response.Success = true;
                response.MessageCode = 200;


            }
            catch (Exception ex)
            {
                // AgoraObject.Token = ex.Message + "-" + url;
                response.Data = AgoraObject;
                response.Success = false;
                response.MessageCode = 500;

            }
            return response;
        }

        public async Task<ResponseModel> SendNotification(NotificationModel notificationModel)
        {
            ResponseModel response = new ResponseModel();
            try
            {
                var notifications = new Notifications()
                {
                    IsSeen = false,
                    Message = notificationModel.Body,
                    SentDate = DateTime.Now,
                    Title = notificationModel.Title,
                    UserID = notificationModel.UserID
                };
                _notificationsRepository.Add(notifications);
                _unitOfWork.Commit();
                var link = $"SalamtakPatient://{notificationModel.ServiceType}" +
                        $"?token={notificationModel.agouratoken.Replace("/", "!!")}&DoctorName={notificationModel.DoctorName}&DoctorImage={notificationModel.DoctorImage.Replace("/", "!!")}" +
                        $"&Channelname={notificationModel.channelName}&PatientID={notificationModel.PatientID}&date={DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}";
                try
                {
                    if (FirebaseApp.DefaultInstance == null)
                    {
                        FirebaseApp.Create(new AppOptions()
                        {
                            Credential = GoogleCredential.FromFile("salamtak-7541a-firebase-adminsdk-9z2dj-aadcc11107.json")
                        });
                    }



                    var message = new Message()
                    {

                        Apns = new ApnsConfig()
                        {
                            Aps = new Aps()
                            {
                                ThreadId = notificationModel.ThreadID,

                            }
                        },


                        Data = new Dictionary<string, string>() { { "link", link }, },
                        Token = notificationModel.DeviceId,
                        Notification = new Notification()
                        {
                            Body = notificationModel.Body,
                            Title = notificationModel.Title,
                        },

                    };
                    string res = FirebaseMessaging.DefaultInstance.SendAsync(message).Result;
                    response.IsSuccess = true;
                    response.Message = res;

                }
                catch (Exception ex)
                {

                    response.IsSuccess = false;
                    response.Message = "Notif" + ex.Message;
                }
                return response;

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Something went wrong";
                return response;
            }
        }
        public async Task<IResponse<List<NotificationsDto>>> GetUserNotifications(int userID)
        {

            var response = new Response<List<NotificationsDto>>();

            var notifications = _notificationsRepository.Where(a => a.UserID == userID).OrderByDescending(a => a.SentDate).ToList();
            response.Data = _mapper.Map<List<NotificationsDto>>(notifications);
            return response;
        }
    }

}
