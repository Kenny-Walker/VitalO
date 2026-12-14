using VitalO.Entities;
using VitalO.Entities.Workers;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class TeamService : ITeamService
    {
        IUserRepo _userRepo;
        ITeamRepo _teamRepo;
        IEmployeeRepo _employeeRepo;
        IEmployeeTeamRepo _employeeTeamRepo;
        INotificationRepo _notificationRepo;
        IOwnerRepo _ownerRepo;
        public TeamService(IUserRepo userRepo, ITeamRepo teamRepo, IEmployeeRepo employeeRepo, IEmployeeTeamRepo employeeTeamRepo, INotificationRepo notificationRepo, IOwnerRepo ownerRepo)
        {
            _userRepo = userRepo;
            _teamRepo = teamRepo;
            _employeeRepo = employeeRepo;
            _employeeTeamRepo = employeeTeamRepo;
            _notificationRepo = notificationRepo;
            _ownerRepo = ownerRepo;
        }

        public async Task<BaseResponse> AddEmployeeTeam(AddEmployeeTeamDto addEmployee)
        {
            var employee = await _employeeRepo.GetEmployeeByUserId(addEmployee.UserId);
            var team = await _teamRepo.GetTeam(addEmployee.TeamId);
            if (employee == null || team == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to get employee or team",
                    Success = false
                };
            }
            var teamEmployee = new EmployeeTeam()
            {
                UserId = addEmployee.UserId,
                TeamId = addEmployee.TeamId
            };
            await _employeeTeamRepo.CreateAsync(teamEmployee);
            var notification = new Notification()
            {
                UserId = addEmployee.UserId,
                EntityId = team.Id,
                Entity = Entities.Enums.EntityType.Team,
                Details = $"You've been added to the team {team.TeamName}"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = $"New Team Member Added To {team.TeamName}",
                Success = true
            };

        }

        public async Task<BaseResponse> CreateTeam(CreateTeamDto createTeam)
        {
            var owner = await _ownerRepo.GetOwnerByUserId(createTeam.UserId);
            var employee = await _employeeRepo.GetEmployeeByUserId(createTeam.UserId);
            if(owner == null || employee == null)
            {
                return new BaseResponse()
                {
                    Message = "Invalid User",
                    Success = false
                };
            }
            var team = new Team()
            {
                TeamName = createTeam.TeamName,
                teamType = createTeam.teamType
            };
            await _teamRepo.CreateAsync(team);
            if (owner != null)
            {
                var teamOwner = new EmployeeTeam()
                {
                    UserOwnerId = createTeam.UserId,
                    TeamId = team.Id
                };
                await _employeeTeamRepo.CreateAsync(teamOwner);
                return new BaseResponse()
                {
                    Message = "Team Created Successfully",
                    Success = true
                };
            }
            var teamEmployee = new EmployeeTeam()
            {
                UserId = createTeam.UserId,
                TeamId = team.Id
            };
            await _employeeTeamRepo.CreateAsync(teamEmployee);
            return new BaseResponse()
            {
                Message = "Team Created Successfully",
                Success = true
            };
        }
        public async Task<BaseResponse> UpdateTeam(UpdateTeamDto updateTeam)
        {
            var team = await _teamRepo.GetTeam(updateTeam.TeamId);
            if (team == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Fetch Team ",
                    Success = false
                };
            }
            team.TeamName = updateTeam.TeamName;
            await _teamRepo.UpdateAsync(team);
            return new BaseResponse()
            {
                Message = "Team Updated Successfully",
                Success = true
            };
        }

        public async Task<BaseResponse> DeleteTeam(int Id)
        {
            var team = await _teamRepo.GetTeam(Id);
            if(team == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Fetch Team ",
                    Success = false
                };
            }
            team.IsDeleted = true;
            await _teamRepo.DeleteAsync(team);
            return new BaseResponse()
            {
                Message = "Team Deleted Successfully",
                Success = true
            };
        }

        public async Task<TeamResponse> GetTeams()
        {
            var team = await _teamRepo.GetTeams();
            if (team == null)
            {
                return new TeamResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Teams",
                    Success = false
                };
            }
            var teamList = new List<GetTeamDto>();
            foreach (var x in team) teamList.Add(GetTeamDetails(x));
            return new TeamResponse
            {
                Data = teamList,
                Success = true,
                Message = "teames Retrieved"
            };
        }

        public GetTeamDto GetTeamDetails(Team x)
        {
            return new GetTeamDto()
            {
                Id = x.Id,
                TeamName = x.TeamName,
                teamType = x.teamType,
                Employees = x.Employees.Select(e => new GetEmployeeTeamDto()
                {
                    Employee = new GetEmployeeDto()
                    {
                        Id = e.Employee.Id,
                        isFired = e.Employee.isFired,
                        StoreId = e.Employee.StoreId,
                        UserId = e.Employee.UserId,
                        User = new GetUserDto()
                        {
                            Id = e.Employee.User.Id,
                            FirstName = e.Employee.User.FirstName,
                            LastName = e.Employee.User.LastName,
                            Email = e.Employee.User.Email,
                            PhoneNumber = e.Employee.User.PhoneNumber,
                            Picture = e.Employee.User.Picture,
                            UserType = e.Employee.User.UserType,
                        },
                        EmployedOn = e.Employee.EmployedOn,
                        EmployeeType = e.Employee.EmployeeType,
                        TeminationDate = e.Employee.TeminationDate,
                        EmployeeAccountId = e.Employee.EmployeeAccountId,
                        EmployeeAccount = new GetEmployeeAccountDto()
                        {
                            Id = e.Employee.EmployeeAccount.Id,
                            AccountNumber = e.Employee.EmployeeAccount.AccountNumber,
                            BankName = e.Employee.EmployeeAccount.BankName,
                            AccountName = e.Employee.EmployeeAccount.AccountName,
                        },
                        Salary = new GetSalaryDto()
                        {
                            EmployeeId = e.Employee.Salary.EmployeeId,
                            PAYEId = e.Employee.Salary.PAYEId,
                            PAYE = new GetPAYEDto()
                            {
                                Id = e.Employee.Salary.PAYE.Id,
                                EmployeeType = e.Employee.Salary.PAYE.EmployeeType,
                                PAYERate = e.Employee.Salary.PAYE.PAYERate,
                            },
                            SalaryAmount = e.Employee.Salary.SalaryAmount,
                            NETpay = e.Employee.Salary.NETpay,
                        }
                    },
                    UserOwnerId = e.UserOwnerId,
                    Owner = new GetOwnerDto()
                    {
                        Id = e.Id,
                        User = new GetUserDto()
                        {
                            Id = e.Owner.User.Id,
                            FirstName = e.Owner.User.FirstName,
                            LastName = e.Owner.User.LastName,
                            Picture = e.Owner.User.Picture,
                            Email = e.Owner.User.Email,
                            PhoneNumber = e.Owner.User.PhoneNumber,
                        }
                    }
                }).ToList(),
                Announcement = x.Announcement.Select(a => new GetAnnouncementDto()
                {
                    Id = a.Id,
                    TeamId = a.TeamId,
                    AnnouncementDetails = a.AnnouncementDetails,
                    Picture = a.Picture,
                    Date = a.Date,
                    UserId = a.UserId,
                    User = new GetUserDto()
                    {
                        Id = a.User.Id,
                        FirstName = a.User.FirstName,
                        LastName = a.User.LastName,
                        Email = a.User.Email,
                        PhoneNumber = a.User.PhoneNumber,
                        Picture = a.User.Picture,
                        UserType = a.User.UserType
                    }
                }).ToList(),
                Meeting = x.Meeting.Select(m => new GetMeetingDto()
                {
                    Id = m.Id,
                    TeamId = m.TeamId,
                    MeetingName = m.MeetingName,
                    MeetingLink = m.MeetingLink,
                    MeetingPurpose = m.MeetingPurpose,
                    Date = m.Date,
                    UserId = m.UserId,
                    User = new GetUserDto()
                    {
                        Id = m.User.Id,
                        FirstName = m.User.FirstName,
                        LastName = m.User.LastName,
                        Email = m.User.Email,
                        PhoneNumber = m.User.PhoneNumber,
                        Picture = m.User.Picture,
                        UserType = m.User.UserType
                    }
                }).ToList(),
            };
        }


    }
}
