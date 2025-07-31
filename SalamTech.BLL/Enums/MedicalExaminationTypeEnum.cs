using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SalamTech.BLL.Enums
{
    /// <summary>   Values that represent Status. </summary>
    public enum MedicalExaminationTypeEnumList
    {
        /// <summary>   An enum constant representing the ClinicAppointment option. </summary>
        [Description("Clinic Appointment")]
        ClinicAppointment = 1,
        /// <summary>   An enum constant representing the Home visit option. </summary>
        [Description("Home visit")]
        HomeVisit = 2,
        /// <summary>   An enum constant representing the Video appointment option. </summary>
        [Description("Video appointment")]
        VideoAppointment = 3,
        /// <summary>   An enum constant representing the Call appointment option. </summary>
        [Description("Call appointment")]
        CallAppointment = 4,
        /// <summary>   An enum constant representing the Chat appointment option. </summary>
        //[Description("Chat appointment")]
        //ChatAppointment = 5
    }
}
