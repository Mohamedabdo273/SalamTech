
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
using Microsoft.Extensions.Logging;
using SalamTech.DTO.WhatsAppRequest;
using SalamTech.DTO.OTP;
using SalamTech.BLL.Interfaces;
using SalamTech.DTO.ZohoCRM;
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
        private readonly IZohoRegistrationService _zohoRegistrationService;

        public UserController(
            IUserBLL userBLL,
            IConfiguration config,
            IMailService mailService,
            ISMSService sMSService,
            IWhatsAppService whatsAppService,
            ILogger<UserController> logger,
            IZohoRegistrationService zohoRegistrationService)
        {
            _userBLL = userBLL;
            _config = config;
            _mailService = mailService;
            _sMSService = sMSService;
            _whatsAppService = whatsAppService;
            _logger = logger;
            _zohoRegistrationService = zohoRegistrationService;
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
            try
            {
                var user = await _userBLL.Create(userDto, true);

                if (user.Success)
                {
                    user.Data.Token = GenerateJsonWebToken(user.Data.Phone, user.Data.Id.ToString());

                    if (userDto.UserTypeId == 2)
                    {
                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                await _zohoRegistrationService.UpsertDoctorAsync(new ZohoRegistrationDoctorDto
                                {
                                    FullName = userDto.Name,
                                    Mobile = userDto.Phone,
                                    Code = user.Data.Id.ToString()
                                });
                            }
                            catch (Exception zohoEx)
                            {
                                _logger.LogError(zohoEx, "Zoho push failed for new doctor userId={UserId}", user.Data.Id);
                            }
                        });
                    }

                    return Ok(user);
                }

                return BadRequest(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateUser failed for phone {Phone}, userType {UserTypeId}", userDto?.Phone, userDto?.UserTypeId);
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<GetUserDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status500InternalServerError,
                    Message = "Create user failed due to server error"
                });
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
                if (createUserByCSDto.UserTypeId == 2)
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await _zohoRegistrationService.UpsertDoctorAsync(new ZohoRegistrationDoctorDto
                            {
                                FullName = createUserByCSDto.Name,
                                Mobile = createUserByCSDto.Phone,
                                Code = user.Data.Id.ToString()
                            });
                        }
                        catch (Exception zohoEx)
                        {
                            _logger.LogError(zohoEx, "Zoho push failed for new doctor userId={UserId}", user.Data.Id);
                        }
                    });
                }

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
        public async Task<ActionResult<IResponse<VerificationCodeDto>>> SendOTP([FromBody] ResendCodeDTO userDto)
        {
            var checkExistResponse = await _userBLL.CheckExist(userDto);
            if (checkExistResponse.Success)
            {
                return Ok(new Response<VerificationCodeDto>
                {
                    Message = checkExistResponse.Message,
                    MessageCode = checkExistResponse.MessageCode,
                    Success = checkExistResponse.Success,
                    Data = new VerificationCodeDto
                    {
                        UserId = checkExistResponse.Data?.Id ?? 0,
                        ReSendCounter = 900
                    }
                });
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
                    responseCode.Data.UserId = checkExistResponse.Data?.Id ?? 0;
                    return Ok(responseCode);
                }
                else
                {
                    return BadRequest(new Response<VerificationCodeDto>
                    {
                        Success = false,
                        MessageCode = StatusCodes.Status400BadRequest,
                        Message = "Failed to send OTP via SMS",
                        Data = default
                    });
                }
            }
        }

        [Route("[action]")]

        [HttpPost]
        public async Task<ActionResult<IResponse<VerificationCodeDto>>> Register([FromBody] CreateUserDto userDto)
        {
            base.setCulture(Request.Path.ToUriComponent());

            try
            {
                var res = await _userBLL.CheckUniquessUser(userDto);
                if (res.Success)
                {
                    var createUserResponse = await _userBLL.Create(userDto, false);
                    if (createUserResponse.Success)
                    {
                        var createdUserId = createUserResponse.Data?.Id ?? 0;
                        if (createdUserId <= 0)
                        {
                            _logger.LogWarning("Register succeeded but user id was not resolved for {Phone}", userDto?.Phone);
                            return StatusCode(StatusCodes.Status500InternalServerError,
                                new Response<VerificationCodeDto>
                                {
                                    Success = false,
                                    MessageCode = StatusCodes.Status500InternalServerError,
                                    Message = "Failed to resolve user id after registration",
                                    Data = default
                                });
                        }

                        // Send OTP via WhatsApp instead of SMS
                        var response = await _userBLL.SendOTPByWhatsApp(userDto.Phone);
                        
                        if (response.Success)
                        {
                            // Set UserId in VerificationCodeDto
                            if (response.Data != null)
                            {
                                response.Data.UserId = createdUserId;
                            }
                            return Ok(response);
                        }
                        else
                        {
                            return BadRequest(new Response<VerificationCodeDto>
                            {
                                Success = false,
                                MessageCode = response.MessageCode == 0 ? StatusCodes.Status400BadRequest : response.MessageCode,
                                Message = response.Message ?? "Failed to send OTP via WhatsApp",
                                Data = response.Data
                            });
                        }
                    }
                    else
                    {
                        return BadRequest(new Response<VerificationCodeDto>
                        {
                            Success = false,
                            MessageCode = createUserResponse.MessageCode == 0 ? StatusCodes.Status400BadRequest : createUserResponse.MessageCode,
                            Message = createUserResponse.Message ?? "Failed to create user",
                            Data = default
                        });
                    }
                }
                else
                {
                    return BadRequest(new Response<VerificationCodeDto>
                    {
                        Success = false,
                        MessageCode = res.MessageCode == 0 ? StatusCodes.Status400BadRequest : res.MessageCode,
                        Message = res.Message ?? "Phone or email already registered",
                        Data = default
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for {Phone}", userDto?.Phone);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response<VerificationCodeDto>
                    {
                        Success = false,
                        MessageCode = StatusCodes.Status500InternalServerError,
                        Message = "An error occurred during registration",
                        Data = default
                    });
            }
        }
      

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetUserDto>> Login(UserLoginDto userDto)
        {
            try
            {
                var lang = Request.Path.ToUriComponent().Split('/')[2];

                base.setCulture(Request.Path.ToUriComponent());

                var user = await _userBLL.Login(userDto, lang);
                if (user.Success)
                {
                    user.Data.Token = GenerateJsonWebToken(user.Data.Phone, user.Data.Id.ToString());
                    return Ok(user);
                }

                return BadRequest(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed for phone {Phone}, userType {UserTypeId}", userDto?.Phone, userDto?.UserTypeId);
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<GetUserDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status500InternalServerError,
                    Message = "Login failed due to server error"
                });
            }
        }

       


        [Route("[action]")]
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<IResponse<VerificationCodeDto>>> ResetPassword([FromBody] UserForgetPasswordDto userForgetPasswordDto)
        {
            try
            {
                var response = await _userBLL.RestPassword(userForgetPasswordDto);
                if (response.Success)
                {
                    if (userForgetPasswordDto.ResetMethod == 1)
                    {
                        MailRequestDto mailRequestDto = new MailRequestDto();
                        mailRequestDto.ToEmail = userForgetPasswordDto.Email;
                        mailRequestDto.Body = "Verification Code to reset password is :" + response.Data.Code.ToString();
                        mailRequestDto.Subject = "SalamTech Reset Password";
                        var result = await _mailService.SendEmailAsync(mailRequestDto);
                        if (result)
                        {
                            return Ok(response);
                        }
                        else
                        {
                            return BadRequest(new Response<VerificationCodeDto>
                            {
                                Success = false,
                                MessageCode = StatusCodes.Status400BadRequest,
                                Message = "Failed to send reset code via Email"
                            });
                        }
                    }
                    else
                    {
                        // Send reset code via WhatsApp instead of SMS
                        var whatsAppResponse = await _userBLL.SendOTPByWhatsApp(userForgetPasswordDto.Phone);
                        
                        if (whatsAppResponse.Success)
                        {
                            if (whatsAppResponse.Data != null)
                            {
                                whatsAppResponse.Data.UserId = response.Data?.UserId ?? 0;
                            }

                            return Ok(whatsAppResponse);
                        }
                        else
                        {
                            return BadRequest(new Response<VerificationCodeDto>
                            {
                                Success = false,
                                MessageCode = whatsAppResponse.MessageCode == 0 ? StatusCodes.Status400BadRequest : whatsAppResponse.MessageCode,
                                Message = whatsAppResponse.Message ?? "Failed to send reset code via WhatsApp"
                            });
                        }
                    }
                }
                else
                {
                    return BadRequest(new Response<VerificationCodeDto>
                    {
                        Success = false,
                        MessageCode = response.MessageCode == 0 ? StatusCodes.Status400BadRequest : response.MessageCode,
                        Message = response.Message ?? "Failed to process reset password request"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during password reset for {Email}", userForgetPasswordDto?.Email);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response<VerificationCodeDto>
                    {
                        Success = false,
                        MessageCode = StatusCodes.Status500InternalServerError,
                        Message = "An error occurred during password reset"
                    });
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
            var jwtKey = _config["Jwt:Key"];
            var jwtIssuer = _config["Jwt:Issuer"];

            if (string.IsNullOrWhiteSpace(jwtKey) || string.IsNullOrWhiteSpace(jwtIssuer))
            {
                throw new InvalidOperationException("JWT configuration is missing. Please set Jwt:Key and Jwt:Issuer.");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.UniqueName,phone),
                new Claim(JwtRegisteredClaimNames.NameId,userId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };



            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtIssuer,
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

        [Route("[action]/{userId}")]
        [HttpDelete]
        [Authorize]
        public async Task<ActionResult<OperationStatues>> DeleteUserWithRelations(int userId)
        {
            var currentUserId = GetUserIdFromToken();
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized(new BaseResponse
                {
                    Message = "User not authenticated",
                    MessageCode = StatusCodes.Status401Unauthorized,
                    Sucess = false
                });
            }

            var currentUser = await _userBLL.GetUser(int.Parse(currentUserId));
            if (currentUser == null || currentUser.Data == null || currentUser.Data.RoleID != 1)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new BaseResponse
                {
                    Message = "You are not authorized to delete users. Only Admin users can perform this action.",
                    MessageCode = StatusCodes.Status403Forbidden,
                    Sucess = false
                });
            }

            var response = await _userBLL.DeleteUserWithRelations(userId);
            if (response.Success)
                return Ok(response);

            return BadRequest(response);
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
            // Create user first
            var createUserResponse = await _userBLL.Create(userDto, false);

            if (createUserResponse.Success)
            {
                var whatsAppResponse = await _userBLL.SendOTPByWhatsApp(userDto.Phone);

                if (whatsAppResponse.Success)
                {
                    // Set UserId in VerificationCodeDto
                    if (whatsAppResponse.Data != null)
                    {
                        whatsAppResponse.Data.UserId = createUserResponse.Data?.Id ?? 0;
                    }
                    return Ok(whatsAppResponse.Data);
                }
                else
                {
                    return BadRequest(whatsAppResponse.Message ?? "Failed to send OTP via WhatsApp");
                }
            }
            else
            {
                return BadRequest(createUserResponse.Message ?? "Failed to create user");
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
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            handler.SslProtocols = System.Security.Authentication.SslProtocols.Tls
                                 | System.Security.Authentication.SslProtocols.Tls11
                                 | System.Security.Authentication.SslProtocols.Tls12
                                 | System.Security.Authentication.SslProtocols.Tls13;
            using (var client = new HttpClient(handler))
            {
                client.Timeout = TimeSpan.FromMinutes(2);
                Phone = Phone.Trim();
                if (Phone.StartsWith("0")) Phone = "2" + Phone;
                else if (!Phone.StartsWith("20")) Phone = "20" + Phone;
                string ww = "AccountId=550080028&Password=Vodafone.1&SenderName=salamtak&ReceiverMSISDN=" + Phone + "&SMSText=" + message;
                string hmacValue = Sha256HmacService.GetHash(ww);

                string input = "<SubmitSMSRequest xmlns=\"http://www.edafa.com/web2sms/sms/model/\"><AccountId>550080028</AccountId><Password>Vodafone.1</Password><SecureHash>" + hmacValue + "</SecureHash><SMSList><SenderName>salamtak</SenderName><ReceiverMSISDN>" + Phone + "</ReceiverMSISDN><SMSText>" + message + "</SMSText></SMSList></SubmitSMSRequest>";

                var url = new Uri("https://e3len.vodafone.com.eg/web2sms/sms/submit/");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));

                var content = new StringContent(input, Encoding.UTF8, "application/xml");
                var post = await client.PostAsync(url, content);
                if (post != null && post.IsSuccessStatusCode)
                {
                    var res = await post.Content.ReadAsStringAsync();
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





