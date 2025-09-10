
using Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SalamTech.API.Mail;
using SalamTech.API.SMS;
using SalamTech.API.WhatsApp;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.SMSRequest;
using SalamTech.DTO.MailRequest;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using SalamTech.BLL.Enums;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using SalamTech.DTO.WhatsAppRequest;
namespace SalamTech.API.Controllers
{

    [Route("api/{culture?}/[controller]")]
    [ApiController]
    public class UserController : BaseController
    {
        private readonly IUserBLL _userBLL;
        private readonly IConfiguration _config;
        private readonly IMailService _mailService;
        private readonly ISMSService _sMSService;
        private readonly IWhatsAppService _whatsAppService;
        private readonly ILogger<UserController> _logger;
        
        public UserController(
            IUserBLL userBLL, 
            IConfiguration config, 
            IMailService mailService, 
            ISMSService sMSService,
            IWhatsAppService whatsAppService,
            ILogger<UserController> logger)
        {
            _userBLL = userBLL;
            _config = config;
            _mailService = mailService;
            _sMSService = sMSService;
            _whatsAppService = whatsAppService;
            _logger = logger;
        }
        /// <summary>
        /// To create new doctor user set UserTypeId=2;To create patient set UserTypeId=3;To create CS user set UserTypeId=1
        /// </summary>
        /// <param name="userDto"></param>
        /// <returns></returns>
        [Route("[action]")]

        [HttpPost]
        public async Task<ActionResult<GetUserDto>> CreateUser(CreateUserDto userDto)
        {


            var user = await _userBLL.Create(userDto, true);

            if (user.Success)
            {
                user.Data.Token = GenerateJsonWebToken(user.Data.Phone, user.Data.Id.ToString());
                return Ok(user);
            }
            else
            {
                return BadRequest(user);
            }



        }


        [Route("[action]")]

        [HttpPost]
        public async Task<ActionResult<GetUserDto>> CreateAnonymosPatient(CreateUserDto userDto)
        {


            var user = await _userBLL.CreateAnonymosPatient(userDto);

            if (user.Success)
            {
                user.Data.Token = GenerateJsonWebToken(user.Data.Phone, user.Data.Id.ToString());
                return Ok(user);
            }
            else
            {
                return BadRequest(user);
            }



        }
        /// <summary>
        /// To create new doctor user set UserTypeId=2;To create patient set UserTypeId=3;To create CS user set UserTypeId=1
        /// </summary>
        /// <param name="userDto"></param>
        /// <returns></returns>

        [Route("[action]")]

        [HttpGet]
        public async Task<ActionResult<OperationStatues>> CheckToken()
        {


            var tokenDate = GetTokenValidationDate();
            if (tokenDate == null)
            {
                return Unauthorized();
            }
            else
            {
                if (tokenDate < DateTime.Now)
                    return Unauthorized();
                else
                    return Ok();
            }
            //if (user.Success)
            //{
            //    user.Data.Token = GenerateJsonWebToken(user.Data.Phone, user.Data.Id.ToString());
            //    return Ok(user);
            //}
            //else
            //{
            //    return BadRequest(user);
            //}



        }



        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorDto>>> GetAllInActiveDoctors([FromQuery] PagedResultRequestDto pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _userBLL.GetAllInActiveDoctors(pagedResultRequestDto,lang);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }


        /// <summary>
        /// To create new doctor userbyCs set UserTypeId=2;To create patient set UserTypeId=3;To create CS user set UserTypeId=1
        /// </summary>
        /// <param name="createUserByCSDto"></param>
        /// <returns></returns>
        [Route("[action]")]

        [HttpPost]
        public async Task<ActionResult<GetUserDto>> CreateUserByCS(CreateUserByCSDto createUserByCSDto)
        {

            var userToken = GetUserIdFromToken();
            createUserByCSDto.CreatedBy = int.Parse(userToken);
            createUserByCSDto.IsVerified = true;

            var user = await _userBLL.CreateUserByCs(createUserByCSDto);


            if (user.Success)
            {

                // user.Data.Token = GenerateJsonWebToken(user.Data.Phone, user.Data.Id.ToString());
                return Ok(user);
            }
            else
            {
                return BadRequest();
            }



        }
        [Route("[action]")]

