using AutoMapper;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Day;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SalamTech.DTO.CRM;
using System.Linq;
namespace SalamTech.BLL
{

    public class CRMBLL : ICRMBLL
    {

        private IRepository<CRM_Inqury> _inquryRepository;
        private IRepository<CRM_Activities> _activityRepository;
        private IRepository<CRM_Tickets> _ticketsRepository;
        private IRepository<User> _userRepository;
        //  private IRepository<CRM_Ticket_Reply> _replyRepository;



        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CRMBLL(
            IMapper mapper, IUnitOfWork unitOfWork
            , IRepository<CRM_Inqury> inquryRepository
            , IRepository<CRM_Activities> activityRepository
            , IRepository<User> userRepository
            , IRepository<CRM_Tickets> ticketsRepository
            //   , IRepository<CRM_Ticket_Reply> replyRepository



            )
        {

            _mapper = mapper;
            _unitOfWork = unitOfWork;

            _inquryRepository = inquryRepository;
            _activityRepository = activityRepository;
            _userRepository = userRepository;
            _ticketsRepository = ticketsRepository;
            // _replyRepository = replyRepository;


        }


        public async Task<IResponse<List<GetInquryDTO>>> GetMainInqueries()
        {

            var response = new Response<List<GetInquryDTO>>();

            var inqury = await _inquryRepository.GetManyAsync(a => a.Parent_InquryId == null);
            response.Data = _mapper.Map<List<GetInquryDTO>>(inqury);
            return response;
        }

        public async Task<IResponse<List<GetInquryDTO>>> GetSubInqueries(int ParentID)
        {
            var response = new Response<List<GetInquryDTO>>();

            var inqury = await _inquryRepository.GetManyAsync(a => a.Parent_InquryId == ParentID);

            response.Data = _mapper.Map<List<GetInquryDTO>>(inqury);
            return response;
        }
         
        public async Task<IResponse<OperationStatues>> CreateActivity(CreateActivitiesDTO createActivitiesDTO,int UserID)
        {
            //  var pat = _patientRepository.Get(pat => pat.UserId == userId);
            var response = new Response<OperationStatues>();
            try
            {
                var activities = _mapper.Map<CRM_Activities>(createActivitiesDTO);
                activities.ActivityDate = DateTime.Now.AddHours(3);
                activities.CreatedByUserID = UserID;
                var outputEntity = await _activityRepository.AddAsync(activities);

                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
            }

            return response;
        }

