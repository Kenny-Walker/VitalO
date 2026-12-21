using VitalO.Entities;
using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IMessageService
    {
        Task<BaseResponse> CreateMessage(CreateMessageDto createMessage);
        Task<(BaseResponse Response, Message? CreatedMessage, int ChatId)> CreateMessageWithResultAsync(CreateMessageDto createMessage);
        Task<BaseResponse> EditMessage(UpdateMessageDto updateMessage);
        Task<BaseResponse> DeleteMessage(int Id);
    }
}
