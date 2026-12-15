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

        public async Task<BaseResponse> CreateEmail(CreateEmailDto createEmail)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Files\\Email\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (createEmail.File != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(createEmail.File.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(createEmail.File.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await createEmail.File.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            var email = new Email()
            {
                Title = createEmail.Title,
                Info = createEmail.Info,
                IsScheduled = createEmail.IsScheduled,
                Time = DateTime.UtcNow,
                ScheduledTime = createEmail.ScheduledTime,
                File = imagePath,
            };
            await _emailRepo.CreateAsync(email);
            return new BaseResponse()
            {
                Message = "Email Created Successfully",
                Success = true
            };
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

        public async Task<BaseResponse> SendEmail(SendEmailDto sendEmail)
        {
            var email = await _emailRepo.GetEmail(sendEmail.EmailId);
            if(email == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Retrieve Email",
                    Success = false
                };
            }
            foreach(var x in sendEmail.UserId)
            {
                var user = await _userRepo.GetAsync(s => s.Id == x);
                if (user == null)
                {
                    return new BaseResponse()
                    {
                        Message = "Failed To Retrieve User",
                        Success = false
                    };
                }
                //Send Email Service Provicer => Send In Blue or ZeptoMail
                email.UserId.Add(x);
                await _emailRepo.UpdateAsync(email);
            }
            
            return new BaseResponse()
            {
                Message = "Email Sent",
                Success = true
            };
        }

        public async Task<BaseResponse> DeleteEmail(int Id)
        {
            var email = await _emailRepo.GetEmail(Id);
            if (email == null)
            {
                return new BaseResponse()
                {
                    Message = "Email Not Found",
                    Success = false
                };
            }
            email.IsDeleted = true;
            await _emailRepo.DeleteAsync(email);
            return new BaseResponse()
            {
                Message = "Email Deleted",
                Success = true
            };
        }
    }
}
