using BCrypt.Net;
using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace VitalO.Implementations.Service
{
    public class CustomerService : ICustomerService
    {
        private IUserRepo _userRepo;
        private ICustomerRepo _CustomerRepo;
        INotificationRepo _notificationRepo;
        ITokenRepo _tokenRepo;

        public CustomerService(IUserRepo userRepo, ICustomerRepo CustomerRepo,  INotificationRepo notificationRepo, ITokenRepo tokenRepo)
        {
            _userRepo = userRepo;
            _CustomerRepo = CustomerRepo;
            _notificationRepo = notificationRepo;
            _tokenRepo = tokenRepo;
        }

        public async Task<BaseResponse> CreateCustomer(CreateCustomerDto createCustomer)
        {
            var Customer = await _CustomerRepo.GetAsync(a => a.User.Email == createCustomer.CreateUserDto.Email);
            if (Customer != null)
            {
                return new BaseResponse()
                {
                    Message = "Customer Already Exists",
                    Success = false,
                };
            }
            var user = new User
            {
                FirstName = createCustomer.CreateUserDto.FirstName,
                LastName = createCustomer.CreateUserDto.LastName,
                Email = createCustomer.CreateUserDto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(createCustomer.CreateUserDto.Password),
                UserType = UserType.Customer,
            };
            await _userRepo.CreateAsync(user);
            var customers = new Customer()
            {
                UserId = user.Id,
                Status = CustomerStatus.Unverified,
            };
            await _CustomerRepo.CreateAsync(customers);
            var notification = new Notification()
            {
                UserId = user.Id,
                Details = $"Welcome to VitalO {user.FirstName} {user.LastName}",
                EntityId = user.Id,
                Entity = EntityType.User,
            };
            return new BaseResponse
            {
                Message = "Customer Added Successfully",
                Success = true,
            };
        }

        public async Task<BaseResponse> DeleteCustomer(int Id)
        {
            var Customer = await _CustomerRepo.GetCustomerByUserId(Id);
            if (Customer == null)
            {
                return new BaseResponse
                {
                    Message = "Customer Not Found",
                    Success = false,
                };
            }
            Customer.IsDeleted = true;
            await _CustomerRepo.DeleteAsync(Customer);
            return new BaseResponse
            {
                Message = "Customer Deleted Successfully",
                Success = true,
            };
        }

        public async Task<CustomerResponse> GetAllCustomers()
        {
            var Customers = await _CustomerRepo.GetAllCustomers();
            if (Customers != null)
            {
                var CustomerList = new List<GetCustomerDto>();
                foreach (var x in Customers) CustomerList.Add(GetCustomerDetails(x));
                return new CustomerResponse
                {
                    Data = CustomerList,
                    Success = true,
                    Message = "Customers Retrieved"
                };
            }
            return new CustomerResponse
            {
                Data = null,
                Success = false,
                Message = "Customers not found"
            };
        }

        public async Task<BaseResponse> GetCustomer(int Id)
        {
            var Customer = await _CustomerRepo.GetCustomer(Id);
            if (Customer == null)
            {
                return new SingleCustomerResponse()
                {
                    Data = null,
                    Message = "Customer doesn't exist",
                    Success = false,
                };
            }
            return new SingleCustomerResponse
            {
                Data = GetCustomerDetails(Customer),
                Success = true,
                Message = "Customer Retrieved"
            };
        }

        public async Task<BaseResponse> UpdateCustomer(UpdateCustomerDto updateCustomer)
        {
            var Customer = await _CustomerRepo.GetCustomerByUserId(updateCustomer.UserId);
            if (Customer == null)
            {
                return new BaseResponse
                {
                    Message = "Customer Not Found",
                    Success = false,
                };
            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\Customer\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (updateCustomer.UpdateUserDto.Picture != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(updateCustomer.UpdateUserDto.Picture.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(updateCustomer.UpdateUserDto.Picture.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await updateCustomer.UpdateUserDto.Picture.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            Customer.User.FirstName = updateCustomer.UpdateUserDto.FirstName;
            Customer.User.LastName = updateCustomer.UpdateUserDto.LastName;
            Customer.User.Email = updateCustomer.UpdateUserDto.Email;
            Customer.User.Picture = imagePath;
            Customer.User.PhoneNumber = updateCustomer.UpdateUserDto.PhoneNumber;
            await _CustomerRepo.UpdateAsync(Customer);
            var notification = new Notification()
            {
                UserId = updateCustomer.UserId,
                Details = "Account Updated",
                EntityId = updateCustomer.UserId,
                Entity = EntityType.User

            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse
            {
                Message = "Profile Updated",
                Success = true,
            };
        }

        public GetCustomerDto GetCustomerDetails(Customer x)
        {  return new GetCustomerDto()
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
                 NIN = x.NIN,
                 Status = x.Status,
            };
        }

        public async Task<BaseResponse> GetCustomerByUserId(int UserId)
        {
            var Customer = await _CustomerRepo.GetCustomerByUserId(UserId);
            if (Customer == null)
            {
                return new SingleCustomerResponse()
                {
                    Data = null,
                    Message = "Customer doesn't exist",
                    Success = false,
                };
            }
            return new SingleCustomerResponse
            {
                Data = GetCustomerDetails(Customer),
                Success = true,
                Message = "Customer Retrieved"
            };
        }

        public async Task<BaseResponse> UpdatePassword(string token, UpdateCustomerPasswordDto resetCustomerPassword)
        {
            var customer = await _CustomerRepo.GetCustomerByUserId(resetCustomerPassword.UserId);
            var checktoken = await _tokenRepo.GetTokenByTokenKey(token);
            if(customer != null && checktoken.Key == TokenPass.Active)
            {
            customer.User.Password = BCrypt.Net.BCrypt.HashPassword(resetCustomerPassword.UpdateUserPasswordDto.Password);
            await _CustomerRepo.UpdateAsync(customer);
            checktoken.Key = TokenPass.Inactive;
            await _tokenRepo.UpdateAsync(checktoken);
                var notification = new Notification()
            {
                UserId = customer.User.Id,
                Details = "Account Password Updated",
                EntityId = customer.User.Id,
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
               Message = "Customer does not exist", 
               Success = false
            };
        }

        public async Task<BaseResponse> VerifyCustomer(string token, int UserId)
        {
            var checktoken = await _tokenRepo.GetTokenByTokenKey(token);
            var tokenCustomer = await _tokenRepo.GetAsync(x => x.UserId == UserId);
            var customer = await _CustomerRepo.GetCustomerByUserId(UserId);
            if (tokenCustomer != null && customer != null && checktoken.Key == TokenPass.Active)
            {
                customer.Status = CustomerStatus.Verified;
                await _CustomerRepo.UpdateAsync(customer);
                checktoken.Key = TokenPass.Inactive;
                await _tokenRepo.UpdateAsync(checktoken);
                var Sendnotification = new Notification()
                {
                    UserId = customer.User.Id,
                    Details = "Account Verification Successfull",
                    EntityId = customer.User.Id,
                    Entity = EntityType.User,
                };
                await _notificationRepo.CreateAsync(Sendnotification);
                return new BaseResponse()
                {
                    Message = "Verification Successfull",
                    Success = true
                };
            }
            var notification = new Notification()
            {
                UserId = UserId,
                EntityId = UserId,
                Entity = EntityType.User,
                Details = "Account Verification Failed",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Verification Failed",
                Success = false
            };

        }
    }
}
