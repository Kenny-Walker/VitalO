using System.Data;
using VitalO.Entities;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class TerritoriesService : ITerritoriesService
    {
        IStateRepo _stateRepo;
        IRegionRepo _regionRepo;
        IEmployeeRepo _employeeRepo;
        INotificationRepo _notificationRepo;
        IStoreRepo _storeRepo;
        public TerritoriesService(IStateRepo stateRepo, IRegionRepo regionRepo, IEmployeeRepo employeeRepo, INotificationRepo notificationRepo, IStoreRepo storeRepo)
        {
            _stateRepo = stateRepo;
            _regionRepo = regionRepo;
            _employeeRepo = employeeRepo;
            _notificationRepo = notificationRepo;
            _storeRepo = storeRepo;
        }

        public async Task<BaseResponse> AssignAdministrator(AssignAdministratorDto assignAdministrator)
        {
            var administrator = await _employeeRepo.GetEmployee(assignAdministrator.AdministratorId);
            var region = await _regionRepo.GetRegion(assignAdministrator.RegionId);
            if (administrator == null || region == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to retrieve Region or Administrator",
                    Success = false
                };
            }
            else if (administrator.EmployeeType != Entities.Enums.EmployeeType.Adminitrator)
            {
                return new BaseResponse()
                {
                    Message = "Employee is not qualified for this role",
                    Success = false
                };
            }
            region.AdministratorId = assignAdministrator.AdministratorId;
            await _regionRepo.UpdateAsync(region);
            var Notification = new Notification()
            {
                UserId = null,
                EntityId = region.Id,
                Entity = Entities.Enums.EntityType.Region,
                Details = $"{administrator.User.FirstName} {administrator.User.LastName} has been made Administrator of {region.RegionName}",
            };
            await _notificationRepo.CreateAsync(Notification);
            var AdministratorNotification = new Notification()
            {
                UserId = administrator.UserId,
                EntityId = region.Id,
                Entity = Entities.Enums.EntityType.Region,
                Details = $"Congratulations {administrator.User.FirstName} {administrator.User.LastName}. You've been made Administrator of {region.RegionName}",
            };
            await _notificationRepo.CreateAsync(Notification);
            return new BaseResponse()
            {
                Message = "Administrator Assigned",
                Success = true
            };
        }

        public async Task<BaseResponse> AssignDirector(AssignDirectorDto assignDirector)
        {
            var director = await _employeeRepo.GetEmployee(assignDirector.DirectorId);
            var state = await _stateRepo.GetState(assignDirector.StateId);
            if (director == null || state == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to retrieve State or Director",
                    Success = false
                };
            }
            else if (director.EmployeeType != Entities.Enums.EmployeeType.Director)
            {
                return new BaseResponse()
                {
                    Message = "Employee is not qualified for this role",
                    Success = false
                };
            }
            state.DirectorId = assignDirector.DirectorId;
            await _stateRepo.UpdateAsync(state);
            var Notification = new Notification()
            {
                UserId = null,
                EntityId = state.Id,
                Entity = Entities.Enums.EntityType.State,
                Details = $"{director.User.FirstName} {director.User.LastName} has been made Director of {state.StateName}",
            };
            await _notificationRepo.CreateAsync(Notification);
            var AdministratorNotification = new Notification()
            {
                UserId = director.UserId,
                EntityId = state.Id,
                Entity = Entities.Enums.EntityType.State,
                Details = $"Congratulations {director.User.FirstName} {director.User.LastName}. You've been made Director of {state.StateName}",
            };
            await _notificationRepo.CreateAsync(Notification);
            return new BaseResponse()
            {
                Message = "Director Assigned",
                Success = true
            };
        }

        public async Task<BaseResponse> CreateRegion(CreateRegionDto createRegion)
        {
            var state = await _stateRepo.GetState(createRegion.StateId);
            if(state == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to retrieve State",
                    Success = false
                };
            }
            var region = new Region()
            {
                RegionName = createRegion.RegionName,
                StateId = createRegion.StateId,
            };
            await _regionRepo.CreateAsync(region);
            return new BaseResponse()
            {
                Message = "Region Created",
                Success = true
            };
        }

        public async Task<BaseResponse> CreateState(CreateStateDto createState)
        {
            var state = new State()
            {
                StateName = createState.StateName,
            };
            await _stateRepo.CreateAsync(state);
            return new BaseResponse()
            {
                Message = "State Created",
                Success = true
            };
        }

        public async Task<RegionResponse> GetRegions()
        {
            var region = await _regionRepo.GetRegions();
            if (region == null)
            {
                return new RegionResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Regions",
                    Success = false
                };
            }
            var regionList = new List<GetRegionDto>();
            foreach (var x in region) regionList.Add(GetRegionDetails(x));
            return new RegionResponse
            {
                Data = regionList,
                Success = true,
                Message = "States Retrieved"
            };
        }

        public async Task<StateResponse> GetStates()
        {
            var state = await _stateRepo.GetStates();
            if (state == null)
            {
                return new StateResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve States",
                    Success = false
                };
            }
            var stateList = new List<GetStateDto>();
            foreach (var x in state) stateList.Add(GetStateDetails(x));
            return new StateResponse
            {
                Data = stateList,
                Success = true,
                Message = "States Retrieved"
            };
        }

        public async Task<BaseResponse> UpdateRegion(UpdateRegionDto updateRegion)
        {
            var region = await _regionRepo.GetRegion(updateRegion.Id);
            if (region == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Retrieve Region",
                    Success = false
                };
            }
            region.RegionName = updateRegion.RegionName;
            await _regionRepo.UpdateAsync(region);
            return new BaseResponse()
            {
                Message = "Region Updated",
                Success = true
            };
        }

        public async Task<BaseResponse> UpdateState(UpdateStateDto updateState)
        {
            var state = await _stateRepo.GetState(updateState.Id);
            if (state == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Retrieve State",
                    Success = false
                };
            }
            state.StateName = updateState.StateName;
            await _stateRepo.UpdateAsync(state);
            return new BaseResponse()
            {
                Message = "State Updated",
                Success = true
            };
        }
        public GetRegionDto GetRegionDetails(Region x)
        {
            return new GetRegionDto()
            {
                Id = x.Id,
                StateId = x.StateId,
                RegionName = x.RegionName,
                AdministratorId = x.AdministratorId,
                Administrator = new GetEmployeeDto()
                {
                    Id = x.Administrator.Id,
                    EmployeeType = x.Administrator.EmployeeType,
                    StoreId = x.Administrator.StoreId,
                    UserId = x.Administrator.UserId,
                    User = new GetUserDto()
                    {
                        FirstName = x.Administrator.User.FirstName,
                        LastName = x.Administrator.User.LastName,
                        Email = x.Administrator.User.Email,
                        Picture = x.Administrator.User.Picture,
                        PhoneNumber = x.Administrator.User.PhoneNumber,
                    },
                    EmployedOn = x.Administrator.EmployedOn,
                    isFired = x.Administrator.isFired,
                    TeminationDate = x.Administrator.TeminationDate,
                    EmployeeAccountId = x.Administrator.EmployeeAccountId,
                    EmployeeAccount = new GetEmployeeAccountDto()
                    {
                        Id = x.Administrator.EmployeeAccount.Id,
                        EmployeeId = x.Administrator.EmployeeAccount.EmployeeId,
                        AccountName = x.Administrator.EmployeeAccount.AccountName,
                        BankName = x.Administrator.EmployeeAccount.BankName,
                        AccountNumber = x.Administrator.EmployeeAccount.AccountNumber,
                    },
                    Salary = new GetSalaryDto()
                    {
                        EmployeeId = x.Administrator.Salary.EmployeeId,
                        PAYEId = x.Administrator.Salary.PAYEId,
                        PAYE = new GetPAYEDto()
                        {
                            Id = x.Administrator.Salary.PAYE.Id,
                            EmployeeType = x.Administrator.Salary.PAYE.EmployeeType,
                            PAYERate = x.Administrator.Salary.PAYE.PAYERate,
                        },
                        SalaryAmount = x.Administrator.Salary.SalaryAmount,
                        PAYETax = x.Administrator.Salary.PAYETax,
                        NETpay = x.Administrator.Salary.NETpay,
                    }
                },
                Stores = x.Stores.Select(c => new GetStoreDto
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
                   StoreEmployees = c.StoreEmployees.Select(y => new GetStoreEmployeeDto
                   {
                       StoreId = y.Id,
                       EmployeeId = y.EmployeeId,
                       Employee = new GetEmployeeDto()
                       {
                           Id = y.Id,
                           EmployeeType = y.Employee.EmployeeType,
                           StoreId = y.Employee.StoreId,
                           UserId = y.Employee.UserId,
                           User = new GetUserDto()
                           {
                               FirstName = y.Employee.User.FirstName,
                               LastName = y.Employee.User.LastName,
                               Email = y.Employee.User.Email,
                               Picture = y.Employee.User.Picture,
                               PhoneNumber = y.Employee.User.PhoneNumber,
                           },
                           EmployedOn = y.Employee.EmployedOn,
                           isFired = y.Employee.isFired,
                           TeminationDate = y.Employee.TeminationDate,
                           EmployeeAccountId = y.Employee.EmployeeAccountId,
                           EmployeeAccount = new GetEmployeeAccountDto()
                           {
                               Id = y.Employee.EmployeeAccount.Id,
                               EmployeeId = y.Employee.EmployeeAccount.EmployeeId,
                               AccountName = y.Employee.EmployeeAccount.AccountName,
                               BankName = y.Employee.EmployeeAccount.BankName,
                               AccountNumber = y.Employee.EmployeeAccount.AccountNumber,
                           },
                           Salary = new GetSalaryDto()
                           {
                               EmployeeId = y.Employee.Salary.EmployeeId,
                               PAYEId = y.Employee.Salary.PAYEId,
                               PAYE = new GetPAYEDto()
                               {
                                   Id = y.Employee.Salary.PAYE.Id,
                                   EmployeeType = y.Employee.Salary.PAYE.EmployeeType,
                                   PAYERate = y.Employee.Salary.PAYE.PAYERate,
                               },
                               SalaryAmount = y.Employee.Salary.SalaryAmount,
                               PAYETax = y.Employee.Salary.PAYETax,
                               NETpay = y.Employee.Salary.NETpay,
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
                }).ToList(),
             };
        }
        public GetStateDto GetStateDetails(State x)
        {
            return new GetStateDto()
            {
                Id = x.Id,
                StateName = x.StateName,
                DirectorId = x.DirectorId,
                Director = new GetEmployeeDto()
                {
                    Id = x.Director.Id,
                    EmployeeType = x.Director.EmployeeType,
                    StoreId = x.Director.StoreId,
                    UserId = x.Director.UserId,
                    User = new GetUserDto()
                    {
                        FirstName = x.Director.User.FirstName,
                        LastName = x.Director.User.LastName,
                        Email = x.Director.User.Email,
                        Picture = x.Director.User.Picture,
                        PhoneNumber = x.Director.User.PhoneNumber,
                    },
                    EmployedOn = x.Director.EmployedOn,
                    isFired = x.Director.isFired,
                    TeminationDate = x.Director.TeminationDate,
                    EmployeeAccountId = x.Director.EmployeeAccountId,
                    EmployeeAccount = new GetEmployeeAccountDto()
                    {
                        Id = x.Director.EmployeeAccount.Id,
                        EmployeeId = x.Director.EmployeeAccount.EmployeeId,
                        AccountName = x.Director.EmployeeAccount.AccountName,
                        BankName = x.Director.EmployeeAccount.BankName,
                        AccountNumber = x.Director.EmployeeAccount.AccountNumber,
                    },
                    Salary = new GetSalaryDto()
                    {
                        EmployeeId = x.Director.Salary.EmployeeId,
                        PAYEId = x.Director.Salary.PAYEId,
                        PAYE = new GetPAYEDto()
                        {
                            Id = x.Director.Salary.PAYE.Id,
                            EmployeeType = x.Director.Salary.PAYE.EmployeeType,
                            PAYERate = x.Director.Salary.PAYE.PAYERate,
                        },
                        SalaryAmount = x.Director.Salary.SalaryAmount,
                        PAYETax = x.Director.Salary.PAYETax,
                        NETpay = x.Director.Salary.NETpay,
                    }
                },
                Regions = x.Regions.Select(c => new GetRegionDto
                {
                    Id = c.Id,
                    StateId = c.StateId,
                    RegionName = c.RegionName,
                    AdministratorId = c.AdministratorId,
                    Administrator = new GetEmployeeDto()
                    {
                        Id = c.Administrator.Id,
                        EmployeeType = c.Administrator.EmployeeType,
                        StoreId = c.Administrator.StoreId,
                        UserId = c.Administrator.UserId,
                        User = new GetUserDto()
                        {
                            FirstName = c.Administrator.User.FirstName,
                            LastName = c.Administrator.User.LastName,
                            Email = c.Administrator.User.Email,
                            Picture = c.Administrator.User.Picture,
                            PhoneNumber = c.Administrator.User.PhoneNumber,
                        },
                        EmployedOn = c.Administrator.EmployedOn,
                        isFired = c.Administrator.isFired,
                        TeminationDate = c.Administrator.TeminationDate,
                        EmployeeAccountId = c.Administrator.EmployeeAccountId,
                        EmployeeAccount = new GetEmployeeAccountDto()
                        {
                            Id = c.Administrator.EmployeeAccount.Id,
                            EmployeeId = c.Administrator.EmployeeAccount.EmployeeId,
                            AccountName = c.Administrator.EmployeeAccount.AccountName,
                            BankName = c.Administrator.EmployeeAccount.BankName,
                            AccountNumber = c.Administrator.EmployeeAccount.AccountNumber,
                        },
                        Salary = new GetSalaryDto()
                        {
                            EmployeeId = c.Administrator.Salary.EmployeeId,
                            PAYEId = c.Administrator.Salary.PAYEId,
                            PAYE = new GetPAYEDto()
                            {
                                Id = c.Administrator.Salary.PAYE.Id,
                                EmployeeType = c.Administrator.Salary.PAYE.EmployeeType,
                                PAYERate = c.Administrator.Salary.PAYE.PAYERate,
                            },
                            SalaryAmount = c.Administrator.Salary.SalaryAmount,
                            PAYETax = c.Administrator.Salary.PAYETax,
                            NETpay = c.Administrator.Salary.NETpay,
                        }
                    },
                    Stores = c.Stores.Select(f => new GetStoreDto
                    {

                       Id = f.Id,
                       StoreName = f.StoreName,
                       Address = f.Address,
                       State = f.State,
                       City = f.City,
                       Longitude = f.Longitude,
                       Latitude = f.Latitude,
                       QRCode = f.QRCode,
                       RegionId = f.RegionId,
                       ManagerId = f.ManagerId,
                       Manager = new GetEmployeeDto()
                       {
                            Id = f.Id,
                            EmployeeType = f.Manager.EmployeeType,
                            StoreId = f.Manager.StoreId,
                            UserId = f.Manager.UserId,
                            User = new GetUserDto()
                            {
                                FirstName = f.Manager.User.FirstName,
                                LastName = f.Manager.User.LastName,
                                Email = f.Manager.User.Email,
                                Picture = f.Manager.User.Picture,
                                PhoneNumber = f.Manager.User.PhoneNumber,
                            },
                            EmployedOn = f.Manager.EmployedOn,
                            isFired = f.Manager.isFired,
                            TeminationDate = f.Manager.TeminationDate,
                            EmployeeAccountId = f.Manager.EmployeeAccountId,
                            EmployeeAccount = new GetEmployeeAccountDto()
                            {
                                Id = f.Manager.EmployeeAccount.Id,
                                EmployeeId = f.Manager.EmployeeAccount.EmployeeId,
                                AccountName = f.Manager.EmployeeAccount.AccountName,
                                BankName = f.Manager.EmployeeAccount.BankName,
                                AccountNumber = f.Manager.EmployeeAccount.AccountNumber,
                            },
                            Salary = new GetSalaryDto()
                            {
                                EmployeeId = f.Manager.Salary.EmployeeId,
                                PAYEId = f.Manager.Salary.PAYEId,
                                PAYE = new GetPAYEDto()
                                {
                                    Id = f.Manager.Salary.PAYE.Id,
                                    EmployeeType = f.Manager.Salary.PAYE.EmployeeType,
                                    PAYERate = f.Manager.Salary.PAYE.PAYERate,
                                },
                                SalaryAmount = f.Manager.Salary.SalaryAmount,
                                PAYETax = f.Manager.Salary.PAYETax,
                                NETpay = f.Manager.Salary.NETpay,
                            }
                       },
                       StoreEmployees = f.StoreEmployees.Select(y => new GetStoreEmployeeDto
                       {
                           StoreId = y.Id,
                           EmployeeId = y.EmployeeId,
                           Employee = new GetEmployeeDto()
                           {
                               Id = y.Id,
                               EmployeeType = y.Employee.EmployeeType,
                               StoreId = y.Employee.StoreId,
                               UserId = y.Employee.UserId,
                               User = new GetUserDto()
                               {
                                   FirstName = y.Employee.User.FirstName,
                                   LastName = y.Employee.User.LastName,
                                   Email = y.Employee.User.Email,
                                   Picture = y.Employee.User.Picture,
                                   PhoneNumber = y.Employee.User.PhoneNumber,
                               },
                               EmployedOn = y.Employee.EmployedOn,
                               isFired = y.Employee.isFired,
                               TeminationDate = y.Employee.TeminationDate,
                               EmployeeAccountId = y.Employee.EmployeeAccountId,
                               EmployeeAccount = new GetEmployeeAccountDto()
                               {
                                   Id = y.Employee.EmployeeAccount.Id,
                                   EmployeeId = y.Employee.EmployeeAccount.EmployeeId,
                                   AccountName = y.Employee.EmployeeAccount.AccountName,
                                   BankName = y.Employee.EmployeeAccount.BankName,
                                   AccountNumber = y.Employee.EmployeeAccount.AccountNumber,
                               },
                               Salary = new GetSalaryDto()
                               {
                                   EmployeeId = y.Employee.Salary.EmployeeId,
                                   PAYEId = y.Employee.Salary.PAYEId,
                                   PAYE = new GetPAYEDto()
                                   {
                                       Id = y.Employee.Salary.PAYE.Id,
                                       EmployeeType = y.Employee.Salary.PAYE.EmployeeType,
                                       PAYERate = y.Employee.Salary.PAYE.PAYERate,
                                   },
                                   SalaryAmount = y.Employee.Salary.SalaryAmount,
                                   PAYETax = y.Employee.Salary.PAYETax,
                                   NETpay = y.Employee.Salary.NETpay,
                               }
                           }
                       }).ToList(),
                       Suppliers = f.StoreSuppliers.Select(d => new GetStoreSupplierDto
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
                       Product = f.Product.Select(o => new GetProductDto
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
                           Id = f.Id,
                           StoreId = f.Account.StoreId,
                           BankName = f.Account.BankName,
                           BusinessName =  f.Account.BusinessName,
                           AccountNumber = f.Account.AccountNumber,
                           Store = new GetStoreDetailsDto()
                           {
                               Id = f.Account.Store.Id,
                               StoreName = f.Account.Store.StoreName,
                               Address = f.Account.Store.Address,
                               State = f.Account.Store.State,
                               City = f.Account.Store.City,
                               QRCode = f.Account.QRCode
                           },
                       }
                    }).ToList(),
                }).ToList(),
            };
        }
    }
}
