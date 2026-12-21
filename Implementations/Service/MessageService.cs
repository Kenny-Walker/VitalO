using Microsoft.AspNetCore.Http;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepo _messageRepo;
        private readonly IChatRepo _chatRepo;
        private readonly IUserRepo _userRepo;
        private readonly IAIModelRepo _modelRepo;

        public MessageService(
            IMessageRepo messageRepo,
            IChatRepo chatRepo,
            IUserRepo userRepo,
            IAIModelRepo modelRepo)
        {
            _messageRepo = messageRepo;
            _chatRepo = chatRepo;
            _userRepo = userRepo;
            _modelRepo = modelRepo;
        }

        public async Task<BaseResponse> CreateMessage(CreateMessageDto createMessage)
        {
            var (response, _, _) = await CreateMessageWithResultAsync(createMessage);
            return response;
        }

        public async Task<(BaseResponse Response, Message? CreatedMessage, int ChatId)> CreateMessageWithResultAsync(
            CreateMessageDto createMessage)
        {
            var user = await _userRepo.GetAsync(x => x.Id == createMessage.UserId);
            if (user == null)
            {
                return (new BaseResponse { Message = "Invalid User", Success = false }, null, 0);
            }

            var model = createMessage.ModelId > 0
                ? await _modelRepo.GetAIModel(createMessage.ModelId)
                : await _modelRepo.GetActiveAIModel();

            if (model == null)
            {
                return (new BaseResponse { Message = "Invalid AI Model", Success = false }, null, 0);
            }

            var existingChat = createMessage.ChatId > 0
                ? await _chatRepo.GetChatById(createMessage.ChatId)
                : null;

            bool createdNewChat = false;
            if (existingChat == null)
            {
                existingChat = new Chat
                {
                    ModelId = model.Id,
                    UserId = createMessage.UserId,
                    Messages = new List<Message>()
                };
                await _chatRepo.CreateAsync(existingChat);
                createdNewChat = true;
            }

            var attachment = await ReadAttachmentAsBase64Async(createMessage.File);

            var now = DateTime.UtcNow;
            var scheduledTime = createMessage.ScheduledTime ?? now;
            var isFutureScheduled = createMessage.IsScheduled && scheduledTime > now;

            var message = new Message
            {
                ChatId = existingChat.Id,
                ModelId = model.Id,
                UserId = createMessage.UserId,
                Info = createMessage.Info,
                Time = now,
                File = attachment,
                IsScheduled = isFutureScheduled,
                ScheduledTime = scheduledTime
            };

            await _messageRepo.CreateAsync(message);

            return (
                new BaseResponse
                {
                    Message = createdNewChat ? "Chat Created" : "Message Created",
                    Success = true
                },
                message,
                existingChat.Id);
        }

        public async Task<BaseResponse> DeleteMessage(int Id)
        {
            var message = await _messageRepo.GetMessageById(Id);
            if (message == null)
            {
                return new BaseResponse { Message = "Message doesn't exist", Success = false };
            }

            message.IsDeleted = true;
            await _messageRepo.DeleteAsync(message);
            return new BaseResponse { Success = true, Message = "Message Deleted" };
        }

        public async Task<BaseResponse> EditMessage(UpdateMessageDto updateMessage)
        {
            var message = await _messageRepo.GetMessageById(updateMessage.Id);
            if (message == null)
            {
                return new BaseResponse { Message = "Message doesn't exist", Success = false };
            }

            message.Info = updateMessage.Info;
            await _messageRepo.UpdateAsync(message);
            return new BaseResponse { Success = true, Message = "Message Updated" };
        }

        private static async Task<string> ReadAttachmentAsBase64Async(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                return string.Empty;
            }

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            return Convert.ToBase64String(ms.ToArray());
        }
    }
}