using AutoMapper;
using Localization;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Queue;
using SalamTech.Repositroy.Base;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class QueueBLL : BaseBLL, IQueueBLL
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<PatientQueueTicket> _queueTicketRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<HealthEntity> _healthEntityRepository;
        private readonly IRepository<PatientAppointment> _patientAppointmentRepository;
        private readonly IPatientBLL _patientBLL;

        private const int DefaultAvgServiceTimeMinutes = 15;
        private static readonly DateTime QueueEpoch = new DateTime(2024, 1, 1);

        public QueueBLL(IUnitOfWork unitOfWork, IMapper mapper,
            IRepository<PatientQueueTicket> queueTicketRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<HealthEntity> healthEntityRepository,
            IRepository<PatientAppointment> patientAppointmentRepository,
            IPatientBLL patientBLL) : base(mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _queueTicketRepository = queueTicketRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _healthEntityRepository = healthEntityRepository;
            _patientAppointmentRepository = patientAppointmentRepository;
            _patientBLL = patientBLL;
        }

        private static decimal ToQueuePosition(DateTime dateTime) => (decimal)(dateTime - QueueEpoch).TotalMinutes;

        private IQueryable<PatientQueueTicket> GetDayTicketsQuery(int healthEntityId, int? healthEntityDoctorId, DateTime queueDate)
        {
            var date = queueDate.Date;
            return _queueTicketRepository.Where(t => t.HealthEntityId == healthEntityId
                && t.HealthEntityDoctorId == healthEntityDoctorId
                && t.QueueDate == date);
        }

        private async Task<int> GetTicketPositionAsync(PatientQueueTicket ticket)
        {
            var count = await GetDayTicketsQuery(ticket.HealthEntityId, ticket.HealthEntityDoctorId, ticket.QueueDate)
                .Where(t => t.Status != (int)QueueTicketStatus.Cancelled && t.QueuePosition < ticket.QueuePosition)
                .CountAsync();
            return count + 1;
        }

        private async Task<int> GetPeopleAheadAsync(PatientQueueTicket ticket)
        {
            return await GetDayTicketsQuery(ticket.HealthEntityId, ticket.HealthEntityDoctorId, ticket.QueueDate)
                .Where(t => t.Status == (int)QueueTicketStatus.Waiting && t.QueuePosition < ticket.QueuePosition)
                .CountAsync();
        }

        private async Task<PatientQueueTicket> GetFrontOfQueueAsync(int healthEntityId, int? healthEntityDoctorId, DateTime queueDate)
        {
            return await GetDayTicketsQuery(healthEntityId, healthEntityDoctorId, queueDate)
                .Where(t => t.Status == (int)QueueTicketStatus.Waiting)
                .OrderBy(t => t.QueuePosition)
                .FirstOrDefaultAsync();
        }

        private async Task<GetQueueTicketDto> BuildTicketDtoAsync(PatientQueueTicket ticket)
        {
            return new GetQueueTicketDto
            {
                Id = ticket.Id,
                TicketPosition = await GetTicketPositionAsync(ticket),
                PatientName = ticket.Patient?.FullName,
                Status = ticket.Status,
                StatusName = ((QueueTicketStatus)ticket.Status).ToString(),
                IsWalkIn = ticket.IsWalkIn,
                OriginalBookingTime = ticket.SlotTime,
                CheckInTime = ticket.CheckInTime,
                ServiceStartTime = ticket.ServiceStartTime,
                DoctorName = ticket.HealthEntityDoctor?.Doctor?.FullName?.Replace('*', ' '),
                DepartmentName = ticket.HospitalDepartment?.Name
            };
        }

        public async Task<IResponse<GetQueueTicketDto>> CreateTicketFromAppointmentAsync(int patientAppointmentId)
        {
            var response = new Response<GetQueueTicketDto>();
            try
            {
                var appointment = await _patientAppointmentRepository.GetAsync(a => a.Id == patientAppointmentId);
                if (appointment == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.NoData;
                    return response;
                }

                var existingTicket = await _queueTicketRepository.GetAsync(t => t.PatientAppointmentId == patientAppointmentId);
                if (existingTicket != null)
                {
                    response.Data = await BuildTicketDtoAsync(existingTicket);
                    return response;
                }

                int? healthEntityDoctorId = appointment.DoctorWorkingDayTime?.DoctorWorkingDay?.HealthEntityDoctorId;
                int healthEntityId = 0;
                int? departmentId = null;

                if (healthEntityDoctorId.HasValue)
                {
                    var healthEntityDoctor = _healthEntityDoctorRepository.GetById(healthEntityDoctorId.Value);
                    if (healthEntityDoctor != null)
                    {
                        healthEntityId = healthEntityDoctor.HealthEntityId;
                        departmentId = healthEntityDoctor.DepartmentId;
                    }
                }

                if (healthEntityId == 0)
                {
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = ErrorMessage.InternalServerError;
                    return response;
                }

                var ticket = new PatientQueueTicket
                {
                    HealthEntityId = healthEntityId,
                    HospitalDepartmentId = departmentId,
                    HealthEntityDoctorId = healthEntityDoctorId,
                    PatientId = appointment.PatientId,
                    PatientAppointmentId = appointment.Id,
                    QueueDate = appointment.AppointmentDate.Date,
                    SlotTime = appointment.AppointmentDate,
                    QueuePosition = ToQueuePosition(appointment.AppointmentDate),
                    Status = (int)QueueTicketStatus.Waiting,
                    IsWalkIn = false,
                    CreatedDate = DateTime.Now
                };

                await _queueTicketRepository.AddAsync(ticket);
                _unitOfWork.Commit();

                response.Data = await BuildTicketDtoAsync(ticket);
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetQueueTicketDto>> CreateWalkInTicketAsync(CreateWalkInQueueTicketDto dto, int userId)
        {
            var response = new Response<GetQueueTicketDto>();
            try
            {
                var patientId = _patientBLL.GetPatientIdByUSerId(userId);
                var now = DateTime.Now;

                var ticket = new PatientQueueTicket
                {
                    HealthEntityId = dto.HealthEntityId,
                    HospitalDepartmentId = dto.HospitalDepartmentId,
                    HealthEntityDoctorId = dto.HealthEntityDoctorId,
                    PatientId = patientId,
                    QueueDate = now.Date,
                    SlotTime = now,
                    QueuePosition = ToQueuePosition(now),
                    Status = (int)QueueTicketStatus.Waiting,
                    IsWalkIn = true,
                    CheckInTime = now,
                    CreatedDate = now
                };

                await _queueTicketRepository.AddAsync(ticket);
                _unitOfWork.Commit();

                response.Data = await BuildTicketDtoAsync(ticket);
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetQueueBoardDto>> GetQueueBoardAsync(GetQueueBoardRequestDto request, string lang)
        {
            var response = new Response<GetQueueBoardDto>();
            try
            {
                var queueDate = (request.QueueDate ?? DateTime.Now).Date;
                var query = _queueTicketRepository.Where(t => t.HealthEntityId == request.HealthEntityId
                    && t.QueueDate == queueDate);

                var waitingTickets = await query.Where(t => t.Status == (int)QueueTicketStatus.Waiting)
                    .OrderBy(t => t.QueuePosition)
                    .ToListAsync();

                var board = new GetQueueBoardDto();
                var nowServing = waitingTickets.FirstOrDefault();
                if (nowServing != null)
                {
                    board.CurrentlyServingTicketId = nowServing.Id;
                    board.CurrentlyServingPosition = await GetTicketPositionAsync(nowServing);
                    board.CurrentlyServingPatientName = nowServing.Patient?.FullName;
                }

                foreach (var ticket in waitingTickets)
                {
                    board.WaitingList.Add(await BuildTicketDtoAsync(ticket));
                }

                response.Data = board;
            }
            catch (Exception)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetPatientQueueStatusDto>> GetPatientQueueStatusAsync(int patientAppointmentId)
        {
            var response = new Response<GetPatientQueueStatusDto>();
            try
            {
                var ticket = await _queueTicketRepository.GetAsync(t => t.PatientAppointmentId == patientAppointmentId);
                if (ticket == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.NoData;
                    return response;
                }

                var frontOfQueue = await GetFrontOfQueueAsync(ticket.HealthEntityId, ticket.HealthEntityDoctorId, ticket.QueueDate);
                var peopleAhead = await GetPeopleAheadAsync(ticket);
                var avgServiceMinutes = ticket.HealthEntity?.AvgServiceTimeMinutes ?? DefaultAvgServiceTimeMinutes;

                response.Data = new GetPatientQueueStatusDto
                {
                    TicketId = ticket.Id,
                    TicketPosition = await GetTicketPositionAsync(ticket),
                    PatientName = ticket.Patient?.FullName,
                    Status = ticket.Status,
                    StatusName = ((QueueTicketStatus)ticket.Status).ToString(),
                    IsWalkIn = ticket.IsWalkIn,
                    OriginalBookingTime = ticket.SlotTime,
                    CheckInTime = ticket.CheckInTime,
                    ServiceStartTime = ticket.ServiceStartTime,
                    DoctorName = ticket.HealthEntityDoctor?.Doctor?.FullName?.Replace('*', ' '),
                    DepartmentName = ticket.HospitalDepartment?.Name,
                    CurrentlyServingPosition = frontOfQueue != null ? (int?)await GetTicketPositionAsync(frontOfQueue) : null,
                    PeopleAhead = peopleAhead,
                    EstimatedWaitMinutes = peopleAhead * avgServiceMinutes
                };
            }
            catch (Exception)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> CompleteAsync(QueueTicketActionDto dto)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var ticket = _queueTicketRepository.GetById(dto.TicketId);
                if (ticket == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.NoData;
                    return response;
                }

                ticket.Status = (int)QueueTicketStatus.Completed;
                ticket.ServiceEndTime = DateTime.Now;
                _queueTicketRepository.Update(ticket);

                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> CancelAsync(CancelQueueTicketDto dto)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var ticket = _queueTicketRepository.GetById(dto.TicketId);
                if (ticket == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.NoData;
                    return response;
                }

                ticket.Status = (int)QueueTicketStatus.Cancelled;
                ticket.CancelReason = dto.CancelReason;
                _queueTicketRepository.Update(ticket);

                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> UpdateQueueSettingsAsync(UpdateQueueSettingsDto dto)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var healthEntity = _healthEntityRepository.GetById(dto.HealthEntityId);
                if (healthEntity == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.NoData;
                    return response;
                }

                healthEntity.AvgServiceTimeMinutes = dto.AvgServiceTimeMinutes;
                healthEntity.QueueGracePeriodMinutes = dto.QueueGracePeriodMinutes;
                _healthEntityRepository.Update(healthEntity);

                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }
    }
}