        public async Task<IResponse<List<GetActivitiesDTO>>> GetActivitiesByUserID(int UserID, string lang)
        {
            var response = new Response<List<GetActivitiesDTO>>();
            try
            {
                var inqury = _activityRepository.Where(a => a.UserID == UserID);
                var data = _mapper.Map<List<GetActivitiesDTO>>(inqury);
                foreach (var item in data)
                {
                    var inqSub = _inquryRepository.GetById(item.Inquiries);
                    var inqmain = inqSub?.Parent_InquryId.HasValue == true
                        ? _inquryRepository.GetById(inqSub.Parent_InquryId.Value)
                        : null;
                    var CUser = _userRepository.GetById(item.CreatedByUserID);
                    var User = _userRepository.GetById(item.UserID);
                    item.CreatedByUserName = CUser?.Name?.Replace('*', ' ');
                    item.UserName = User?.Name?.Replace('*', ' ');
                    item.UserPhone = User?.Phone;
                    if (lang == "en")
                    {
                        item.InquiriesSubName = inqSub?.Name;
                        item.InquiriesMainName = inqmain?.Name ?? inqSub?.Name;
                    }
                    else
                    {
                        item.InquiriesSubName = inqSub?.NameAr;
                        item.InquiriesMainName = inqmain?.NameAr ?? inqSub?.NameAr;
                    }
                }
                response.Data = data;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return response;
        }
        public async Task<IResponse<GetActivitiesDTO>> GetActivitiesByID(int ID, string lang)
        {
            var response = new Response<GetActivitiesDTO>();
            try
            {
                var inqury = _activityRepository.GetById(ID);
                var data = _mapper.Map<GetActivitiesDTO>(inqury);

                var inqSub = _inquryRepository.GetById(data.Inquiries);
                var inqmain = inqSub?.Parent_InquryId.HasValue == true
                    ? _inquryRepository.GetById(inqSub.Parent_InquryId.Value)
                    : null;
                var CUser = _userRepository.GetById(data.CreatedByUserID);
                var User = _userRepository.GetById(data.UserID);
                data.CreatedByUserName = CUser?.Name?.Replace('*', ' ');
                data.UserName = User?.Name?.Replace('*', ' ');
                data.UserPhone = User?.Phone;
                if (lang == "en")
                {
                    data.InquiriesSubName = inqSub?.Name;
                    data.InquiriesMainName = inqmain?.Name ?? inqSub?.Name;
                }
                else
                {
                    data.InquiriesSubName = inqSub?.NameAr;
                    data.InquiriesMainName = inqmain?.NameAr ?? inqSub?.NameAr;
                }

                response.Data = data;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return response;
        }
        public Task<IResponse<List<GetActivitiesDTO>>> GetAllActivities()
        {
            throw new NotImplementedException();
        }

        public async Task<IResponse<OperationStatues>> CreateTicket(CreateTicketsDTO createTicketsDTO, int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var tickets = _mapper.Map<CRM_Tickets>(createTicketsDTO);
                tickets.CreateDate = DateTime.Now.AddHours(3);
                tickets.CreatedByUserID = userId;
                if (!createTicketsDTO.ActivityID.HasValue && !createTicketsDTO.ParentID.HasValue)
                {
                    _unitOfWork.Dispose();
                    response.Data = new OperationStatues { Statues = false };
                    response.Success = false;
                    response.MessageCode = 500;

                }
                else if (createTicketsDTO.ParentID.HasValue)
                {
                    var Ptickets = _ticketsRepository.GetById(createTicketsDTO.ParentID.Value);
                    tickets.ActivityID = Ptickets.ActivityID;
                }
                var outputEntity = await _ticketsRepository.AddAsync(tickets);

                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
            }

            return response;
        }

        public async Task<IResponse<List<GetTicketsDTO>>> GetTicketsByDoctorUserID(int UserID, string lang)
        {
            var response = new Response<List<GetTicketsDTO>>();
            var ticketsDTOs = new List<GetTicketsDTO>();
            var activities = _activityRepository.Where(a => a.UserID == UserID);
            foreach (var activity in activities)
            {
                var tickets = _ticketsRepository.Where(a => a.ActivityID == activity.Id);
                var ticketsDTO = _mapper.Map<List<GetTicketsDTO>>(tickets);

                foreach (var item in ticketsDTO)
                {
                    var activityDTO = _activityRepository.GetById(item.ActivityID);
                    var data = _mapper.Map<GetActivitiesDTO>(activityDTO);
                    var inqSub = _inquryRepository.GetById(activityDTO.Inquiries);
                    var inqmain = _inquryRepository.GetById(inqSub.Parent_InquryId.Value);
                    var CUser = _userRepository.GetById(item.CreatedByUserID);
                   
                    var User = _userRepository.GetById(activityDTO.UserID);
                    data.CreatedByUserName = CUser.Name.Replace('*', ' ');
                    item.CreatedByUserName = CUser.Name.Replace('*', ' ');
                    var AUser = _userRepository.GetById(item.AssignedToUserID);
                    item.AssignedToUserIDName = AUser.Name.Replace('*', ' ');
                    data.UserName = User.Name.Replace('*', ' ');
                    data.UserPhone = User.Phone;
                    if (lang == "en")
                    {

                        data.InquiriesSubName = inqSub.Name;
                        data.InquiriesMainName = inqmain.Name;

                    }
                    else
                    {

                        data.InquiriesSubName = inqSub.NameAr;
                        data.InquiriesMainName = inqmain.NameAr;



                    }
                    item.activitiesDTO = data;


                }
                ticketsDTOs.AddRange(ticketsDTO);
            }
            response.Data = ticketsDTOs;
            return response;
        }
        public async Task<IResponse<List<GetTicketsDTO>>> GetTicketsByUserID(int UserID, string lang)
        {
            var response = new Response<List<GetTicketsDTO>>();


            var tickets = _ticketsRepository.Where(a => a.AssignedToUserID == UserID);
            var ticketsDTO = _mapper.Map<List<GetTicketsDTO>>(tickets);
            foreach (var item in ticketsDTO)
            {
                var activityDTO = _activityRepository.GetById(item.ActivityID);
                var data = _mapper.Map<GetActivitiesDTO>(activityDTO);
                var inqSub = _inquryRepository.GetById(activityDTO.Inquiries);
                var inqmain = _inquryRepository.GetById(inqSub.Parent_InquryId.Value);
                var CUser = _userRepository.GetById(item.CreatedByUserID);
                var User = _userRepository.GetById(activityDTO.UserID);
                data.CreatedByUserName = CUser.Name.Replace('*', ' ');
                var AUser = _userRepository.GetById(item.AssignedToUserID);
                item.AssignedToUserIDName = AUser.Name.Replace('*', ' ');
                data.UserName = User.Name.Replace('*', ' ');
                data.UserPhone = User.Phone;
                if (lang == "en")
                {

                    data.InquiriesSubName = inqSub.Name;
                    data.InquiriesMainName = inqmain.Name;

                }
                else
                {

                    data.InquiriesSubName = inqSub.NameAr;
                    data.InquiriesMainName = inqmain.NameAr;



                }
                item.activitiesDTO = data;


            }
            response.Data = ticketsDTO;
            return response;
        }

        public async Task<IResponse<List<GetTicketsDTO>>> GetTicketsByCreateUserID(int UserID, string lang)
        {
            var response = new Response<List<GetTicketsDTO>>();


            var tickets = _ticketsRepository.Where(a => a.CreatedByUserID == UserID);
            var ticketsDTO = _mapper.Map<List<GetTicketsDTO>>(tickets);
            foreach (var item in ticketsDTO)
            {
                var activityDTO = _activityRepository.GetById(item.ActivityID);
                var data = _mapper.Map<GetActivitiesDTO>(activityDTO);
                var inqSub = _inquryRepository.GetById(activityDTO.Inquiries);
                var inqmain = _inquryRepository.GetById(inqSub.Parent_InquryId.Value);
                var CUser = _userRepository.GetById(item.CreatedByUserID);
                var User = _userRepository.GetById(activityDTO.UserID);
                data.CreatedByUserName = CUser.Name.Replace('*', ' ');
                var AUser = _userRepository.GetById(item.AssignedToUserID);
                item.AssignedToUserIDName = AUser.Name.Replace('*', ' ');
                data.UserName = User.Name.Replace('*', ' ');
                data.UserPhone = User.Phone;
                if (lang == "en")
                {

                    data.InquiriesSubName = inqSub.Name;
                    data.InquiriesMainName = inqmain.Name;

                }
                else
                {

                    data.InquiriesSubName = inqSub.NameAr;
                    data.InquiriesMainName = inqmain.NameAr;



                }
                item.activitiesDTO = data;


            }
            response.Data = ticketsDTO;
            return response;
        }
        private GetTicketsDTO getTicketByID(int ID, string lang)
        {
            
           var tickets = _ticketsRepository.GetById(ID);
            var ticketsDTO = _mapper.Map<GetTicketsDTO>(tickets);
            //foreach (var item in ticketsDTO)
            //{
            //var activityDTO = _activityRepository.GetById(ticketsDTO.ActivityID);
            //var data = _mapper.Map<GetActivitiesDTO>(activityDTO);
            //var inqSub = _inquryRepository.GetById(activityDTO.Inquiries);
            //var inqmain = _inquryRepository.GetById(inqSub.Parent_InquryId.Value);
            var CUser = _userRepository.GetById(ticketsDTO.CreatedByUserID);
          // var User = _userRepository.GetById(activityDTO.UserID);
            ticketsDTO.CreatedByUserName = CUser.Name.Replace('*', ' ');
            var AUser = _userRepository.GetById(ticketsDTO.AssignedToUserID);
            ticketsDTO.AssignedToUserIDName = AUser.Name.Replace('*', ' ');
            //data.UserName = User.Name.Replace('*', ' ');
            //data.UserPhone = User.Phone;
            //if (lang == "en")
            //{

            //    data.InquiriesSubName = inqSub.Name;
            //    data.InquiriesMainName = inqmain.Name;

            //}
            //else
            //{

            //    data.InquiriesSubName = inqSub.NameAr;
            //    data.InquiriesMainName = inqmain.NameAr;



            //}
            //ticketsDTO.activitiesDTO = data;
            var replies = _ticketsRepository.Where(a => a.ParentID == ID);
            var repliesDTO = new List<GetTicketsDTO>();
            foreach (var replie in replies)
            {
                var rep = getTicketByID(replie.Id, lang);
                reps.Add(rep);
                repliesDTO.Add(rep);
            }
            //reps.AddRange(repliesDTO);
            ticketsDTO.replyDTOs = repliesDTO;
            return ticketsDTO;

        }
        public List<GetTicketsDTO> reps = new List<GetTicketsDTO>();
        public async Task<IResponse<GetTicketsDTO>> GetTicketsByID(int ID, string lang)
        {
            var response = new Response<GetTicketsDTO>();
            reps = new List<GetTicketsDTO>();
            GetTicketsDTO ticket = getTicketByID(ID, lang);
            ticket.replyDTOs=reps.OrderBy(a=>a.Id).ToList();    



            //}
            response.Data = ticket;
            return response;
        }
        //public async Task<IResponse<List<GetTicketsDTO>>> GetTicketsByCreateUserID(int UserID, string lang)
        //{
        //    var response = new Response<List<GetTicketsDTO>>();


        //    var tickets = _ticketsRepository.GetAllList();

        //    var ticketsDTO = _mapper.Map<List<GetTicketsDTO>>(tickets);
        //    foreach (var item in tickets)
        //    {
        //        var activityDTO = _activityRepository.GetById(item.ActivityID);
        //        var data = _mapper.Map<GetActivitiesDTO>(activityDTO);
        //        var inqSub = _inquryRepository.GetById(activityDTO.Inquiries);
        //        var inqmain = _inquryRepository.GetById(inqSub.Parent_InquryId.Value);
        //        var CUser = _userRepository.GetById(item.CreatedByUserID.Value);
        //        var User = _userRepository.GetById(activityDTO.UserID);
        //        data.CreatedByUserName = CUser.Name.Replace('*', ' ');
        //        data.UserName = User.Name.Replace('*', ' ');
        //        data.UserPhone = User.Phone;
        //        if (lang == "en")
        //        {

        //            data.InquiriesSubName = inqSub.Name;
        //            data.InquiriesMainName = inqmain.Name;

        //        }
        //        else
        //        {

        //            data.InquiriesSubName = inqSub.NameAr;
        //            data.InquiriesMainName = inqmain.NameAr;



        //        }
        //        //item.activitiesDTO = data;
        //        //var replies = _replyRepository.Where(a => a.TicketId == item.Id);
        //        //var repliesDTO = _mapper.Map<List<GetTicketReplyDTO>>(replies);
        //        //item.replyDTOs = repliesDTO;

        //    }
        //    response.Data = ticketsDTO;
        //    return response;
        //}

        public Task<IResponse<List<GetTicketsDTO>>> GetAllTickets()
        {
            throw new NotImplementedException();
        }

        public async Task<IResponse<OperationStatues>> UpdateTicket(UpdateTicketsDTO updateTicketsDTO)
        {
            var response = new Response<OperationStatues>();
            try
            {


                var ticket = await _ticketsRepository.GetByIdAsync(updateTicketsDTO.ID);
                if (ticket != null)
                {
                    ticket.Status = updateTicketsDTO.Status;
                    ticket.Priority = updateTicketsDTO.Priority;
                    ticket.Comment = updateTicketsDTO.Comment;
                    _unitOfWork.Commit();

                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;
                }
                else
                {
                    response.Data = new OperationStatues { Statues = false };
                    response.Success = false;
                    response.MessageCode = 500;
                }
            }
            catch
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;

            }
            return response;
        }
    }
}
