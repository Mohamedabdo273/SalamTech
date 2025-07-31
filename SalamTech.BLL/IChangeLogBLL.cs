using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
 
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using Localization;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IChangeLogBLL
    {
       
         
         Task<IResponse<GetChangeTypeDto>> Create(CreateChangeTypeDto createChangeTypeDto);
         Task<IResponse<GetChangeTypeDto>> CreateCreticalLog(CreateChangeTypeDto createChangeTypeDto);
        
         Task<IResponse<GetChangeTypeDto>> Update(UpdateChangeTypeDto  updateChangeTypeDto);
        Task<IResponse<List<GetChangeTypeDto>>> GetAllChanges(int StatusID);
        Task<IResponse<List<GetChangeLog_DetailsDto>>> GetAllChangesByID(int ChangeLogID);
       Task<IResponse<List<ChangeLog>>> GetAllChangesByDoctorID(int doctorID,int StatusID);
        Task<IResponse<PagedResultDto<GetDoctorDto>>> GetDoctorsWithNotifications(LogSearchInput input);
    }
}