        [HttpPost]
        public async Task<ActionResult<VerificationCodeDto>> SendOTP([FromBody] ResendCodeDTO userDto)
        {
            var response = await _userBLL.CheckExist(userDto);
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                var responseCode = await _userBLL.SendVerification();
                var sms = new SMSRequestDto
                {
                    mobiles = userDto.Phone,
                    message = ErrorMessage.VerificationMessage + " " + responseCode.Data.Code
                };
                
                var result = await _sMSService.SendSMSAsync(sms);
                if (result)
                {
                    return Ok(responseCode);
                }
                else
                {
                    return BadRequest("Failed to send OTP via SMS");
                }
            }
        }

        /// <summary>
        /// Sends a one-time password (OTP) to the specified phone number via WhatsApp
        /// </summary>
        /// <param name="userDto">The user data including the phone number</param>
        /// <returns>Verification code details</returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<VerificationCodeDto>> SendWhatsAppOTP([FromBody] ResendCodeDTO userDto)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(userDto.Phone))
                {
                    return BadRequest("Phone number is required");
                }

                // Check if user exists
                var response = await _userBLL.CheckExist(userDto);
                if (response.Success)
                {
                    return Ok(response);
                }

                // Generate verification code
                var responseCode = await _userBLL.SendVerification();
                
                // Send OTP via WhatsApp
                var whatsAppRequest = new WhatsAppOtpRequestDto
                {
                    PhoneNumber = userDto.Phone,
                    OtpCode = responseCode.Data.Code.ToString()
                };

                var whatsAppResponse = await _whatsAppService.SendOtpAsync(whatsAppRequest);
                if (whatsAppResponse)
                {
                    return Ok(new 
                    { 
                        Success = true, 
                        Message = "OTP sent successfully",
                        Code = responseCode.Data.Code,
                        ReSendCounter = responseCode.Data.ReSendCounter
                    });
                }

