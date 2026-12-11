using VitalO.Entities;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class StoreService : IStoreService
    {
        IStoreRepo _storeRepo;
        IEmployeeRepo _employeeRepo;
        private IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public StoreService(IStoreRepo storeRepo, IEmployeeRepo employeeRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _storeRepo = storeRepo;
            _employeeRepo = employeeRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> AssignManager(AssignManagerDto assignManager)
        {
            var manager = await _employeeRepo.GetEmployee(assignManager.EmployeeId);
            var store = await _storeRepo.GetStoreById(assignManager.StoreId);
            if (manager == null || store == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to retrieve store or manager",
                    Success = false
                };
            }
            else if (manager.EmployeeType != Entities.Enums.EmployeeType.Manager)
            {
                return new BaseResponse()
                {
                    Message = "Employee is not qualified for this role",
                    Success = false
                };
            }
            store.ManagerId = assignManager.EmployeeId;
            await _storeRepo.UpdateAsync(store);
            var Notification = new Notification()
            {
                UserId = null,
                EntityId = store.Id,
                Entity = Entities.Enums.EntityType.Store,
                Details = $"{manager.User.FirstName} {manager.User.LastName} has been made manager of {store.StoreName}",
            };
            await _notificationRepo.CreateAsync(Notification);
            var ManagerNotification = new Notification()
            {
                UserId = manager.UserId,
                EntityId = store.Id,
                Entity = Entities.Enums.EntityType.User,
                Details = $"Congratulations {manager.User.FirstName} {manager.User.LastName}. You've been made manager of {store.StoreName} at {store.Address} {store.City} {store.State}",
            };
            await _notificationRepo.CreateAsync(Notification);
            return new BaseResponse()
            {
                Message = "Store Manager Added",
                Success = true
            };
        }

        public async Task<BaseResponse> CreateStore(CreateStoreDto createStore)
        {
            var store = new Store()
            {
                StoreName = createStore.StoreName,
            };
            await _storeRepo.CreateAsync(store);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = store.Id,
                Entity = Entities.Enums.EntityType.Store,
                Details = $"{store.StoreName} was created"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Store Created",
                Success = true
            };
        }
        public async Task<BaseResponse> UpdateStore(UpdateStoreDto updateStore)
        {
            var store = await _storeRepo.GetStoreById(updateStore.Id);
            if (store == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to retrieve Store",
                    Success = false
                };
            }
            store.StoreName = updateStore.StoreName;
            await _storeRepo.UpdateAsync(store);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = store.Id,
                Entity = Entities.Enums.EntityType.Store,
                Details = "Store Name Updated"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Store Updated",
                Success = true
            };
        }
        public async Task<BaseResponse> UpdateStoreLocation(AddStoreLocationDto storeLocation)
        {
            var store = await _storeRepo.GetStoreById(storeLocation.Id);
            if (store == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to retrieve Store",
                    Success = false
                };
            }
            store.State = storeLocation.State;
            store.City = storeLocation.City;
            store.Address = storeLocation.Address;
            store.Latitude = storeLocation.Latitude;
            storeLocation.Longitude = storeLocation.Longitude;
            store.QRCode = $"{store.Id} {store.StoreName} {store.Address} {store.State} {store.City} {store.Latitude} {store.Longitude}";
            await _storeRepo.UpdateAsync(store);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = store.Id,
                Entity = Entities.Enums.EntityType.Store,
                Details = "Store Location Updated"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Store Location Updated",
                Success = true
            };
        }
        public async Task<BaseResponse> DeleteStore(int Id)
        {
            var store = await _storeRepo.GetStoreById(Id);
            if (store == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to fetch Store",
                    Success = false
                };
            }
            store.IsDeleted = true;
            await _storeRepo.DeleteAsync(store);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = store.Id,
                Entity = Entities.Enums.EntityType.Store,
                Details = $"{store.StoreName} has been deleted"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Store Deleted",
                Success = true
            };
        }

        public async Task<StoreResponse> GetStore(int StoreId)
        {
            var store = await _storeRepo.GetAllAsync(c => c.Id == StoreId);
            if (store == null)
            {
                return new StoreResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Stores",
                    Success = false
                };
            }
            var storeList = new List<GetStoreDto>();
            foreach (var c in store) storeList.Add(GetStoreDetails(c));
            return new StoreResponse
            {
                Data = storeList,
                Success = true,
                Message = "Stores Retrieved"
            };
        }
        public async Task<StoreResponse> GetStoreLocation(decimal Latitude, decimal Longitude)
        {
            var store = await _storeRepo.GetAllAsync(c => c.Latitude == Latitude && c.Longitude == Longitude && c.IsDeleted == false);
            if (store == null)
            {
                return new StoreResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Stores",
                    Success = false
                };
            }
            var storeList = new List<GetStoreDto>();
            foreach (var c in store) storeList.Add(GetStoreDetails(c));
            return new StoreResponse
            {
                Data = storeList,
                Success = true,
                Message = "Stores Retrieved"
            };
        }

        public async Task<StoreResponse> GetStores()
        {
            var store = await _storeRepo.GetAllStores();
            if (store == null)
            {
                return new StoreResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Stores",
                    Success = false
                };
            }
            var storeList = new List<GetStoreDto>();
            foreach (var c in store) storeList.Add(GetStoreDetails(c));
            return new StoreResponse
            {
                Data = storeList,
                Success = true,
                Message = "Stores Retrieved"
            };
        }


        public GetStoreDto GetStoreDetails(Store c)
        {
            return new GetStoreDto()
            {
               Id = c.Id,
               StoreName = c.StoreName,
               Address = c.Address,
               State = c.State,
               City = c.City,
               Longitude = c.Longitude,
               Latitude = c.Latitude,
               QRCode = c.QRCode,
               RegionId = c.RegionId,
               ManagerId = c.ManagerId,
               Manager = new GetEmployeeDto()
               {
                    Id = c.Id,
                    EmployeeType = c.Manager.EmployeeType,
                    StoreId = c.Manager.StoreId,
                    UserId = c.Manager.UserId,
                    User = new GetUserDto()
                    {
                        FirstName = c.Manager.User.FirstName,
                        LastName = c.Manager.User.LastName,
                        Email = c.Manager.User.Email,
                        Picture = c.Manager.User.Picture,
                        PhoneNumber = c.Manager.User.PhoneNumber,
                    },
                    EmployedOn = c.Manager.EmployedOn,
                    isFired = c.Manager.isFired,
                    TeminationDate = c.Manager.TeminationDate,
                    EmployeeAccountId = c.Manager.EmployeeAccountId,
                    EmployeeAccount = new GetEmployeeAccountDto()
                    {
                        Id = c.Manager.EmployeeAccount.Id,
                        EmployeeId = c.Manager.EmployeeAccount.EmployeeId,
                        AccountName = c.Manager.EmployeeAccount.AccountName,
                        BankName = c.Manager.EmployeeAccount.BankName,
                        AccountNumber = c.Manager.EmployeeAccount.AccountNumber,
                    },
                    Salary = new GetSalaryDto()
                    {
                        EmployeeId = c.Manager.Salary.EmployeeId,
                        PAYEId = c.Manager.Salary.PAYEId,
                        PAYE = new GetPAYEDto()
                        {
                            Id = c.Manager.Salary.PAYE.Id,
                            EmployeeType = c.Manager.Salary.PAYE.EmployeeType,
                            PAYERate = c.Manager.Salary.PAYE.PAYERate,
                        },
                        SalaryAmount = c.Manager.Salary.SalaryAmount,
                        PAYETax = c.Manager.Salary.PAYETax,
                        NETpay = c.Manager.Salary.NETpay,
                    }
               },
               StoreEmployees = c.StoreEmployees.Select(x => new GetStoreEmployeeDto
               {
                   StoreId = x.Id,
                   EmployeeId = x.EmployeeId,
                   Employee = new GetEmployeeDto()
                   {
                       Id = x.Id,
                       EmployeeType = x.Employee.EmployeeType,
                       StoreId = x.Employee.StoreId,
                       UserId = x.Employee.UserId,
                       User = new GetUserDto()
                       {
                           FirstName = x.Employee.User.FirstName,
                           LastName = x.Employee.User.LastName,
                           Email = x.Employee.User.Email,
                           Picture = x.Employee.User.Picture,
                           PhoneNumber = x.Employee.User.PhoneNumber,
                       },
                       EmployedOn = x.Employee.EmployedOn,
                       isFired = x.Employee.isFired,
                       TeminationDate = x.Employee.TeminationDate,
                       EmployeeAccountId = x.Employee.EmployeeAccountId,
                       EmployeeAccount = new GetEmployeeAccountDto()
                       {
                           Id = x.Employee.EmployeeAccount.Id,
                           EmployeeId = x.Employee.EmployeeAccount.EmployeeId,
                           AccountName = x.Employee.EmployeeAccount.AccountName,
                           BankName = x.Employee.EmployeeAccount.BankName,
                           AccountNumber = x.Employee.EmployeeAccount.AccountNumber,
                       },
                       Salary = new GetSalaryDto()
                       {
                           EmployeeId = x.Employee.Salary.EmployeeId,
                           PAYEId = x.Employee.Salary.PAYEId,
                           PAYE = new GetPAYEDto()
                           {
                               Id = x.Employee.Salary.PAYE.Id,
                               EmployeeType = x.Employee.Salary.PAYE.EmployeeType,
                               PAYERate = x.Employee.Salary.PAYE.PAYERate,
                           },
                           SalaryAmount = x.Employee.Salary.SalaryAmount,
                           PAYETax = x.Employee.Salary.PAYETax,
                           NETpay = x.Employee.Salary.NETpay,
                       }
                   }
               }).ToList(),
               Suppliers = c.StoreSuppliers.Select(d => new GetStoreSupplierDto
               {
                   Id = d.Id,
                   StoreId = d.StoreId,
                   SupplierId = d.SupplierId,
                   Supplier = new GetSupplierDto()
                   { 
                       Id = d.Supplier.Id,
                       SupplierName = d.Supplier.SupplierName,
                       Address = d.Supplier.Address,
                       Email = d.Supplier.Email,
                       PhoneNumber = d.Supplier.PhoneNumber,
                   },
               }).ToList(),
               Product = c.Product.Select(o => new GetProductDto
               {
                   Id = o.Id,
                   StoreId = o.StoreId,
                   ProductName = o.ProductName,
                   ProductImage = o.ProductImage,
                   Type = o.Type,
                   Description = o.Description,
                   Price = o.Price,
                   Quantity = o.Quantity,
                   QRCode = o.QRCode,
               }).ToList(),
               Account = new GetAccountDto()
               {
                   Id = c.Id,
                   StoreId = c.Account.StoreId,
                   BankName = c.Account.BankName,
                   BusinessName = c.Account.BusinessName,
                   AccountNumber = c.Account.AccountNumber,
                   Store = new GetStoreDetailsDto()
                   {
                       Id = c.Account.Store.Id,
                       StoreName = c.Account.Store.StoreName,
                       Address = c.Account.Store.Address,
                       State = c.Account.Store.State,
                       City = c.Account.Store.City,
                       QRCode = c.Account.QRCode
                   },
               }
            };
        }


    }
}

