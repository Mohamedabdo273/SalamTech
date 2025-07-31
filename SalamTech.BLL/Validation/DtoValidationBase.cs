using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.Validation
{
    public class DtoValidationAbstractBase<T> : AbstractValidator<T> where T : class
    {
        public DtoValidationAbstractBase()
        {

            var cultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture;
            ValidatorOptions.Global.LanguageManager.Culture = cultureInfo;
        }
    }
}
