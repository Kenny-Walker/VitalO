using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Text;
using System.Text.Json;
using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class AccountService : IAccountService
    {
        private IAccountRepo _accountRepo;
        IStoreRepo _storeRepo;
        INotificationRepo _notificationRepo;
        public AccountService(IAccountRepo accountRepo, IStoreRepo storeRepo, INotificationRepo notificationRepo)
        {
            _accountRepo = accountRepo;
            _storeRepo = storeRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> AddAccount(CreateAccountDto createAccount)
        {
            var store = await _storeRepo.GetStoreById(createAccount.StoreId);
            if(store == null)
            {
                return new BaseResponse()
                {
                    Message = "Store does not exist",
                    Success = false
                };
            }
            var account = new Account()
            {
                StoreId = createAccount.StoreId,
                BusinessName = createAccount.BusinessName,
                BankName = createAccount.BankName,
                AccountNumber = createAccount.AccountNumber
            };
            await _accountRepo.CreateAsync(account);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = account.Id,
                Entity = Entities.Enums.EntityType.Account,
                Details = $"{store.StoreName} account added",

            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Account Created Successfully",
                Success = true
            };
            
        }

        public async Task<AccountResponse> GetAccounts()
        {
            var account = await _accountRepo.GetAccounts();
            if (account == null)
            {
                return new AccountResponse()
                {
                    Data = null,
                    Message = "Couldn't Retrieve Accounts",
                    Success = false
                };
            }
            var AccountsList = new List<GetAccountDto>();
            foreach (var x in account) AccountsList.Add(GetAccountDetails(x));
            return new AccountResponse
            {
                Data = AccountsList,
                Success = true,
                Message = "Accounts Retrieved Successfully"
            };
        }

        public async Task<BaseResponse> UpdateAccount(UpdateAccountDto updateAccount)
        {
            var account = await _accountRepo.GetAccount(updateAccount.Id);
            if(account == null)
            {
                return new BaseResponse()
                {
                    Message = "Account Retrieval Failed",
                    Success = false
                };
            }
            account.BusinessName = updateAccount.BusinessName;
            account.BankName = updateAccount.BankName;
            account.AccountNumber = updateAccount.AccountNumber;
            await _accountRepo.UpdateAsync(account);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = account.Id,
                Entity = Entities.Enums.EntityType.Account,
                Details = $"{account.Store.StoreName} account updated",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Account Updated Successfully",
                Success = true
            };
        }
        public GetAccountDto GetAccountDetails(Account x)
        {
            return new GetAccountDto()
            {
                Id = x.Id,
                StoreId = x.StoreId,
                Store = new GetStoreDetailsDto()
                {
                    Id = x.Store.Id,
                    StoreName = x.Store.StoreName,
                    Address = x.Store.Address,
                    State = x.Store.State,
                    City = x.Store.City,
                    QRCode = x.QRCode
                },
                BusinessName = x.BusinessName,
                BankName = x.BankName,
                AccountNumber = x.AccountNumber
            };
        }
    }
    public class EmployeeAccountService : IEmployeeAccountService
    {
        IEmployeeAccountRepo _employeeAccountRepo;
        IEmployeeRepo _employeeRepo;
        INotificationRepo _notificationRepo;

        public EmployeeAccountService(IEmployeeAccountRepo accountRepo, IEmployeeRepo employeeRepo, INotificationRepo notificationRepo)
        {
            _employeeAccountRepo = accountRepo;
            _employeeRepo = employeeRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> GetEmployeeAccount(int EmployeeId)
        {
            var account = await _employeeAccountRepo.GetAccount(EmployeeId);
            if (account == null)
            {
                return new LoneEmployeeAccountResponse()
                {
                    Data = null,
                    Message = "Couldn't Retrieve Account",
                    Success = false
                };
            }
            return new LoneEmployeeAccountResponse()
            {
                Data = GetEmployeeAccountDetails(account),
                Message = "Account Details Retrieved",
                Success = true
            };
        }

        public async Task<EmployeeAccountResponse> GetEmployeeAccounts()
        {
            var account = await _employeeAccountRepo.GetAccounts();
            if (account == null)
            {
                return new EmployeeAccountResponse()
                {
                    Data = null,
                    Message = "Couldn't Retrieve Accounts",
                    Success = false
                };
            }
            var AccountsList = new List<GetEmployeeAccountDto>();
            foreach (var x in account) AccountsList.Add(GetEmployeeAccountDetails(x));
            return new EmployeeAccountResponse
            {
                Data = AccountsList,
                Success = true,
                Message = "Accounts Retrieved Successfully"
            };
        }

        public async Task<BaseResponse> UpdateAccount(UpdateEmployeeAccountDto updateAccount)
        {
            var account = await _employeeAccountRepo.GetAccount(updateAccount.EmployeeId);
            var employee = await _employeeRepo.GetEmployee(updateAccount.EmployeeId);
            if(account == null || employee.isFired == true)
            {
                return new BaseResponse()
                {
                    Message = "Couldn't retrieve account",
                    Success = false
                };
            }
            account.AccountName = updateAccount.AccountName;
            account.BankName = updateAccount.BankName;
            account.AccountNumber = updateAccount.AccountNumber;
            await _employeeAccountRepo.UpdateAsync(account);
            var notification = new Notification()
            {
                UserId = employee.UserId,
                EntityId = account.Id,
                Entity = Entities.Enums.EntityType.EmployeeAccount,
                Details = "Account Bank Details Updated",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Account Updated",
                Success = true
            };
        }
        public GetEmployeeAccountDto GetEmployeeAccountDetails(EmployeeAccount x)
        {
            return new GetEmployeeAccountDto()
            {
                Id = x.Id,
                EmployeeId = x.EmployeeId,
                BankName = x.BankName,
                AccountName = x.AccountName,
                AccountNumber = x.AccountNumber
            };
        }
    }
}
