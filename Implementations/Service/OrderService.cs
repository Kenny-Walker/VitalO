using VitalO.Entities;
using VitalO.Entities.Finance;
using VitalO.Entities.Identity;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class OrderService : IOrderService
    {
        private IUserRepo _userRepo;
        IOrderRepo _orderRepo;
        INotificationRepo _notificationRepo;
        IOrderProductRepo _orderProductRepo;
        IProductRepo _productRepo;
        public OrderService(IUserRepo userRepo, IOrderRepo orderRepo, INotificationRepo notificationRepo, IOrderProductRepo orderProductRepo, IProductRepo productRepo)
        {
            _userRepo = userRepo;
            _orderRepo = orderRepo;
            _notificationRepo = notificationRepo;
            _orderProductRepo = orderProductRepo;
            _productRepo = productRepo;
        }
        public async Task<BaseResponse> CreateOrder(CreateOrderDto createOrder)
        {
            var user = await _userRepo.GetAsync(x => x.Id == createOrder.UserId);
            if(user == null)
            {
                return new BaseResponse()
                {
                    Message = "User does not exist",
                    Success = false
                };
            }
            var order = new Order()
            {
                UserId = user.Id,
                StoreId = createOrder.StoreId,
                OrderNo = $"or#{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
            };
            await _orderRepo.CreateAsync(order);
            var orderProduct = new OrderProduct()
            {
                OrderId = order.Id,
                ProductId = createOrder.ProductId,
                ProductQuantity = createOrder.ProductQuantity,
            };
            await _orderProductRepo.CreateAsync(orderProduct);
            var product = await _productRepo.GetProduct(orderProduct.ProductId);
            product.Quantity -= createOrder.ProductQuantity;
            await _productRepo.UpdateAsync(product);
            var notification = new Notification()
            {
                UserId = user.Id,
                Entity = Entities.Enums.EntityType.Order,
                EntityId = order.Id,
                Details = $"Order {order.OrderNo} Created",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Order Created",
                Success = true
            };
        }

        public async Task<BaseResponse> ClearOrder(string QRCode)
        {
            var order = await _orderRepo.GetQROrder(QRCode);
            if(order != null && order.isPaid == true)
            {
                order.isDelivered = true;
                await _orderRepo.UpdateAsync(order);
                var notification = new Notification()
                {
                    UserId = order.UserId,
                    EntityId = order.Id,
                    Entity = Entities.Enums.EntityType.Order,
                    Details = $"Your order {order.OrderNo} has been delivered",
                };
                await _notificationRepo.CreateAsync(notification);
                var Storenotification = new Notification()
                {
                    UserId = null,
                    EntityId = order.Id,
                    Entity = Entities.Enums.EntityType.Order,
                    Details = $"Order {order.OrderNo} has been delivered",
                };
                await _notificationRepo.CreateAsync(notification);
                return new BaseResponse()
                {
                    Message = "Order Delivered",
                    Success = true
                };
            }
            return new BaseResponse()
            {
                Message = "Failed to fetch Order",
                Success = false
            };

        }

        public async Task<OrderResponse> GetAllOrders()
        {
            var order = await _orderRepo.GetOrders();
            if (order == null)
            {
                return new OrderResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve Orders",
                    Success = false
                };
            }
            var orderList = new List<GetOrderDto>();
            foreach (var x in order) orderList.Add(GetOrderDetails(x));
            return new OrderResponse
            {
                Data = orderList,
                Success = true,
                Message = "Orders Retrieved"
            };
        }

        public async Task<OrderResponse> GetOrders(int StoreId)
        {
            var order = await _orderRepo.GetStoreOrders(StoreId);
            if (order == null)
            {
                return new OrderResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve Orders",
                    Success = false
                };
            }
            var orderList = new List<GetOrderDto>();
            foreach (var x in order) orderList.Add(GetOrderDetails(x));
            return new OrderResponse
            {
                Data = orderList,
                Success = true,
                Message = "Orders Retrieved"
            };
        }
        public async Task<OrderResponse> GetUserOrders(int UserId)
        {
            var order = await _orderRepo.GetUserOrders(UserId);
            if (order == null)
            {
                return new OrderResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve Orders",
                    Success = false
                };
            }
            var orderList = new List<GetOrderDto>();
            foreach (var x in order) orderList.Add(GetOrderDetails(x));
            return new OrderResponse
            {
                Data = orderList,
                Success = true,
                Message = "Orders Retrieved"
            };
        }
        public async Task<BaseResponse> UpdateOrder(UpdateOrderDto updateOrder)
        {
            var orderProduct = await _orderProductRepo.GetAsync(x => x.OrderId == updateOrder.OrderId && x.ProductId == updateOrder.ProductId);
            if (orderProduct.Product == null)
            {
                var productOrder = new OrderProduct()
                {
                    ProductId = updateOrder.ProductId,
                    OrderId = updateOrder.OrderId,
                };
                await _orderProductRepo.CreateAsync(productOrder);
                productOrder.ProductQuantity += 1;
                var product = await _productRepo.GetProduct(productOrder.ProductId);
                product.Quantity -= 1;
                await _productRepo.UpdateAsync(product);
                return new BaseResponse()
                {
                    Message = "Order Updated",
                    Success = false
                };
            }
            else if (orderProduct.Product != null && updateOrder.isRemoved == false)
            {
                orderProduct.ProductQuantity += 1;
                await _orderProductRepo.UpdateAsync(orderProduct);
                var product = await _productRepo.GetProduct(orderProduct.ProductId);
                product.Quantity -= 1;
                await _productRepo.UpdateAsync(product);
                return new BaseResponse()
                {
                    Message = "Order Updated",
                    Success = false
                };
            }
            else if (orderProduct.Product != null && updateOrder.isRemoved == true)
            {
                orderProduct.ProductQuantity -= 1;
                if(orderProduct.ProductQuantity <= 0)
                {
                    orderProduct.ProductQuantity = 0;
                    await _orderProductRepo.UpdateAsync(orderProduct);
                }
                await _orderProductRepo.UpdateAsync(orderProduct);
                var product = await _productRepo.GetProduct(orderProduct.ProductId);
                product.Quantity -= 1;
                await _productRepo.UpdateAsync(product);
                return new BaseResponse()
                {
                    Message = "Order Updated",
                    Success = false
                };
            }
            return new BaseResponse()
            {
                Message = "Failed to update order",
                Success = false
            };
        }
        public GetOrderDto GetOrderDetails(Order x)
        {
            return new GetOrderDto()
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
                OrderNo = x.OrderNo,
                StoreId = x.StoreId,
                Store = new GetStoreDetailsDto()
                {
                    Id = x.Store.Id,
                    Address = x.Store.Address,
                    StoreName = x.Store.StoreName,
                    State = x.Store.State,
                    City = x.Store.City,
                    QRCode = x.Store.QRCode,
                    Latitude = x.Store.Latitude,
                    Longitude = x.Store.Longitude,
                },
                QRCode = x.QRCode,
                Products = x.OrderProduct.Select(y => new GetOrderProductDto()
                {
                    ProductId = y.ProductId,
                    ProductQuantity = y.ProductQuantity,
                    Product = new GetProductDto()
                    {
                        Id = y.Product.Id,
                        StoreId = y.Product.StoreId,
                        ProductName = y.Product.ProductName,
                        ProductImage = y.Product.ProductImage,
                        Description = y.Product.Description,
                        Type = y.Product.Type,
                        Price = y.Product.Price,
                        Quantity = y.Product.Quantity,
                        QRCode = y.Product.QRCode
                    }
                }).ToList(),
                isPaid = x.isPaid,
                isCleared = x.isCleared,
                isDelivered = x.isDelivered,
                TransactionId = x.TransactionId,
                Transcation = new GetTransactionDto()
                {
                    Id = x.Transcation.Id,
                    UserId = x.Transcation.UserId,
                    User = new GetUserDto()
                    {
                        FirstName = x.Transcation.User.FirstName,
                        LastName = x.Transcation.User.LastName,
                        Email = x.Transcation.User.Email,
                        PhoneNumber = x.Transcation.User.PhoneNumber,
                        Picture = x.Transcation.User.Picture,
                    },
                    OrderId = x.Transcation.OrderId,
                    VATRate = x.Transcation.VATRate,
                    PurchaseDate = x.Transcation.PurchaseDate,
                    Price = x.Transcation.Price,
                    TransactionFee = x.Transcation.TransactionFee,
                    ReferenceNo = x.Transcation.ReferenceNo,
                    PaymentStatus = x.Transcation.PaymentStatus,
                }
            };
        }
    }

    public class OrderOTCService : IOrderOTCService
    {
        IOrderOTCRepo _orderOTCRepo;
        INotificationRepo _notificationRepo;
        IStoreRepo _storeRepo;
        IOrderOTCProductRepo _orderOTCProductRepo;
        ITransactionVATRepo _transactionVATRepo;
        IProductRepo _productRepo;
        IIncomeRepo _incomeRepo;
        ISaleRepo _saleRepo;
        public OrderOTCService(IOrderOTCRepo orderOTCRepo, INotificationRepo notificationRepo, IStoreRepo storeRepo, IOrderOTCProductRepo orderOTCProductRepo, ITransactionVATRepo transactionVATRepo, IProductRepo productRepo, IIncomeRepo incomeRepo, ISaleRepo saleRepo)
        {
            _orderOTCRepo = orderOTCRepo;
            _notificationRepo = notificationRepo;
            _storeRepo = storeRepo;
            _orderOTCProductRepo = orderOTCProductRepo;
            _transactionVATRepo = transactionVATRepo;
            _productRepo = productRepo;
            _incomeRepo = incomeRepo;
            _saleRepo = saleRepo;
        }
        public async Task<BaseResponse> PlaceOrder(CreateOrderOTCDto createOrderOTC)
        {
            var store = await _storeRepo.GetStoreById(createOrderOTC.StoreId);
            if(store == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Get Store",
                    Success = false
                };
            };
            var vatRate = await _transactionVATRepo.GetCurrentTransactionVAT(true);
            var otcOrder = new OrderOTC()
            {
                StoreId = createOrderOTC.StoreId,
                AttendedBy = createOrderOTC.AttendedBy,
                StoreAddress = store.Address,
                FirstName = createOrderOTC.FirstName,
                LastName = createOrderOTC.LastName,
                OrderNo = $"otc#{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
                VATRate = vatRate.VAT.Rate,
            };
            await _orderOTCRepo.CreateAsync(otcOrder);
            foreach(var x in createOrderOTC.OTCProduct)
            {
                var otcProductOrder = new OrderOTCProduct()
                {
                    OrderOTCId = otcOrder.Id,
                    ProductId = x.ProductId,
                    ProductQuantity = x.ProductQuantity,
                };
                await _orderOTCProductRepo.CreateAsync(otcProductOrder);
                var product = await _productRepo.GetProduct(x.ProductId);
                otcOrder.Price += product.Price * x.ProductQuantity;
                await _orderOTCRepo.UpdateAsync(otcOrder);
            }
            otcOrder.TransactionFee = ((otcOrder.VATRate/100) * otcOrder.Price) + otcOrder.Price;
            await _orderOTCRepo.UpdateAsync(otcOrder);
            foreach(var x in createOrderOTC.OTCProduct)
            {
                var product = await _productRepo.GetProduct(x.ProductId);
                product.Quantity -= x.ProductQuantity;
                await _productRepo.UpdateAsync(product);
            }
            foreach(var x in otcOrder.OrderOTCProduct)
            {
                var checkincome = await _incomeRepo.GetIncomeToday(x.ProductId);
                if (checkincome != null)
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
                    Date = new DateOnly()
                };
                await _incomeRepo.CreateAsync(income);
                var checkSale = await _saleRepo.GetAsync(t => t.ProductId == x.ProductId && t.Date == DateOnly.FromDateTime(DateTime.Today));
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
                    StoreId = x.Product.StoreId,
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
                    Details = $"{x.ProductQuantity} pieces of {sale.Product.ProductName} was just sold!"
                };
                await _notificationRepo.CreateAsync(StoreNotification);
            }
            return new BaseResponse()
            {
                Message = "Order Created",
                Success = true
            };
            
        }
        public async Task<OrderOTCResponse> GetAllOrdersOTC()
        {
            var order = await _orderOTCRepo.GetOrders();
            if (order == null)
            {
                return new OrderOTCResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve Orders",
                    Success = false
                };
            }
            var orderList = new List<GetOrderOTCDto>();
            foreach (var x in order) orderList.Add(GetOrderOTCDetails(x));
            return new OrderOTCResponse
            {
                Data = orderList,
                Success = true,
                Message = "Orders Retrieved"
            };
        }

        public async Task<OrderOTCResponse> GetOrdersOTC(int StoreId)
        {
            var order = await _orderOTCRepo.GetStoreOrders(StoreId);
            if (order == null)
            {
                return new OrderOTCResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve Orders",
                    Success = false
                };
            }
            var orderList = new List<GetOrderOTCDto>();
            foreach (var x in order) orderList.Add(GetOrderOTCDetails(x));
            return new OrderOTCResponse
            {
                Data = orderList,
                Success = true,
                Message = "Orders Retrieved"
            };
        }

        public GetOrderOTCDto GetOrderOTCDetails(OrderOTC c)
        {
            return new GetOrderOTCDto()
            {
                Id = c.Id,
                OrderNo = c.OrderNo,
                FirstName = c.FirstName,
                LastName = c.LastName,
                StoreId = c.StoreId,
                Store = new GetStoreDetailsDto()
                {
                    Id = c.Store.Id,
                    Address = c.Store.Address,
                    StoreName = c.Store.StoreName,
                    State = c.Store.State,
                    City = c.Store.City,
                    QRCode = c.Store.QRCode,
                    Latitude = c.Store.Latitude,
                    Longitude = c.Store.Longitude,
                },
                AttendedBy = c.AttendedBy,
                Products = c.OrderOTCProduct.Select(y => new GetOrderOTCProductDto()
                {
                    ProductId = y.ProductId,
                    ProductQuantity = y.ProductQuantity,
                    Product = new GetProductDto()
                    {
                        Id = y.Product.Id,
                        StoreId = y.Product.StoreId,
                        ProductName = y.Product.ProductName,
                        ProductImage = y.Product.ProductImage,
                        Description = y.Product.Description,
                        Type = y.Product.Type,
                        Price = y.Product.Price,
                        Quantity = y.Product.Quantity,
                        QRCode = y.Product.QRCode
                    }
                }).ToList(),
                Price = c.Price,
                VAT = c.VATRate,
                VATPrice = (c.VATRate / 100) * c.Price,
                isCleared = c.isCleared,
                TransactionFee = c.TransactionFee,
            };
        }
    }
}