                _logger.LogError("Failed to send WhatsApp OTP to {Phone}", userDto.Phone);
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to send OTP via WhatsApp");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending WhatsApp OTP to {Phone}", userDto.Phone);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while sending OTP");
            }
        }
        /// <summary>
        /// Checking if the phone or email already registered  or not if not it will return 4 random code  then Call CreateUser api
        /// Validations: 
        /// Name required ;
        /// Email required and must be with email format that contains (@.); 
        /// Phone required ,length must be 11  ,allow numbers only 
        /// Password requird ,minimum length 6 
        /// </summary>
        /// <param name="userDto"></param>
        /// <returns></returns>
        [Route("[action]")]

        [HttpPost]
        public async Task<ActionResult<VerificationCodeDto>> Register([FromBody] CreateUserDto userDto)
        {


            var res = await _userBLL.CheckUniquessUser(userDto);
            if (res.Success)
            {
                var createUserResponse = await _userBLL.Create(userDto, false);
                if (createUserResponse.Success)
                {
                    var responseCode = await _userBLL.SendVerification();
                    HttpClient client = new HttpClient();
                    SMSRequestDto sMSRequestDto = new SMSRequestDto();
                   // var result1 = TrySendSMS(userDto.Phone, ErrorMessage.VerificationMessage + " " + responseCode.Data.Code.ToString());
                    sMSRequestDto.mobiles = userDto.Phone;
                    // sMSRequestDto.message = ErrorMessage.VerificationMessage + " " + responseCode.Data.Code;
                    sMSRequestDto.message = ErrorMessage.VerificationMessage + " " + responseCode.Data.Code.ToString();
                    // if(result1==null) return BadRequest(res);
                    // else
                    // return Ok(responseCode);
                    var result = await _sMSService.SendSMSAsync(sMSRequestDto);
                    if (result)
                    {

                        return Ok(responseCode);
                    }
                    else
                    {
                        return BadRequest(res);
                    }
                }
                else
                {
                    return BadRequest(res);
                }
            }
            else
            {
                return BadRequest(res);
            }



        }
        /// <summary>
        /// Login using phone ,password and userTypeId =2 for doctor 
        /// </summary>
        /// <param name="userDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetUserDto>> Login(UserLoginDto userDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            //if(lang=="en")
            //    ErrorMessage.Culture = new System.Globalization.CultureInfo("en-US");
            //else
            //    ErrorMessage.Culture = new System.Globalization.CultureInfo("ar-EG");
            base.setCulture(Request.Path.ToUriComponent());

            var user = await _userBLL.Login(userDto, lang);
            if (user.Success)
            {
                user.Data.Token = GenerateJsonWebToken(user.Data.Phone, user.Data.Id.ToString());
                // user.Data.Id = 0;
                // user.Data.Phone = string.Empty;


                return Ok(user);
            }
            else
            {
                //return new StatusCodeResult(StatusCodes.Status500InternalServerError);
                return BadRequest(user);
            }
        }

        /// <summary>
        /// Check if email registered  then sent 4 random code 
        /// </summary>
        /// <param name="userForgetPasswordDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [AllowAnonymous]
        [HttpPost]

        public async Task<ActionResult<VerificationCodeDto>> ResetPassword([FromBody] UserForgetPasswordDto userForgetPasswordDto)
        {


            var response = await _userBLL.RestPassword(userForgetPasswordDto);
            if (response.Success)
            {
                if (userForgetPasswordDto.ResetMethod == 1)
                {
                    MailRequestDto mailRequestDto = new MailRequestDto();
                    mailRequestDto.ToEmail = userForgetPasswordDto.Email;
                    mailRequestDto.Body = "Verification Code to rest password is :" + response.Data.Code.ToString();
                    mailRequestDto.Subject = "SalamTech Rest Password";
                    var result = await _mailService.SendEmailAsync(mailRequestDto);
                    if (result)
                    {
                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(response);
                    }

                }
                else
                {
                    HttpClient client = new HttpClient();
                    SMSRequestDto sMSRequestDto = new SMSRequestDto();
                    sMSRequestDto.mobiles = userForgetPasswordDto.Phone;
                    sMSRequestDto.message = "Rest Code is :" + " " + response.Data.Code;
                    var result = await _sMSService.SendSMSAsync(sMSRequestDto);
                    if (result)
                    {
                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(response);
                    }
                }

            }
            else
            {
                return BadRequest(response);


            }


        }
        /// <summary>
        /// Update user password 
        /// </summary>
        /// <param name="userUpdatePasswordDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [AllowAnonymous]
        [HttpPost]

        public async Task<ActionResult<GetUserDto>> UpdatePassword([FromBody] UserUpdatePasswordDto userUpdatePasswordDto)
        {

            if (userUpdatePasswordDto.UserId == null)
            {
                var user = GetUserIdFromToken();
                if (!string.IsNullOrEmpty(user))
                {
                    userUpdatePasswordDto.UserId = int.Parse(user);
                }
            }
            if (userUpdatePasswordDto.UserId != null)
            {
                var response = await _userBLL.UpdateUserPassword(userUpdatePasswordDto);

                if (response.Success)
                {

                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            else
            {
                return BadRequest();
            }


        }
        [Route("[action]")]

        [HttpPost]
        public async Task<ActionResult<GetUserDto>> ChangePassword([FromBody] UserUpdatePasswordDto userUpdatePasswordDto)
        {

            if (userUpdatePasswordDto.UserId == null)
            {
                var user = GetUserIdFromToken();
                if (!string.IsNullOrEmpty(user))
                {
                    userUpdatePasswordDto.UserId = int.Parse(user);
                }
            }
            if (userUpdatePasswordDto.UserId != null)
            {
                var response = await _userBLL.ChangeserPassword(userUpdatePasswordDto);

                if (response.Success)
                {

                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            else
            {
                return BadRequest();
            }


        }
        [NonAction]
        public string GenerateJsonWebToken(string phone, string userId)
        {



            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.UniqueName,phone),
                new Claim(JwtRegisteredClaimNames.NameId,userId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };



            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Issuer"],
                claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: credentials);
            var encodeToken = new JwtSecurityTokenHandler().WriteToken(token);
            return encodeToken;
        }


        /// <summary>
        /// Get All user data that UserTypeId=1 
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetUserInfoDto>> GetAllCSUsers([FromQuery] PagedResultRequestDto pagedResultRequestDto)
        {

            var response = _userBLL.GetAllCSUsers(pagedResultRequestDto);

            if (response.Result.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }

        }

        /// <summary>
        /// Get All user data that UserTypeId&&notVerified=2 
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetUserInfoDto>> GetAllUsersNotVerify([FromQuery] PagedResultRequestDto pagedResultRequestDto)
        {

            var response = _userBLL.GetAllUserNotVerified(pagedResultRequestDto);

            if (response.Result.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }

        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<List<OperationStatues>>> DeleteUser()
        {
            var user = GetUserIdFromToken();
            var response = await _userBLL.DeleteUser(int.Parse(user));
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetUSerNotVerify>> MakeUserVerify(int userId)
        {
            var response = await _userBLL.MakeUserVerify(userId);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<OperationStatues>>> DoctorStatus(DoctorStatus doctorStatus)
        {
            var user = GetUserIdFromToken();
            var response = await _userBLL.DoctorStatus(doctorStatus, int.Parse(user));
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<NotificationDTO>> Getnotifications()
        {
            var user = GetUserIdFromToken();
            var response = await _userBLL.Getnotifications(int.Parse(user));
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> UpdateNotification()
        {
            var user = GetUserIdFromToken();
            var response = await _userBLL.UpdateNotification(int.Parse(user));
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<List<OperationStatues>>> Signout()
        {
            var user = GetUserIdFromToken();
            var response = await _userBLL.Signout(int.Parse(user));
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }
        //[HttpPost]
        //public async Task<ActionResult<VerificationCodeDto>> SendSms([FromBody] VerificationMessageDto2 userDto)
        //{



        //    HttpClient client = new HttpClient();
        //    VerificationMessageDto2 v = new VerificationMessageDto2();

        //    //var createUserNotVerified =await _userBLL.Create(userDto,false);
        //    var responseCode = await client.PostAsJsonAsync("https://smssmartegypt.com/sms/api/json/", v);

        //    if (responseCode.StatusCode == System.Net.HttpStatusCode.OK)
        //    {
        //        return Ok(responseCode);
        //    }
        //    else
        //    {
        //        return BadRequest(responseCode);
        //    }




        //}

        //[HttpPost]
        //[Route("[action]")]
        //public async Task<ActionResult<VerificationCodeDto>> RegisterUser([FromBody] CreateUserDto userDto)
        //{
        //    // Your existing code to check uniqueness and create user
        //    var createUserResponse = await _userBLL.Create(userDto, false);

        //    if (createUserResponse.Success)
        //    {
        //        var smsRequestData = new SMSRequestData
        //        {
        //            AccountId = "550080028",
        //            Password = "Vodafone.1",
        //            SecretKey = "7513EC415EFD43E0805F56A3B79EFE78",
        //            SenderName = "salamtak",
        //            Mobiles = userDto.Phone,
        //        };

        //        var smsSent = await CallSMSSenderAPI("https://e3len.vodafone.com.eg/web2sms/sms/submit/", smsRequestData);

        //        if (smsSent.IsSuccessStatusCode)
        //        {
        //            return Ok(createUserResponse);
        //        }
        //        else
        //        {
        //            return BadRequest("Failed to send SMS");
        //        }
        //    }
        //    else
        //    {
        //        return BadRequest(createUserResponse.Message);
        //    }
        //}

        //private async Task<bool> SendSMSAsyncs(SMSRequestData smsRequestData)
        //{
        //    using (HttpClient httpClient = new HttpClient())
        //     {
        //        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        //{
        //    { "AccountId", smsRequestData.AccountId },
        //    { "Password", smsRequestData.Password },
        //    { "SecretKey", smsRequestData.SecretKey },
        //    { "SenderName", smsRequestData.SenderName },
        //    { "Mobiles", smsRequestData.Mobiles },
        //    { "Message", smsRequestData.Message }
        //});

        //        var response = await httpClient.PostAsync("https://e3len.vodafone.com.eg/web2sms/sms/submit/", content);


        //        return response.IsSuccessStatusCode;
        //    }
        //}
        //public async Task<HttpResponseMessage> CallSMSSenderAPI(string url, object requetBody)
        //{
        //    HttpClient client = new HttpClient();
        //    HttpContent httpContent = new StringContent(JsonConvert.SerializeObject(requetBody), Encoding.UTF8);
        //    httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        //    var res = await client.PostAsync(url, httpContent);
        //    return res;
        //}





        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<VerificationCodeDto>> RegisterUser([FromBody] CreateUserDto userDto)
        {
            // Your existing code to check uniqueness and create user
            var createUserResponse = await _userBLL.Create(userDto, false);

            if (createUserResponse.Success)
            {
                var smsRequestData = new SMSRequestData
                {
                    AccountId = "550080028",
                    Password = "Vodafone.1",
                    SecretKey = "7513EC415EFD43E0805F56A3B79EFE78",
                    SenderName = "salamtak",
                    Mobiles = userDto.Phone,
                };

                var smsSent = await SendSMSAsyncs(smsRequestData);

                if (smsSent)
                {
                    return Ok(smsSent);
                }
                else
                {
                    return BadRequest("Failed to send SMS");
                }
            }
            else
            {
                return BadRequest(createUserResponse.Message);
            }
        }

        private async Task<bool> SendSMSAsyncs(SMSRequestData smsRequestData)
        {
            try
            {
                // Construct XML request
                string xmlRequest = ConstructXmlRequest(smsRequestData);

                using (HttpClient httpClient = new HttpClient())
                {
                    var content = new StringContent(xmlRequest, Encoding.UTF8, "application/xml");

                    var response = await httpClient.PostAsync("https://e3len.vodafone.com.eg/web2sms/sms/submit/", content);

                    return response.IsSuccessStatusCode;
                }
            }
            catch (Exception ex)
            {
                // Log exception
                Console.WriteLine($"An error occurred while sending SMS: {ex.Message}");
                return false;
            }
        }

        private string ConstructXmlRequest(SMSRequestData smsRequestData)
        {
            StringBuilder xmlBuilder = new StringBuilder();
            xmlBuilder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            xmlBuilder.Append("<SubmitSMSRequest xmlns=\"http://www.edafa.com/web2sms/sms/model/\">");
            xmlBuilder.AppendFormat("<AccountId>{0}</AccountId>", smsRequestData.AccountId);
            xmlBuilder.AppendFormat("<Password>{0}</Password>", smsRequestData.Password);
            xmlBuilder.AppendFormat("<SecureHash>{0}</SecureHash>", smsRequestData.SecretKey);
            xmlBuilder.Append("<SMSList>");
            xmlBuilder.AppendFormat("<SenderName>{0}</SenderName>", smsRequestData.SenderName);
            xmlBuilder.AppendFormat("<ReceiverMSISDN>{0}</ReceiverMSISDN>", smsRequestData.Mobiles);
            xmlBuilder.AppendFormat("<SMSText>{0}</SMSText>", smsRequestData.Message);
            xmlBuilder.Append("</SMSList>");
            xmlBuilder.Append("</SubmitSMSRequest>");

            return xmlBuilder.ToString();
        }





        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<string>> TrySendSMS(string Phone, string message)
        {
            using (var client = new HttpClient())
            {
                string ww = "AccountId=550080028&Password=Vodafone.1&SenderName=salamtak&ReceiverMSISDN=" + Phone + "&SMSText=" + message;
                string hmacValue = Sha256HmacService.GetHash(ww); // Replace with actual key

                string input = "<SubmitSMSRequest xmlns=\"http://www.edafa.com/web2sms/sms/model/\"><AccountId>550080028</AccountId><Password>Vodafone.1</Password><SecureHash>" + hmacValue + "</SecureHash><SMSList><SenderName>salamtak</SenderName><ReceiverMSISDN>" + Phone + "</ReceiverMSISDN><SMSText>" + message + "</SMSText></SMSList></SubmitSMSRequest>";
                // Set endpoint URL, authentication header, and content type
                client.BaseAddress = new Uri("https://e3len.vodafone.com.eg/web2sms/sms/submit/");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
                //XmlDocument xDoc = new XmlDocument();   
                //xDoc.LoadXml(input);
                // Calculate HMAC (placeholder)

                // Add HMAC header if required

                // Create XML content
                var content = new StringContent(input, Encoding.UTF8, "application/xml");
                var post = await client.PostAsync(client.BaseAddress, content);
                if (post != null && post.IsSuccessStatusCode)
                {

                    var res = await post.Content.ReadAsStringAsync();
                    //var str = res.Result;
                    return res.ToString();

                }
                return null;

            }
        }
        public class Sha256HmacService
        {
            const string SecretKey = "7513EC415EFD43E0805F56A3B79EFE78";
            public static String GetHash(String text)
            {
                // change according to your needs, an UTF8Encoding
                // could be more suitable in certain situations
                ASCIIEncoding encoding = new ASCIIEncoding();

                Byte[] textBytes = encoding.GetBytes(text);
                Byte[] keyBytes = encoding.GetBytes(SecretKey);

                Byte[] hashBytes;

                using (HMACSHA256 hash = new HMACSHA256(keyBytes))
                    hashBytes = hash.ComputeHash(textBytes);

                return BitConverter.ToString(hashBytes).Replace("-", "");
            }

        }
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetAllUserTypesDto>>> GetAllUserTypes()
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var usersTypes = await _userBLL.GetAllUserTypes(lang);
            if (usersTypes.Success)
            {

                return Ok(usersTypes);
            }
            else
            {
                return BadRequest(usersTypes);

            }

        }


    }
}





