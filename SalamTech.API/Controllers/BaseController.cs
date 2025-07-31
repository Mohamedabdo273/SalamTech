using Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{/// <summary>
/// 
/// </summary>
    public class BaseController : Controller
    {
        /// <summary>
        /// 
        /// </summary>
        public BaseController()
        {
            var dateformat = new DateTimeFormatInfo();
            dateformat.FullDateTimePattern = "dddd, mmmm dd, yyyy";
          
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// 


        [NonAction]
        public void setCulture(string path)
        {  var lang = path.Split('/')[2];
            if (lang == "en")
                ErrorMessage.Culture = new System.Globalization.CultureInfo("en-US");
            else

                ErrorMessage.Culture = new System.Globalization.CultureInfo("ar-EG");

        }
        [NonAction]
        public string GetUserIdFromToken()
        {

        //    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        //    TokenValidationResult result = handler.ValidateToken(authHeader,
        //    new TokenValidationParameters
        //    {
        //        ValidateAudience = false,
        //        ValidateIssuer = true,
        //        ValidateLifetime = true,
        //        ValidateIssuerSigningKey = true,
        //        ValidIssuers = new string[] { "SalamTech@2021" },
        //        IssuerSigningKey = new SymmetricSecurityKey(signingKey)
        //    }
        //);
        //    Console.WriteLine(result.IsValid);

            var handler = new JwtSecurityTokenHandler();
            string authHeader = Request.Headers["Authorization"];
            if (authHeader != null)
            {
                authHeader = authHeader.Replace("Bearer ", "");
                var jsonToken = handler.ReadToken(authHeader);
                var tokenS = handler.ReadToken(authHeader) as JwtSecurityToken;

                var userId = tokenS.Claims.First(claim => claim.Type == "nameid").Value;

                return userId;
            }
            else
                return null;
        
        }
        [NonAction]
        public DateTime? GetTokenValidationDate()
        {

            //    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            //    TokenValidationResult result = handler.ValidateToken(authHeader,
            //    new TokenValidationParameters
            //    {
            //        ValidateAudience = false,
            //        ValidateIssuer = true,
            //        ValidateLifetime = true,
            //        ValidateIssuerSigningKey = true,
            //        ValidIssuers = new string[] { "SalamTech@2021" },
            //        IssuerSigningKey = new SymmetricSecurityKey(signingKey)
            //    }
            //);
            //    Console.WriteLine(result.IsValid);

            var handler = new JwtSecurityTokenHandler();
            string authHeader = Request.Headers["Authorization"];
            if (authHeader != null)
            {
                authHeader = authHeader.Replace("Bearer ", "");
                var jsonToken = handler.ReadToken(authHeader);
                var tokenS = handler.ReadToken(authHeader) as JwtSecurityToken;

                
                    return Convert.ToDateTime(tokenS.ValidTo);
                
            }
            else
                return null;

        }
    }
}
