using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IEmailService
    {
        Task<BaseResponse> CreateEmail(CreateEmailDto createEmail);
        Task<BaseResponse> SendEmail(SendEmailDto sendEmail);
        Task<EmailResponse> GetAllEmails();
        Task<BaseResponse> DeleteEmail(int Id);
    }
}
