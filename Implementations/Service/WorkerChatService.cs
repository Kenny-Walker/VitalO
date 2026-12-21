using VitalO.Entities;
using VitalO.Entities.Identity;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class WorkerChatService : IWorkerChatService
    {
        IWorkerChatRepo _workerChatRepo;
        IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public WorkerChatService(IWorkerChatRepo workerChatRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _workerChatRepo = workerChatRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<WorkerChatResponse> GetUserChats(int UserId)
        {
            var workerChat = await _workerChatRepo.GetAllAsync(x => x.ReceiverId == UserId || x.SenderId == UserId);
            if (workerChat == null)
            {
                return new WorkerChatResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Chats",
                    Success = false
                };
            }
            var workerChatList = new List<GetWorkerChatDto>();
            foreach (var x in workerChat) workerChatList.Add(GetWorkerChatDetails(x));
            return new WorkerChatResponse
            {
                Data = workerChatList,
                Success = true,
                Message = "Chats Retrieved"
            };
        }
        public GetWorkerChatDto GetWorkerChatDetails(WorkerChat x)
        {
            return new GetWorkerChatDto()
            {
                Id = x.Id,
                SenderId = x.SenderId,
                Sender = new GetUserDto()
                {
                    Id = x.Sender.Id,
                    FirstName = x.Sender.FirstName,
                    LastName = x.Sender.LastName,
                    Email = x.Sender.Email,
                    PhoneNumber = x.Sender.PhoneNumber,
                },
                ReceiverId = x.ReceiverId,
                Receiver = new GetUserDto()
                {
                    Id = x.Receiver.Id,
                    FirstName = x.Receiver.FirstName,
                    LastName = x.Receiver.LastName,
                    Email = x.Receiver.Email,
                    PhoneNumber = x.Receiver.PhoneNumber,
                },
                Messages = x.Messages.Select(m => new GetWorkerMessageDto()
                {
                    Id = m.Id,
                    PreviousMessageId = m.PreviousMessageId,
                    PreviousMessage = new GetWorkerMessageDto()
                    {
                        Id = m.PreviousMessage.Id,
                        PreviousMessageId = m.PreviousMessage.PreviousMessageId,
                        WorkerChatId = m.PreviousMessage.WorkerChatId,
                        Info = m.PreviousMessage.Info,
                        File = m.PreviousMessage.File,
                        IsScheduled = m.PreviousMessage.IsScheduled,
                        ScheduledTime = m.PreviousMessage.ScheduledTime,
                        Time = m.PreviousMessage.Time,
                        ModelId = m.PreviousMessage.ModelId,
                        Model = new GetAIModelDto()
                        {
                            ModelId = m.PreviousMessage.Model.Id,
                            ModelName = m.PreviousMessage.Model.ModelName,
                            ModelVersion = m.PreviousMessage.Model.ModelVersion,
                        },
                        SenderId = m.PreviousMessage.SenderId,
                        ReceiverId = m.PreviousMessage.ReceiverId,
                    },
                    SenderId = m.SenderId,
                    ReceiverId = m.ReceiverId,
                    File = m.File,
                    Info = m.Info,
                    Time = m.Time,
                    IsScheduled = m.IsScheduled,
                    ScheduledTime = m.ScheduledTime,
                    ModelId = m.ModelId,
                    Model = new GetAIModelDto()
                    {
                        ModelId = m.Model.Id,
                        ModelName = m.Model.ModelName,
                        ModelVersion = m.Model.ModelVersion,
                    }

                }).ToList()
            };
        }
    }
    public class WorkerTeamChatService : IWorkerTeamChatService, IWorkerChatMembersService
    {
        IWorkerTeamChatRepo _workerChatRepo;
        IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        IWorkerChatMemberRepo _workerChatMemberRepo;
        ITeamRepo _teamRepo;
        public WorkerTeamChatService(IWorkerTeamChatRepo workerChatRepo, IUserRepo userRepo, INotificationRepo notificationRepo, IWorkerChatMemberRepo workerChatMemberRepo, ITeamRepo teamRepo)
        {
            _workerChatRepo = workerChatRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
            _workerChatMemberRepo = workerChatMemberRepo;
            _teamRepo = teamRepo;
        }

        public async Task<BaseResponse> AddChatMember(AddChatMemberDto addChatMember)
        {
            var chat = await _workerChatRepo.GetAsync(x => x.Id == addChatMember.WorkerChatId);
            var user = await _userRepo.GetAsync(x => x.Id == addChatMember.UserId);
            if(chat == null || user == null)
            {
                return new BaseResponse()
                {
                    Message = "Chat or User Not Found",
                    Success = false
                };
            }
            var chatMember = new WorkerChatMembers()
            {
                WorkerChatId = addChatMember.WorkerChatId,
                UserId = addChatMember.UserId,
                
            };
            await _workerChatMemberRepo.CreateAsync(chatMember);
            var notification = new Notification()
            {
                UserId = addChatMember.UserId,
                EntityId = chat.Id,
                Entity = Entities.Enums.EntityType.WorkerTeamChat,
                Details = $"You have been added to the chat {chat.ChatName}",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Chat Member Added",
                Success = true
            };
        }

        public async Task<BaseResponse> CreateTeamChat(CreateWorkerTeamChatDto createWorkerTeam)
        {
            var team = await _teamRepo.GetTeam(createWorkerTeam.TeamId);
            var user = await _userRepo.GetAsync(x => x.Id == createWorkerTeam.UserId);
            if(team == null || user == null)
            {
                return new BaseResponse()
                {
                    Message = "Team or User Not Found",
                    Success = false
                };
            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\TeamChat\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (createWorkerTeam.ChatImage != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(createWorkerTeam.ChatImage.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(createWorkerTeam.ChatImage.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await createWorkerTeam.ChatImage.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            var TeamChat = new WorkerTeamChat()
            {
                ChatName = createWorkerTeam.ChatName,
                ChatDescription = createWorkerTeam.ChatDescription,
                ChatImage = imagePath,
                TeamId = createWorkerTeam.TeamId,
            };
            await _workerChatRepo.CreateAsync(TeamChat);
            var chatMember = new WorkerChatMembers()
            {
                WorkerChatId = TeamChat.Id,
                UserId = createWorkerTeam.UserId,
                IsAdmin = true
            };
            await _workerChatMemberRepo.CreateAsync(chatMember);
            var notification = new Notification()
            {
                UserId = createWorkerTeam.UserId,
                EntityId = TeamChat.Id,
                Entity = Entities.Enums.EntityType.WorkerTeamChat,
                Details = $"You have been added to the chat {TeamChat.ChatName}",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Team Chat Created",
                Success = true
            };
        }

        public async Task<BaseResponse> DeleteTeamChat(int Id)
        {
            var chat = await _workerChatRepo.GetAsync(x => x.Id == Id);
            if(chat == null)
            {
                return new BaseResponse()
                {
                    Message = "Chat Not Found",
                    Success = false
                };
            }
            chat.IsDeleted = true;
            await _workerChatRepo.DeleteAsync(chat);
            return new BaseResponse()
            {
                Message = "Chat Deleted",
                Success = true
            };

        }

        public async Task<WorkerTeamChatResponse> GetAllTeamChats(int TeamId)
        {
            var workerChat = await _workerChatRepo.GetAllAsync(x => x.TeamId == TeamId);
            if (workerChat == null)
            {
                return new WorkerTeamChatResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Chats",
                    Success = false
                };
            }
            var workerChatList = new List<GetWorkerTeamChatDto>();
            foreach (var x in workerChat) workerChatList.Add(GetWorkerTeamChatDetails(x));
            return new WorkerTeamChatResponse
            {
                Data = workerChatList,
                Success = true,
                Message = "Chats Retrieved"
            };
        }

        public async Task<WorkerTeamChatResponse> GetTeamChats(int UserId)
        {
            var workerChat = await _workerChatRepo.GetAllAsync(x => x.Members != null && x.Members.Any(m => m.UserId == UserId));
            if (workerChat == null)
            {
                return new WorkerTeamChatResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Chats",
                    Success = false
                };
            }
            var workerChatList = new List<GetWorkerTeamChatDto>();
            foreach (var x in workerChat) workerChatList.Add(GetWorkerTeamChatDetails(x));
            return new WorkerTeamChatResponse
            {
                Data = workerChatList,
                Success = true,
                Message = "Chats Retrieved"
            };
        }

        public async Task<BaseResponse> RemoveChatMember(int Id)
        {
            var chatMember = await _workerChatMemberRepo.GetAsync(x => x.Id == Id);
            if (chatMember == null)
            {
                return new BaseResponse()
                {
                    Message = "Chat Member Not Found",
                    Success = false
                };
            }
            await _workerChatMemberRepo.DeleteAsync(chatMember);
            return new BaseResponse()
            {
                Message = "Chat Member Removed",
                Success = true
            };
        }

        public async Task<BaseResponse> UpdateChatMemberStatus(UpdateChatMemberStatusDto updateChatMember)
        {
            var chatMember = await _workerChatMemberRepo.GetAsync(x => x.UserId == updateChatMember.UserId);
            var chat = await _workerChatRepo.GetAsync(x => x.Id == updateChatMember.WorkerChatId);
            if(chatMember == null || chat == null)
            {
                return new BaseResponse()
                {
                    Message = "Chat Member or Chat Not Found",
                    Success = false
                };
            }
            chatMember.IsAdmin = updateChatMember.IsAdmin;
            await _workerChatMemberRepo.UpdateAsync(chatMember);
            return new BaseResponse()
            {
                Message = "Chat Member Status Updated",
                Success = true
            };
        }

        public async Task<BaseResponse> UpdateTeamChat(UpdateWorkerTeamChatDto updateWorkerTeam)
        {
            var chat = await _workerChatRepo.GetAsync(x => x.Id == updateWorkerTeam.Id);
            if(chat == null)
            {
                return new BaseResponse()
                {
                    Message = "Chat Not Found",
                    Success = false
                };
            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\TeamChat\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (updateWorkerTeam.ChatImage != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(updateWorkerTeam.ChatImage.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(updateWorkerTeam.ChatImage.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await updateWorkerTeam.ChatImage.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            chat.ChatName = updateWorkerTeam.ChatName;
            chat.ChatDescription = updateWorkerTeam.ChatDescription;
            chat.ChatImage = imagePath;
            await _workerChatRepo.UpdateAsync(chat);
            return new BaseResponse()
            {
                Message = "Chat Updated",
                Success = true
            };
        }
        public GetWorkerTeamChatDto GetWorkerTeamChatDetails(WorkerTeamChat x)
        {
            return new GetWorkerTeamChatDto()
            {
                Id = x.Id,
                ChatName = x.ChatName,
                ChatDescription = x.ChatDescription,
                ChatImage = x.ChatImage,
                TeamId = x.TeamId,
                AIModels = x.AIModels.Select(m => new GetAIModelDto()
                {
                    ModelId = m.Id,
                    ModelName = m.ModelName,
                    ModelVersion = m.ModelVersion,
                }).ToList(),
                Members = x.Members.Select(t => new GetWorkerChatMembersDto()
                {
                    Id = t.Id,
                    UserId = t.UserId,
                    Member = new GetUserDto()
                    {
                        Id = t.Member.Id,
                        FirstName = t.Member.FirstName,
                        LastName = t.Member.LastName,
                        Email = t.Member.Email,
                        PhoneNumber = t.Member.PhoneNumber,
                    },
                    IsAdmin = t.IsAdmin,
                }).ToList(),
                Messages = x.Messages.Select(m => new GetWorkerTeamMessageDto()
                {
                    Id = m.Id,
                    WorkerChatId = m.WorkerChatId,
                    File = m.File,
                    Info = m.Info,
                    Time = m.Time,
                    IsScheduled = m.IsScheduled,
                    ScheduledTime = m.ScheduledTime,
                    PreviousMessageId = m.PreviousMessageId,
                    PreviousMessage = new GetWorkerTeamMessageDto()
                    {
                        Id = m.PreviousMessage.Id,
                        PreviousMessageId = m.PreviousMessage.PreviousMessageId,
                        WorkerChatId = m.PreviousMessage.WorkerChatId,
                        Info = m.PreviousMessage.Info,
                        File = m.PreviousMessage.File,
                        IsScheduled = m.PreviousMessage.IsScheduled,
                        ScheduledTime = m.PreviousMessage.ScheduledTime,
                        Time = m.PreviousMessage.Time,
                        ModelId = m.PreviousMessage.ModelId,
                        Model = new GetAIModelDto()
                        {
                            ModelId = m.PreviousMessage.Model.Id,
                            ModelName = m.PreviousMessage.Model.ModelName,
                            ModelVersion = m.PreviousMessage.Model.ModelVersion,
                        },
                        SenderId = m.PreviousMessage.SenderId,
                        Sender = new GetUserDto()
                        {
                            Id = m.PreviousMessage.Sender.Id,
                            FirstName = m.PreviousMessage.Sender.FirstName,
                            LastName = m.PreviousMessage.Sender.LastName,
                            Email = m.PreviousMessage.Sender.Email,
                            PhoneNumber = m.PreviousMessage.Sender.PhoneNumber,
                        },
                        ReceiverId = m.PreviousMessage.ReceiverId,
                        Receivers = m.PreviousMessage.Receivers.Select(r => new GetUserDto()
                        {
                            Id = r.Id,
                            FirstName = r.FirstName,
                            LastName = r.LastName,
                            Email = r.Email,
                            PhoneNumber = r.PhoneNumber,
                        }).ToList(),

                    },
                    SenderId = m.SenderId,
                    Sender = new GetUserDto()
                    {
                        Id = m.Sender.Id,
                        FirstName = m.Sender.FirstName,
                        LastName = m.Sender.LastName,
                        Email = m.Sender.Email,
                        PhoneNumber = m.Sender.PhoneNumber,
                    },
                    ReceiverId = m.ReceiverId,
                    Receivers = m.Receivers.Select(t => new GetUserDto()
                    {
                        Id = t.Id,
                        FirstName = t.FirstName,
                        LastName = t.LastName,
                        Email = t.Email,
                        PhoneNumber = t.PhoneNumber,
                    }).ToList(),
                    ModelId = m.ModelId,
                    Model = new GetAIModelDto()
                    {
                        ModelId = m.Model.Id,
                        ModelName = m.Model.ModelName,
                        ModelVersion = m.Model.ModelVersion,
                    }
                }).ToList()
            };
        }
        public GetWorkerChatMembersDto GetWorkerChatMemberDetails(WorkerChatMembers x)
        {
            return new GetWorkerChatMembersDto()
            {
                Id = x.Id,
                UserId = x.UserId,
                WorkerChatId = x.WorkerChatId,
                Member = new GetUserDto()
                {
                    Id = x.Member.Id,
                    FirstName = x.Member.FirstName,
                    LastName = x.Member.LastName,
                    Email = x.Member.Email,
                    PhoneNumber = x.Member.PhoneNumber,
                },
                IsAdmin = x.IsAdmin,
            };
        }
    }
}
