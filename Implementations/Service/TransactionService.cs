using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;
using System.Text;
using System.Text.Json;
using VitalO.Entities.Finance;

namespace VitalO.Implementations.Service
{
    public class TransactionService : ITransactionService
    {
        private IUserRepo _userRepo;
        private ITransactionRepo _transactionRepo;
        INotificationRepo _notificationRepo;
        IStoreRepo _propertyRepo;
        ITransactionVATRepo _transactionVATRepo;
        IIncomeRepo _incomeRepo;
        IOrderRepo _orderRepo;
        ISaleRepo _saleRepo;
        private readonly HttpClient _httpClient;
        private readonly string _secretKey;
        public TransactionService(IUserRepo userRepo, ITransactionRepo transactionRepo, INotificationRepo notificationRepo, IStoreRepo propertyRepo, HttpClient httpClient, IConfiguration configuration, ITransactionVATRepo transactionVATRepo, IIncomeRepo incomeRepo, IOrderRepo orderRepo, ISaleRepo saleRepo)
        {
            _userRepo = userRepo;
            _transactionRepo = transactionRepo;
            _notificationRepo = notificationRepo;
            _propertyRepo = propertyRepo;
            _transactionVATRepo = transactionVATRepo;
            _incomeRepo = incomeRepo;
            _orderRepo = orderRepo;
            _saleRepo = saleRepo;
            _httpClient = httpClient;
            _secretKey = configuration["Paystack:SecretKey"] ?? throw new InvalidOperationException("Secret key missing");
            _httpClient.BaseAddress = new Uri(configuration["Paystack:BaseUrl"] ?? "https://api.paystack.co/");
           
        }

        public async Task<BaseResponse> CreateTransaction(CreateTransactionDto createTransaction)
        {
            var user = await _userRepo.GetAsync(createTransaction.UserId);
            var order = await _orderRepo.GetOrder(createTransaction.OrderId);
            if (user == null || order == null)
            {
                return new BaseResponse()
                {
                    Message = "User does not exist",
                    Success = false
                };
            }
            var referenceNo = "VitalO-TX" + Guid.NewGuid().ToString("N").Substring(0, 8);
            var vatRate = await _transactionVATRepo.GetCurrentTransactionVAT(true);
            var transaction = new Transaction
            {
                OrderId = createTransaction.OrderId,
                UserId = createTransaction.UserId,
                VATRate = vatRate.VAT.Rate,
                Price = createTransaction.Price + ((createTransaction.Price * vatRate.VAT.Rate)/100),
                TransactionFee = createTransaction.Price,
                PaymentStatus = false,
                ReferenceNo = referenceNo
            };
            await _transactionRepo.CreateAsync(transaction);
            int totalAmountInKobo = (int)(createTransaction.TransactionFee * 100);
            var payload = new
            {
                email = user.Email,
                amount = totalAmountInKobo,
                reference = referenceNo,
            };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("transaction/initialize", content);
            if (!response.IsSuccessStatusCode)
            {
                return new BaseResponse
                {
                    Message = "Failed to initialize percentage split payment with Paystack.",
                    Success = false
                };
            }
            var responseString = await response.Content.ReadAsStringAsync();
            using var jsonDoc = JsonDocument.Parse(responseString);
            var root = jsonDoc.RootElement;

            if (!root.GetProperty("status").GetBoolean())
            {
                return new BaseResponse
                {
                    Message = "Paystack split initialization returned false.",
                    Success = false
                };
            }
            var authorizationUrl = root.GetProperty("data").GetProperty("authorization_url").GetString();
            transaction.PaymentStatus = true;
            await _transactionRepo.UpdateAsync(transaction);
            foreach (var x in order.OrderProduct)
            {
                var checkincome = await _incomeRepo.GetIncomeToday(x.ProductId);
                if(checkincome != null)
                {
                    checkincome.IncomeToday += x.ProductQuantity * x.Product.Price;
                    checkincome.IncomeMonth += x.ProductQuantity * x.Product.Price;
                    await _incomeRepo.UpdateAsync(checkincome);
                }
                var income = new Income()
                {
                    ProductId = x.ProductId,
                    StoreId = x.Product.StoreId,
                    IncomeToday = x.ProductQuantity * x.Product.Price,
                    Date = DateOnly.FromDateTime(DateTime.Today)
                };
                await _incomeRepo.CreateAsync(income);
                var checkSale = await _saleRepo.GetAsync(t=> t.ProductId == x.ProductId && t.Date == DateOnly.FromDateTime(DateTime.Today));
                if (checkSale != null)
                {
                    checkSale.RevenueToday += x.ProductQuantity * x.Product.Price;
                    checkSale.TotalRevenue += x.ProductQuantity * x.Product.Price;
                    checkSale.SalesToday += x.ProductQuantity;
                    checkSale.TotalSales += x.ProductQuantity;
                    await _saleRepo.UpdateAsync(checkSale);
                    var storeNotification = new Notification()
                    {
                        UserId = null,
                        EntityId = checkSale.Id,
                        Entity = Entities.Enums.EntityType.Sale,
                        Details = $"{x.ProductQuantity} pieces of {checkSale.Product.ProductName} was just sold!"
                    };
                    await _notificationRepo.CreateAsync(storeNotification);
                }
                var sale = new Sale()
                {
                    ProductId = x.ProductId,
                    StoreId = order.StoreId,
                    RevenueToday = x.ProductQuantity * x.Product.Price,
                    TotalRevenue = x.ProductQuantity * x.Product.Price,
                    SalesToday = x.ProductQuantity,
                    TotalSales = x.ProductQuantity,
                };
                await _saleRepo.CreateAsync(sale);
                var StoreNotification = new Notification()
                {
                    UserId = null,
                    EntityId = sale.Id,
                    Entity = Entities.Enums.EntityType.Sale,
                    Details = $"{sale.Product.ProductName} was just sold!"
                };
                await _notificationRepo.CreateAsync(StoreNotification);
            }
            
            var notification = new Notification()
            {
                UserId = createTransaction.UserId,
                EntityId = transaction.Order.Id,
                Entity = Entities.Enums.EntityType.Transaction,
                Details = $"Your Order {transaction.Order.OrderNo} has been paid."
            };
            return new BaseResponse
            {
                Message = authorizationUrl,
                Success = true
            };
        }

