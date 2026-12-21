using VitalO.Entities;
using VitalO.Entities.Identity;
using VitalO.Entities.Workers;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class WorkerMessageService : IWorkerMessageService, IWorkerTeamMessageService
    {
        IWorkerTeamMessageRepo _teamMessageRepo;
        IWorkerMessageRepo _messageRepo;
        IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        IWorkerTeamChatRepo _teamChatRepo;
        IWorkerChatMemberRepo _memberRepo;
        public WorkerMessageService(IWorkerTeamMessageRepo teamMessageRepo, IWorkerMessageRepo messageRepo, IUserRepo userRepo, INotificationRepo notificationRepo, IWorkerTeamChatRepo teamChatRepo, IWorkerChatMemberRepo memberRepo)
        {
            _teamMessageRepo = teamMessageRepo;
            _messageRepo = messageRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
            _teamChatRepo = teamChatRepo;
            _memberRepo = memberRepo;
        }

        public async Task<BaseResponse> CreateMessage(CreateWorkerMessageDto createWorkerMessage)
        {
            var sender = await _userRepo.GetAsync(x => x.Id == createWorkerMessage.SenderId);
            var receiver = await _userRepo.GetAsync(x => x.Id == createWorkerMessage.ReceiverId);
            if (sender == null || receiver == null)
            {
                return new BaseResponse()
                {
                    Message = "Invalid Sender or Receiver",
                    Success = false
                };
            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\WorkerMessages\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (createWorkerMessage.File != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(createWorkerMessage.File.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(createWorkerMessage.File.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await createWorkerMessage.File.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            var message = new WorkerMessage()
            {
                WorkerChatId = createWorkerMessage.ChatId,
                SenderId = createWorkerMessage.SenderId,
                ReceiverId = createWorkerMessage.ReceiverId,
                File = imagePath,
                Info = createWorkerMessage.Info,
                IsScheduled = createWorkerMessage.IsScheduled,
                ScheduledTime = createWorkerMessage.ScheduledTime
            };
            await _messageRepo.CreateAsync(message);
            var notification = new Notification()
            {
                UserId = createWorkerMessage.ReceiverId,
                EntityId = message.Id,
                Entity = Entities.Enums.EntityType.WorkerMessage,
                Details = $"{sender.FirstName} {sender.LastName} {sender.Picture} : {message.Info}",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Message Sent",
                Success = true
            };
        }

        public async Task<BaseResponse> CreateTeamMessage(CreateWorkerTeamMessageDto createWorkerTeamMessage)
        {
            var sender = await _teamChatRepo.GetAsync(x => x.Id == createWorkerTeamMessage.WorkerChatId && x.Members.Distinct().Any(m => m.UserId == createWorkerTeamMessage.SenderId));

            if (sender == null)
            {
                return new BaseResponse()
                {
                    Message = "Invalid Sender or Receiver",
                    Success = false
                };
            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\WorkerTeamMessages\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (createWorkerTeamMessage.File != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(createWorkerTeamMessage.File.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(createWorkerTeamMessage.File.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await createWorkerTeamMessage.File.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            var receiverIds = new List<int?>();
            foreach (var member in sender.Members)
            {
                if (member.UserId != createWorkerTeamMessage.SenderId)
                {
                    receiverIds.Add(member.UserId);
                }
            }
            var message = new WorkerTeamMessage()
            {
                WorkerChatId = createWorkerTeamMessage.WorkerChatId,
                SenderId = createWorkerTeamMessage.SenderId,
                ReceiverId = receiverIds,
                File = imagePath,
                Info = createWorkerTeamMessage.Info,
                IsScheduled = createWorkerTeamMessage .IsScheduled,
                ScheduledTime = createWorkerTeamMessage.ScheduledTime
            };
            await _teamMessageRepo.CreateAsync(message);
            foreach (var receiverId in receiverIds)
            {
                var notification = new Notification()
                {
                    UserId = receiverId,
                    EntityId = message.Id,
                    Entity = Entities.Enums.EntityType.WorkerTeamMessage,
                    Details = $"{message.Info} {sender.Members.FirstOrDefault(m => m.UserId == createWorkerTeamMessage.SenderId)?.Member.FirstName} {sender.Members.FirstOrDefault(m => m.UserId == createWorkerTeamMessage.SenderId)?.Member.LastName} {sender.Members.FirstOrDefault(m => m.UserId == createWorkerTeamMessage.SenderId)?.Member.Picture}",
                };
                await _notificationRepo.CreateAsync(notification);
            }
            return new BaseResponse()
            {
                Message = "Message Sent",
                Success = true
            };
        }

        public async Task<BaseResponse> DeleteMessage(int Id)
        {
            var message = await _messageRepo.GetAsync(x => x.Id == Id);
            if(message == null)
            {
                return new BaseResponse()
                {
                    Message = "Message Not Found",
                    Success = false
                };
            }
            message.IsDeleted = true;
            await _messageRepo.DeleteAsync(message);
            return new BaseResponse()
            {
                Message = "Message Deleted",
                Success = true
            };
        }

        public async Task<BaseResponse> DeleteTeamMessage(int Id, int UserId)
        {
            var message = await _teamMessageRepo.GetAsync(x => x.Id == Id);
            if (message == null || message.IsDeleted == true)
            {
                return new BaseResponse()
                { 
                    Message = "Message Not Found", 
                    Success = false 
                };
            }

            var teamChat = await _teamChatRepo.GetAsync(x => x.Id == message.WorkerChatId);
            bool canDelete = message.SenderId == UserId || (teamChat?.Members?.Any(m => m.UserId == UserId && m.IsAdmin) ?? false);
            if (!canDelete)
            {

                return new BaseResponse() 
                { 
                   Message = "Not Authorized",
                   Success = false 
                };
            }
            message.IsDeleted = true;
            await _teamMessageRepo.DeleteAsync(message);
            return new BaseResponse()
            {
                Message = "Message Deleted",
                Success = true
            };
        }

        public async Task<BaseResponse> UpdateMessage(UpdateWorkerMessageDto updateWorkerMessage)
        {
            var message = await _messageRepo.GetAsync(x => x.Id == updateWorkerMessage.Id);
            if (message == null)
            {
                return new BaseResponse()
                {
                    Message = "Message Not Found",
                    Success = false
                };
            }
            message.Info = updateWorkerMessage.Info;
            await _messageRepo.UpdateAsync(message);
            return new BaseResponse()
            {
                Message = "Message Updated",
                Success = true
            };
        }

        public async Task<BaseResponse> UpdateTeamMessage(UpdateWorkerTeamMessageDto updateWorkerTeamMessage)
        {
            var message = await _teamMessageRepo.GetAsync(x => x.Id == updateWorkerTeamMessage.Id);
            var sender = await _memberRepo.GetAsync(x => x.UserId == updateWorkerTeamMessage.SenderId);
            if (message == null || sender == null)
            {
                return new BaseResponse()
                {
                    Message = "Message Not Found",
                    Success = false
                };
            }
            message.Info = updateWorkerTeamMessage.Info;
            await _teamMessageRepo.UpdateAsync(message);
            return new BaseResponse()
            {
                Message = "Message Updated",
                Success = true
            };
        }
    }
}
