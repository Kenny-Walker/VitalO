using VitalO.Entities.Workers;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class EmployeeTeamService : IEmployeeTeamService
    {
        IEmployeeTeamRepo _employeeTeamRepo;
        public EmployeeTeamService(IEmployeeTeamRepo employeeTeamRepo)
        {
            _employeeTeamRepo = employeeTeamRepo;
        }

        public async Task<EmployeeTeamResponse> GetEmployeeTeams(int UserId)
        {
            var team = await _employeeTeamRepo.GetAllAsync(x => x.UserId == UserId || x.UserOwnerId == UserId);
            if (team == null)
            {
                return new EmployeeTeamResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Teams",
                    Success = false
                };
            }
            var teamList = new List<GetEmployeeTeamDto>();
            foreach (var x in team) teamList.Add(GetEmployeeTeamDetails(x));
            return new EmployeeTeamResponse
            {
                Data = teamList,
                Success = true,
                Message = "teames Retrieved"
            };
        }
        public GetEmployeeTeamDto GetEmployeeTeamDetails(EmployeeTeam e)
        {
            return new GetEmployeeTeamDto()
            {
                UserId = e.UserId, 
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
                TeamId = e.TeamId,
                Team = new GetTeamDto()
                {
                    Id = e.Id,
                    TeamName = e.Team.TeamName,
                    teamType = e.Team.teamType,
                    Employees = e.Team.Employees.Select(y => new GetEmployeeTeamDto()
                    {
                        Employee = new GetEmployeeDto()
                        {
                            Id = y.Employee.Id,
                            isFired = y.Employee.isFired,
                            StoreId = y.Employee.StoreId,
                            UserId = y.Employee.UserId,
                            User = new GetUserDto()
                            {
                                Id = y.Employee.User.Id,
                                FirstName = y.Employee.User.FirstName,
                                LastName = y.Employee.User.LastName,
                                Email = y.Employee.User.Email,
                                PhoneNumber = y.Employee.User.PhoneNumber,
                                Picture = y.Employee.User.Picture,
                                UserType = y.Employee.User.UserType,
                            },
                            EmployedOn = y.Employee.EmployedOn,
                            EmployeeType = y.Employee.EmployeeType,
                            TeminationDate = y.Employee.TeminationDate,
                            EmployeeAccountId = y.Employee.EmployeeAccountId,
                            EmployeeAccount = new GetEmployeeAccountDto()
                            {
                                Id = y.Employee.EmployeeAccount.Id,
                                AccountNumber = y.Employee.EmployeeAccount.AccountNumber,
                                BankName = y.Employee.EmployeeAccount.BankName,
                                AccountName = y.Employee.EmployeeAccount.AccountName,
                            },
                            Salary = new GetSalaryDto()
                            {
                                EmployeeId = y.Employee.Salary.EmployeeId,
                                PAYEId = y.Employee.Salary.PAYEId,
                                PAYE = new GetPAYEDto()
                                {
                                    Id = y.Employee.Salary.PAYE.Id,
                                    EmployeeType = y.Employee.Salary.PAYE.EmployeeType,
                                    PAYERate = y.Employee.Salary.PAYE.PAYERate,
                                },
                                SalaryAmount = y.Employee.Salary.SalaryAmount,
                                NETpay = y.Employee.Salary.NETpay,
                            }
                        },
                        UserOwnerId = y.UserOwnerId,
                        Owner = new GetOwnerDto()
                        {
                            Id = y.Id,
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
                    Announcement = e.Team.Announcement.Select(a => new GetAnnouncementDto()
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
                    Meeting = e.Team.Meeting.Select(m => new GetMeetingDto()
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
                }
            };
        }
    }
}