        public async Task<TransactionResponse> GetAllTransactions()
        {
            var transaction = await _transactionRepo.GetAllTransactions();
            if (transaction == null)
            {
                return new TransactionResponse
                {
                    Data = null,
                    Message = "Transactions Unavailable",
                    Success = false,
                };
            }
            var transactionList = new List<GetTransactionDto>();
            foreach (var x in transaction) transactionList.Add(GetTransactionDetails(x));
            return new TransactionResponse
            {
                Data = transactionList,
                Success = true,
                Message = "Transactions Retrieved"
            };
        }

        public async Task<BaseResponse> GetTransaction(int Id)
        {
            var transaction = await _transactionRepo.GetTransactionById(Id);
            if (transaction == null)
            {
                return new SingleTransactionResponse()
                {
                    Data = null,
                    Message = "Transaction not found",
                    Success = false,
                };
            }
            return new SingleTransactionResponse
            {
                Data = GetTransactionDetails(transaction),
                Message = "Transaction Found",
                Success = true
            };
        }

        public async Task<TransactionResponse> GetTransactionByUserId(int UserId)
        {
            var transaction = await _transactionRepo.GetTransactionsByUserId(UserId);
            if (transaction == null)
            {
                return new TransactionResponse
                {
                    Data = null,
                    Message = "Transactions Unavailable",
                    Success = false,
                };
            }
            var transactionList = new List<GetTransactionDto>();
            foreach (var x in transaction) transactionList.Add(GetTransactionDetails(x));
            return new TransactionResponse
            {
                Data = transactionList,
                Success = true,
                Message = "Transactions Retrieved"
            };
        }

        public GetTransactionDto GetTransactionDetails(Transaction x)
        {
            return new GetTransactionDto()
            {
                Id = x.Id,
                UserId = x.UserId,
                User = new GetUserDto()
                {
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Email = x.User.Email,
                    PhoneNumber = x.User.PhoneNumber,
                    Picture = x.User.Picture,
                },
                OrderId = x.OrderId,
                Order = new GetOrderDto()
                {
                    Id = x.Order.Id,
                    UserId = x.Order.UserId,
                    User = new GetUserDto()
                    {
                        FirstName = x.Order.User.FirstName,
                        LastName = x.Order.User.LastName,
                        Email = x.Order.User.Email,
                        PhoneNumber = x.Order.User.PhoneNumber,
                        Picture = x.Order.User.Picture,
                    },
                    StoreId = x.Order.StoreId,
                    Store = new GetStoreDetailsDto()
                    {
                        Id = x.Order.Store.Id,
                        StoreName = x.Order.Store.StoreName,
                        Address = x.Order.Store.Address,
                        State = x.Order.Store.State,
                        City = x.Order.Store.City,
                        Latitude = x.Order.Store.Latitude,
                        Longitude = x.Order.Store.Longitude,
                        QRCode = x.Order.Store.QRCode,
                    },
                    Products = x.Order.OrderProduct.Select(op => new GetOrderProductDto
                    {
                        ProductId = op.ProductId,
                        ProductQuantity = op.ProductQuantity,
                        Product = new GetProductDto
                        {
                            Id = op.Product.Id,
                            ProductName = op.Product.ProductName,
                            ProductImage = op.Product.ProductImage,
                            Type = op.Product.Type,
                            Description = op.Product.Description,
                            Quantity = op.Product.Quantity,
                            Price = op.Product.Price,
                            QRCode = op.Product.QRCode
                        }
                    }).ToList(),
                    isPaid = x.Order.isPaid,
                    isCleared = x.Order.isCleared,
                    OrderNo = x.Order.OrderNo,
                    isDelivered = x.Order.isDelivered,
                    QRCode = x.Order.QRCode
                },
                VATRate = x.VATRate,
                PurchaseDate = x.PurchaseDate,
                Price = x.Price,
                TransactionFee = x.TransactionFee,
                ReferenceNo = x.ReferenceNo,
                PaymentStatus = x.PaymentStatus,

            };
        }
    }
}
