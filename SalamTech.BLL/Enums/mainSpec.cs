using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
namespace SalamTech.BLL.Enums
{
    public enum mainSpec
    {

        [Description("0Dentistry")]
        ADentistry = 3,

        [Description("1Internal Medicine")]
        BInternal_Medicine = 33,

        [Description("2Dermatology")]
        CDermatology = 2,

        [Description("3ENT")]
        DENT = 10,

        [Description("4Gynaecology and Infertility")]
        EGynaecology  = 19,

        [Description("5Orthopedics")]
        FOrthopedics = 22,

        [Description("6Neurology")]
        GNeurology = 1,

        [Description("7General surgery")]
        HGeneral_surgery = 29,

        [Description("8Cardiology and Vascular Disease")]
        ICardiology  = 7,

        [Description("9Ophthalmology")]
        JOphthalmology = 21,
    }
}