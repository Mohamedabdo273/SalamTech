using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.Day;
using SalamTech.DTO.DurationMedicalExamination;
using SalamTech.DTO.LegalDocumentType;
using SalamTech.DTO.MedicalExaminationType;
using SalamTech.DTO.Occupation;
using SalamTech.DTO.Status;
using SalamTech.DTO.AppVersion;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SalamTech.DTO.Ads;
using SalamTech.DTO.NationalVacations;
using SalamTech.DTO.DoctorVacations;
using SalamTech.Core.Entities;

namespace SalamTech.BLL
{
    public interface INotificationService
    {
         Task<ResponseModel> SendNotification(NotificationModel notificationModel);

    }
}
