using VitalO.Entities;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class EmailService : IEmailService
    {
        private IUserRepo _userRepo;
        IEmailRepo _emailRepo;
        public EmailService(IUserRepo userRepo, IEmailRepo emailRepo)
        {
            _userRepo = userRepo;
            _emailRepo = emailRepo;
        }

        public async Task<EmailResponse> GetAllEmails()
        {
            var email = await _emailRepo.GetAllEmails();
            if (email == null)
            {
                return new EmailResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve Emails",
                    Success = false
                };
            }
            var EmailList = new List<GetEmailDto>();
            foreach (var x in email) EmailList.Add(GetEmailDetails(x));
            return new EmailResponse
            {
                Data = EmailList,
                Success = true,
                Message = "Emails Retrieved"
            };
        }

        public Task<BaseResponse> SendEmail(CreateEmailDto createEmail)
        {
            throw new NotImplementedException();
        }
        public GetEmailDto GetEmailDetails(Email x)
        {
            return new GetEmailDto()
            {
                Id = x.Id,
                File = x.File,
                Info = x.Info,
                Time = x.Time,
                IsScheduled = x.IsScheduled,
                ScheduledTime = x.ScheduledTime,
                Customer = x.Customer.Select(c => new GetCustomerDto()
                {
                    Id = c.Id,
                    Status = c.Status,
                    User = new GetUserDto()
                    {
                        Id = c.User.Id,
                        FirstName = c.User.FirstName,
                        LastName = c.User.LastName,
                        Picture = c.User.Picture,
                        Email = c.User.Email,
                        PhoneNumber = c.User.PhoneNumber,
                        UserType = c.User.UserType,
                    }
                }).ToList()
            };
        }
    }
}
