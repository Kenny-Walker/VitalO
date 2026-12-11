using VitalO.Entities;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class MessageService : IMessageService
    {
        IMessageRepo _messageRepo;
        IChatRepo _chatRepo;
        ICustomerRepo _customerRepo;
        
        public MessageService(IMessageRepo messageRepo, IChatRepo chatRepo, ICustomerRepo customerRepo)
        {
            _messageRepo = messageRepo;
            _chatRepo = chatRepo;
            _customerRepo = customerRepo;
        }

        public async Task<BaseResponse> CreateMessage(CreateMessageDto createMessage)
        {
            var checkChat = await _chatRepo.GetChatById(createMessage.ChatId);
            var checkSender = await _customerRepo.GetCustomerByUserId(createMessage.ModelId);
            var checkReceiver = await _customerRepo.GetCustomerByUserId(createMessage.UserId);
            if(checkChat == null && (checkSender != null && checkReceiver != null))
            {
                var chat = new Chat
                {
                    ModelId = createMessage.ModelId,
                    UserId = createMessage.UserId,
                };
                await _chatRepo.CreateAsync(chat);
                var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\FileAttachments\\");
                if (!System.IO.Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var attachmentPath = "";
                if (createMessage.File != null)
                {
                    var fileName = Path.GetFileNameWithoutExtension(createMessage.File.FileName);
                    var filePath = Path.Combine(path, fileName);
                    var extension = Path.GetExtension(createMessage.File.FileName);
                    if (!System.IO.Directory.Exists(filePath))
                    {
                        using (var ms = new MemoryStream())
                        {
                            await createMessage.File.CopyToAsync(ms);
                            byte[] imageBytes = ms.ToArray();
                            string base64String = Convert.ToBase64String(imageBytes);
                            attachmentPath = base64String;
                        }
                    }
                }
                var message = new Message()
                {
                    ChatId = chat.Id,
                    ModelId = createMessage.ModelId,
                    UserId = createMessage.UserId,
                    Info = createMessage.Info,
                    Time = DateTime.Now,
                    File = attachmentPath,
                };
                await _messageRepo.CreateAsync(message);
                return new BaseResponse()
                {
                    Message = "Chat Created",
                    Success = true
                };
            }
            else if (checkChat != null && (checkSender != null && checkReceiver != null))
            {
                var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\FileAttachments\\");
                if (!System.IO.Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var attachmentPath = "";
                if (createMessage.File != null)
                {
                    var fileName = Path.GetFileNameWithoutExtension(createMessage.File.FileName);
                    var filePath = Path.Combine(path, fileName);
                    var extension = Path.GetExtension(createMessage.File.FileName);
                    if (!System.IO.Directory.Exists(filePath))
                    {
                        using (var ms = new MemoryStream())
                        {
                            await createMessage.File.CopyToAsync(ms);
                            byte[] imageBytes = ms.ToArray();
                            string base64String = Convert.ToBase64String(imageBytes);
                            attachmentPath = base64String;
                        }
                    }
                }
                var message = new Message()
                {
                    ChatId = createMessage.ChatId,
                    ModelId = createMessage.ModelId,
                    UserId = createMessage.UserId,
                    Info = createMessage.Info,
                    Time = DateTime.Now,
                    File = attachmentPath,
                };
                await _messageRepo.CreateAsync(message);
                return new BaseResponse()
                {
                    Message = "Message Created",
                    Success = true
                };
            }
            return new BaseResponse()
            {
                Message = "Invalid Message",
                Success = false
            };
        }

        public async Task<BaseResponse> DeleteMessage(int Id)
        {
            var message = await _messageRepo.GetMessageById(Id);
            if (message == null)
            {
                return new BaseResponse()
                {
                    Message = "Message doesn't exist",
                    Success = false
                };
            }
            message.IsDeleted = true;
            await _messageRepo.DeleteAsync(message);
            return new BaseResponse()
            {
                Success = true,
                Message = "Message Updated"
            };
        }

        public async Task<BaseResponse> EditMessage(UpdateMessageDto updateMessage)
        {
            var message = await _messageRepo.GetMessageById(updateMessage.Id);
            if(message == null)
            {
                return new BaseResponse()
                {
                    Message = "Message doesn't exist",
                    Success = false
                };
            }
            message.Info = updateMessage.Info;
            await _messageRepo.UpdateAsync(message);
            return new BaseResponse()
            {
                Success = true,
                Message = "Message Updated"
            };
        }
    }
}
