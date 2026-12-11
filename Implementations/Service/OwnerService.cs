using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class OwnerService : IOwnerService
    {
        IOwnerRepo _OwnerRepo;
        IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public OwnerService(IOwnerRepo ownerRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _OwnerRepo = ownerRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> CreateOwner(CreateOwnerDto createOwner)
        {
            var Owner = await _OwnerRepo.GetAsync(a => a.User.Email == createOwner.CreateUserDto.Email);
            if (Owner != null)
            {
                return new BaseResponse()
                {
                    Message = "Owner Already Exists",
                    Success = false,
                };
            }
            var user = new User
            {
                FirstName = createOwner.CreateUserDto.FirstName,
                LastName = createOwner.CreateUserDto.LastName,
                Email = createOwner.CreateUserDto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(createOwner.CreateUserDto.Password),
                UserType = UserType.Owner,
            };
            await _userRepo.CreateAsync(user);
            var Owners = new Owner()
            {
                UserId = user.Id,
            };
            await _OwnerRepo.CreateAsync(Owners);
            var notification = new Notification()
            {
                UserId = user.Id,
                Details = $"Welcome to VitalO Supreme Leader {user.FirstName} {user.LastName} 🙂",
                EntityId = user.Id,
                Entity = EntityType.User,
            };
            return new BaseResponse
            {
                Message = "Owner Added Successfully",
                Success = true,
            };
        }

        public async Task<BaseResponse> DeleteOwner(int Id)
        {
            var Owner = await _OwnerRepo.GetOwnerByUserId(Id);
            if (Owner == null)
            {
                return new BaseResponse
                {
                    Message = "Owner Not Found",
                    Success = false,
                };
            }
            Owner.IsDeleted = true;
            await _OwnerRepo.DeleteAsync(Owner);
            return new BaseResponse
            {
                Message = "Owner Deleted Successfully",
                Success = true,
            };
        }

        public async Task<OwnerResponse> GetAllOwners()
        {
            var Owners = await _OwnerRepo.GetAllOwners();
            if (Owners != null)
            {
                var OwnerList = new List<GetOwnerDto>();
                foreach (var x in Owners) OwnerList.Add(GetOwnerDetails(x));
                return new OwnerResponse
                {
                    Data = OwnerList,
                    Success = true,
                    Message = "Owners Retrieved"
                };
            }
            return new OwnerResponse
            {
                Data = null,
                Success = false,
                Message = "Owners not found"
            };
        }

        public async Task<BaseResponse> GetOwnerByUserId(int UserId)
        {
            var Owner = await _OwnerRepo.GetOwnerByUserId(UserId);
            if (Owner == null)
            {
                return new SingleOwnerResponse()
                {
                    Data = null,
                    Message = "Owner doesn't exist",
                    Success = false,
                };
            }
            return new SingleOwnerResponse
            {
                Data = GetOwnerDetails(Owner),
                Success = true,
                Message = "Owner Retrieved"
            };
        }

        public async Task<BaseResponse> UpdateOwner(UpdateOwnerDto updateOwner)
        {
            var Owner = await _OwnerRepo.GetOwnerByUserId(updateOwner.UserId);
            if (Owner == null)
            {
                return new BaseResponse
                {
                    Message = "Owner Not Found",
                    Success = false,
                };
            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\Owner\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (updateOwner.UpdateUserDto.Picture != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(updateOwner.UpdateUserDto.Picture.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(updateOwner.UpdateUserDto.Picture.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await updateOwner.UpdateUserDto.Picture.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            Owner.User.FirstName = updateOwner.UpdateUserDto.FirstName;
            Owner.User.LastName = updateOwner.UpdateUserDto.LastName;
            Owner.User.Email = updateOwner.UpdateUserDto.Email;
            Owner.User.Picture = imagePath;
            Owner.User.PhoneNumber = updateOwner.UpdateUserDto.PhoneNumber;
            await _OwnerRepo.UpdateAsync(Owner);
            var notification = new Notification()
            {
                UserId = updateOwner.UserId,
                Details = "Account Updated",
                EntityId = updateOwner.UserId,
                Entity = EntityType.User

            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse
            {
                Message = "Profile Updated",
                Success = true,
            };
        }

        public async Task<BaseResponse> UpdatePassword(UpdateOwnerPasswordDto resetOwnerPassword)
        {
            var Owner = await _OwnerRepo.GetOwnerByUserId(resetOwnerPassword.Id);
            if (Owner != null)
            {
                Owner.User.Password = BCrypt.Net.BCrypt.HashPassword(resetOwnerPassword.Password);
                await _OwnerRepo.UpdateAsync(Owner);
                var notification = new Notification()
                {
                    UserId = Owner.User.Id,
                    Details = "Account Password Updated",
                    EntityId = Owner.User.Id,
                    Entity = EntityType.User
                };
                await _notificationRepo.CreateAsync(notification);
                return new BaseResponse()
                {
                    Success = true,
                    Message = "Password Updated Successfully"
                };
            }
            return new BaseResponse()
            {
                Message = "Owner does not exist",
                Success = false
            };
        }
        public GetOwnerDto GetOwnerDetails(Owner x)
        {
            return new GetOwnerDto()
            {
                Id = x.Id,
                User = new GetUserDto()
                {
                    Id = x.User.Id,
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Email = x.User.Email,
                    Picture = x.User.Picture,
                    PhoneNumber = x.User.PhoneNumber,
                    UserType = x.User.UserType,
                },
            };
        }

    }
}
