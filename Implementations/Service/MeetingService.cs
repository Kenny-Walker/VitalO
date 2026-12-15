using Microsoft.VisualBasic;
using VitalO.Entities;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class MeetingService : IMeetingService
    {
        IMeetingRepo _meetingRepo;
        IEmployeeTeamRepo _employeeTeamRepo;
        INotificationRepo _notificationRepo;
        private IUserRepo _userRepo;
        public MeetingService(IMeetingRepo meetingRepo, IEmployeeTeamRepo employeeTeamRepo, INotificationRepo notificationRepo, IUserRepo userRepo)
        {
            _meetingRepo = meetingRepo;
            _employeeTeamRepo = employeeTeamRepo;
            _notificationRepo = notificationRepo;
            _userRepo = userRepo;
        }

        public async Task<BaseResponse> CreateMeeting(CreateMeetingDto createMeeting)
        {
            var user = await _userRepo.GetAsync(x => x.Id == createMeeting.UserId);
            if(user == null)
            {
                return new BaseResponse()
                {
                    Message = "Invalid User",
                    Success = false
                };
            }
            var meeting = new Meeting()
            {
                UserId = createMeeting.UserId,
                TeamId = createMeeting.TeamId,
                MeetingName = createMeeting.MeetingName,
                MeetingPurpose = createMeeting.MeetingPurpose,
                Date = createMeeting.Date,
            };
            await _meetingRepo.CreateAsync(meeting);
            var employeeteam = await _employeeTeamRepo.GetAllAsync(x => x.TeamId == meeting.TeamId);
            foreach (var x in employeeteam)
            {
                var Notification = new Notification()
                {
                    UserId = x.Employee.UserId,
                    EntityId = meeting.Id,
                    Entity = Entities.Enums.EntityType.Meeting,
                    Details = $"{meeting.MeetingName} set on {meeting.Date.Date} at {meeting.Date.TimeOfDay}"
                };
                await _notificationRepo.CreateAsync(Notification);
            }
            return new BaseResponse()
            {
                Message = "Meeting Set",
                Success = true
            };
        }

        public async Task<MeetingResponse> GetTeamMeeting(int TeamId)
        {
            var meeting = await _meetingRepo.GetMeetings(TeamId);
            if (meeting == null)
            {
                return new MeetingResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve Meetings",
                    Success = false
                };
            }
            var MeetingList = new List<GetMeetingDto>();
            foreach (var x in meeting) MeetingList.Add(GetMeetingDetails(x));
            return new MeetingResponse
            {
                Data = MeetingList,
                Success = true,
                Message = "Meetings Retrieved"
            };
        }

        public async Task<BaseResponse> UpdateMeeting(UpdateMeetingDto updateMeeting)
        {
            var meeting = await _meetingRepo.GetMeeting(updateMeeting.Id);
            if(meeting == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Get Meeting",
                    Success = false
                };
            }
            meeting.MeetingLink = updateMeeting.MeetingLink;
            meeting.MeetingName = updateMeeting.MeetingName;
            meeting.MeetingPurpose = updateMeeting.MeetingPurpose;
            meeting.Date = updateMeeting.Date;
            await _meetingRepo.UpdateAsync(meeting);
            var employeeteam = await _employeeTeamRepo.GetAllAsync(x => x.TeamId == meeting.TeamId);
            foreach(var x in employeeteam)
            {
                var Notification = new Notification()
                {
                    UserId = x.Employee.UserId,
                    EntityId = meeting.Id,
                    Entity = Entities.Enums.EntityType.Meeting,
                    Details = $"{meeting.MeetingName} now set on {meeting.Date.Date} at {meeting.Date.TimeOfDay}"
                };
                await _notificationRepo.CreateAsync(Notification);
            }
            return new BaseResponse()
            {
                Message = "Meeting Updated",
                Success = true
            };
        }
        public GetMeetingDto GetMeetingDetails(Meeting x)
        {
            return new GetMeetingDto()
            {
                Id = x.Id,
                TeamId = x.TeamId,
                UserId = x.UserId,
                MeetingName = x.MeetingName,
                MeetingPurpose = x.MeetingPurpose,
                MeetingLink = x.MeetingLink,
                Date = x.Date,
                User = new GetUserDto()
                {
                    Id = x.User.Id,
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Email = x.User.Email,
                    Picture = x.User.Picture,
                    PhoneNumber = x.User.PhoneNumber
                },
            };
        }

        public async Task<BaseResponse> CancelMeeting(int Id)
        {
            var meeting = await _meetingRepo.GetMeeting(Id);
            if (meeting == null)
            {
                return new BaseResponse()
                {
                    Message = "Meeting Not Found",
                    Success = false
                };
            }
            meeting.IsDeleted = true;
            await _meetingRepo.DeleteAsync(meeting);
            var employeeteam = await _employeeTeamRepo.GetAllAsync(x => x.TeamId == meeting.TeamId);
            foreach (var x in employeeteam)
            {
                var notification = new Notification()
                {
                    UserId = null,
                    EntityId = meeting.Id,
                    Entity = Entities.Enums.EntityType.Meeting,
                    Details = $"{meeting.MeetingName} set on {meeting.Date.Date} at {meeting.Date.TimeOfDay} has been cancelled"
                };
                await _notificationRepo.CreateAsync(notification);
            }
            return new BaseResponse()
            {
                Message = "Meeting Cancelled",
                Success = true
            };
        }
    }
}
