using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IEmailService
    {
        Task<BaseResponse> SendEmail(CreateEmailDto createEmail);
        Task<EmailResponse> GetAllEmails();
    }
}
