using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using SalamTech.BLL.Enums;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IUserBLL
    {
        Task<IResponse<GetUserDto>> Login(UserLoginDto userLoginDto,string Lang);

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Creates a new User. </summary>
        ///
        /// <param name="userDto">  The user dto. </param>
        ///
        /// <returns>   Created User. </returns>
        ///-------------------------------------------------------------------------------------------------

        Task<IResponse<GetUserDto>> Create(CreateUserDto userDto, bool IsVerified);
        Task<IResponse<GetUserDto>> CreateAnonymosPatient(CreateUserDto userDto);
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Check User email or phone exist. </summary>
        ///
        /// <param name="userDto">  The user dto. </param>
        ///
        /// <returns>   Check uniquness for email or phone for User. </returns>
        ///-------------------------------------------------------------------------------------------------
        Task<IResponse<GetUserDto>> CheckUniquessUser(CreateUserDto userDto);
        Task<IResponse<GetUserDto>> CheckExist(ResendCodeDTO userDto);

        Task<IResponse<VerificationCodeDto>> SendVerification();

        Task<IResponse<VerificationCodeDto>> RestPassword(UserForgetPasswordDto userForgetPasswordDto);

        Task<IResponse<GetUserDto>> UpdateUserPassword(UserUpdatePasswordDto userUpdatePasswordDto);
        Task<IResponse<PagedResultDto<GetUserInfoDto>>> GetAllCSUsers(PagedResultRequestDto pagedResultRequestDto);
        Task<IResponse<PagedResultDto<GetUSerNotVerify>>> GetAllUserNotVerified(PagedResultRequestDto pagedResultRequestDto);

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Set user verified . </summary>
        ///
        /// <param name="userDto">  The user dto. </param>
        ///
        /// <returns>   GetUserDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        Task<IResponse<GetUserDto>> VerifyUser(CreateUserDto userDto);

        Task<IResponse<GetUserDto>> CreateUserByCs(CreateUserByCSDto userDto);
        Task<IResponse<OperationStatues>> DeleteUser(int userId);
        Task<IResponse<OperationStatues>> DeleteUserWithRelations(int userId);
        Task<IResponse<OperationStatues>>  CheckToken();
        Task<IResponse<GetUserDto>> ChangeserPassword(UserUpdatePasswordDto userUpdatePasswordDto);
        Task<IResponse<OperationStatues>> DoctorStatus(DoctorStatus doctorStatus,int userId);
        Task<IResponse<OperationStatues>>  Signout(int UserID);
        Task<IResponse<NotificationDTO>> Getnotifications(int UserID);
        Task<IResponse<OperationStatues>>  UpdateNotification(int UserID);
        Task<IResponse<GetUSerNotVerify>> MakeUserVerify(int userId);
        Task<IResponse<PagedResultDto<GetDoctorDto>>> GetAllInActiveDoctors(PagedResultRequestDto pagedResultRequestDto,string lang);
        Task<IResponse<List<GetAllUserTypesDto>>> GetAllUserTypes( string lang);

        Task<IResponse<User>> GetUser(int UserId);

        Task<IResponse<VerificationCodeDto>> SendOTPByWhatsApp(string phone);

        Task<IResponse<bool>> VerifyOTP(string phone, string otp);

        Task<IResponse<OperationStatues>> RemoveUserByPhone(string phone, int userTypeId);
    }
}
