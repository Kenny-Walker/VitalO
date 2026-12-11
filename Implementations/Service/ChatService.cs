using VitalO.Entities;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class ChatService : IChatService
    {
        IChatRepo _chatRepo;
        public ChatService(IChatRepo chatRepo)
        {
            _chatRepo = chatRepo;
        }
        public async Task<ChatResponse> GetChatsByUserId(int UserId)
        {
            var chat = await _chatRepo.GetChatsByUserId(UserId);
            if(chat == null)
            {
                return new ChatResponse()
                {
                    Data = null,
                    Message = "Customer does not have any chats",
                    Success = false
                };
            }
            var ChatList = new List<GetChatDto>();
            foreach (var x in chat) ChatList.Add(GetChatDetails(x));
            return new ChatResponse
            {
                Data = ChatList,
                Success = true,
                Message = "Chats Retrieved"
            };
        }
        public GetChatDto GetChatDetails(Chat x)
        {
            return new GetChatDto()
            {
                Id = x.Id,
                ModelId = x.ModelId,
                AIModel = new GetAIModelDto()
                { 
                    ModelId = x.AIModel.Id,
                    ModelName = x.AIModel.ModelName,
                    ModelVersion = x.AIModel.ModelVersion,
                },
                UserId = x.UserId,
                User = new GetUserDto()
                {
                    Id = x.UserId,
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    PhoneNumber = x.User.PhoneNumber,
                    Picture = x.User.Picture,
                    Email = x.User.Email,
                },
                Messages = x.Messages.Select(c => new GetMessageDto() 
                {
                    Id = c.Id,
                    ChatId = c.ChatId,
                    ModelId = c.ModelId,
                    UserId = x.UserId,
                    File = c.File,
                    Info = c.Info,
                    Time = c.Time,
                }).ToList(),
            };
        }

    }
}
