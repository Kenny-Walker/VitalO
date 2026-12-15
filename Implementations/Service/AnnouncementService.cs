using VitalO.Entities.Workers;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;
using VitalO.Entities;

namespace VitalO.Implementations.Service
{
    public class AnnouncementService : IAnnouncementService
    {
        IAnnouncementRepo _announcementRepo;
        private IUserRepo _userRepo;
        ITeamRepo _teamRepo;
        INotificationRepo _notificationRepo;
        private IEmployeeTeamRepo _employeeTeamRepo;
        public AnnouncementService(IAnnouncementRepo announcementRepo, IUserRepo userRepo, ITeamRepo teamRepo, INotificationRepo notificationRepo, IEmployeeTeamRepo employeeTeamRepo)
        {
            _announcementRepo = announcementRepo;
            _userRepo = userRepo;
            _teamRepo = teamRepo;
            _notificationRepo = notificationRepo;
            _employeeTeamRepo = employeeTeamRepo;
        }

        public async Task<BaseResponse> CreateAnnouncement(CreateAnnouncementDto createAnnouncement)
        {
            var user = await _userRepo.GetAsync(x => x.Id == createAnnouncement.UserId);
            var team = await _teamRepo.GetAsync(x => x.Id == createAnnouncement.TeamId);
            if(user == null || team == null)
            {
                return new BaseResponse()
                {
                    Message = "Invalid User or Team",
                    Success = false
                };
            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\Announcement\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (createAnnouncement.Picture != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(createAnnouncement.Picture.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(createAnnouncement.Picture.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await createAnnouncement.Picture.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            var announcement = new Announcement()
            {
                UserId = createAnnouncement.UserId,
                TeamId = createAnnouncement.TeamId,
                AnnouncementDetails = createAnnouncement.AnnouncementDetails,
                Date = DateTime.UtcNow,
                Picture = imagePath,
            };
            await _announcementRepo.CreateAsync(announcement);
            var employeeTeam = await _employeeTeamRepo.GetAllAsync(x => x.TeamId == createAnnouncement.TeamId);
            foreach(var x in employeeTeam)
            {
                var notification = new Notification()
                {
                    UserId = x.Employee.UserId,
                    Details = $"{team.TeamName}: {announcement.AnnouncementDetails} by {announcement.User.FirstName} {announcement.User.LastName}",
                    EntityId = announcement.Id,
                    Entity = Entities.Enums.EntityType.Announcement,
                };
                await _notificationRepo.CreateAsync(notification);
            }
            return new BaseResponse()
            { 
                Message = "Announcement Created",
                Success = true
            };

        }

        public async Task<AnnouncementResponse> GetTeamAnnouncment(int TeamId)
        {
            var announcement = await _announcementRepo.GetTeamAnnouncements(TeamId);
            if(announcement == null)
            {
                return new AnnouncementResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Announcements",
                    Success = false
                };
            }
            var TeamAnnouncementList = new List<GetAnnouncementDto>();
            foreach (var x in announcement) TeamAnnouncementList.Add(GetAnnouncementDetails(x));
            return new AnnouncementResponse
            {
                Data = TeamAnnouncementList,
                Success = true,
                Message = "Accounts Retrieved Successfully"
            };
        }

        public async Task<BaseResponse> UpdateAnnouncement(UpdateAnnouncementDto updateAnnouncement)
        {
            var announcement = await _announcementRepo.GetAnnouncement(updateAnnouncement.Id);
            if(announcement == null)
            {
                return new BaseResponse()
                { 
                    Message = "Couldn't Find Announcement",
                    Success = false
                };

            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\Announcement\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (updateAnnouncement.Picture != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(updateAnnouncement.Picture.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(updateAnnouncement.Picture.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await updateAnnouncement.Picture.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            announcement.Picture = imagePath;
            announcement.AnnouncementDetails = updateAnnouncement.AnnouncementDetails;
            announcement.UserId = updateAnnouncement.UserId;
            await _announcementRepo.UpdateAsync(announcement);
            var employeeTeam = await _employeeTeamRepo.GetAllAsync(x => x.TeamId == announcement.TeamId);
            foreach (var x in employeeTeam)
            {
                var notification = new Notification()
                {
                    UserId = x.Employee.UserId,
                    Details = $"{announcement.Team.TeamName}: {announcement.AnnouncementDetails} by {announcement.User.FirstName} {announcement.User.LastName} Updated",
                    EntityId = announcement.Id,
                    Entity = Entities.Enums.EntityType.Announcement,
                };
                await _notificationRepo.CreateAsync(notification);
            }
            return new BaseResponse()
            {
                Message = "Announcement Updated",
                Success = true
            };
        }
        public GetAnnouncementDto GetAnnouncementDetails(Announcement x)
        {
            return new GetAnnouncementDto()
            {
                Id = x.Id,
                TeamId = x.TeamId,
                UserId = x.UserId,
                User = new GetUserDto()
                {
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Email = x.User.Email,
                    Picture = x.User.Picture,
                    UserType = x.User.UserType,
                },
                AnnouncementDetails = x.AnnouncementDetails,
                Picture = x.Picture,
                Date = x.Date,
            };
        }

        public async Task<BaseResponse> DeleteAnnouncement(int Id)
        {
            var announcement = await _announcementRepo.GetAnnouncement(Id);
            if (announcement == null)
            {
                return new BaseResponse()
                {
                    Message = "Announcement Not Found",
                    Success = false
                };
            }
            announcement.IsDeleted = true;
            await _announcementRepo.DeleteAsync(announcement);
            return new BaseResponse()
            {
                Message = "Announcement Deleted",
                Success = true
            };
        }
    }
}
