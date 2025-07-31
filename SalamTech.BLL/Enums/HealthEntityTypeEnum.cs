using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
namespace SalamTech.BLL.Enums
{
    public enum HealthEntityTypeEnum
    {
        /// <summary>   An enum constant representing the Private Clinic option. </summary>
        [Description("Private Clinic")]
        PrivateClinic = 1,

        /// <summary>   An enum constant representing the Hospital option. </summary>
        [Description("Hospital ")]
        Hospital = 2,
        /// <summary>   An enum constant representing the Lab option. </summary>
        [Description("Lab ")]
        Lab = 3,
        /// <summary>   An enum constant representing the Scan option. </summary>
        [Description("Scan ")]
        Scan = 4,
        /// <summary>   An enum constant representing the Pharmacy option. </summary>
        [Description("Pharmacy ")]
        Pharmacy = 5,
        /// <summary>   An enum constant representing the Pharmacy option. </summary>
        [Description("Polyclinic ")]
        Polyclinic = 6,

        /// <summary>   An enum constant representing the Pharmacy option. </summary>
        [Description("Emergency ")]
        Emergency = 7

    }
}
