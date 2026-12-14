using VitalO.Entities;
using VitalO.Entities.Finance;
using VitalO.Entities.Identity;
using VitalO.Entities.Workers;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class DeliveryService : IDeliveryService
    {
        IDeliveryRepo _deliveryRepo;
        INotificationRepo _notificationRepo;
        private IUserRepo _userRepo;
        IOrderRepo _orderRepo;
        IStoreRepo _storeRepo;
        public DeliveryService(IDeliveryRepo deliveryRepo, INotificationRepo notificationRepo, IUserRepo userRepo, IOrderRepo orderRepo, IStoreRepo storeRepo)
        {
            _deliveryRepo = deliveryRepo;
            _notificationRepo = notificationRepo;
            _userRepo = userRepo;
            _orderRepo = orderRepo;
            _storeRepo = storeRepo;
        }

        public async Task<BaseResponse> CancelDelivery(int Id)
        {
            var delivery = await _deliveryRepo.GetDelivery(Id);
            if (delivery == null || (delivery != null && delivery.DeliveryStatus == true))
            {
                return new BaseResponse()
                {
                    Message = "Failed To Cancel Delivery",
                    Success = false
                };
            }
            delivery.IsDeleted = true;
            await _deliveryRepo.DeleteAsync(delivery);
            delivery.Order.isDelivered = false;
            await _orderRepo.UpdateAsync(delivery.Order);
            var notification = new Notification()
            {
                UserId = delivery.UserId,
                EntityId = delivery.Id,
                Entity = Entities.Enums.EntityType.Delivery,
                Details = $"Delivery Cancelled",
            };
            await _notificationRepo.CreateAsync(notification);
            var StoreNotification = new Notification()
            {
                UserId = null,
                EntityId = delivery.Id,
                Entity = Entities.Enums.EntityType.Delivery,
                Details = $"Delivery Cancelled",
            };
            await _notificationRepo.CreateAsync(StoreNotification);
            return new BaseResponse()
            {
                Message = "Delivery Cancelled",
                Success = true
            };
        }
        public async Task<BaseResponse> ClearDelivery(int Id)
        {
            var delivery = await _deliveryRepo.GetDelivery(Id);
            if (delivery == null || (delivery != null && delivery.DeliveryStatus == true && delivery.Order.isDelivered == false))
            {
                return new BaseResponse()
                {
                    Message = "Failed To Clear Delivery",
                    Success = false
                };
            }
            delivery.DeliveryStatus = true;
            delivery.DeliveryDate = DateTime.UtcNow;
            await _deliveryRepo.UpdateAsync(delivery);
            delivery.Order.isDelivered = true;
            await _orderRepo.UpdateAsync(delivery.Order);
            var notification = new Notification()
            {
                UserId = delivery.UserId,
                EntityId = delivery.Order.Id,
                Entity = Entities.Enums.EntityType.Order,
                Details = $"Your Order Has Been Cleared",
            };
            await _notificationRepo.CreateAsync(notification);
            var StoreNotification = new Notification()
            {
                UserId = null,
                EntityId = delivery.Id,
                Entity = Entities.Enums.EntityType.Delivery,
                Details = $"Delivery Cleared",
            };
            await _notificationRepo.CreateAsync(StoreNotification);
            return new BaseResponse()
            {
                Message = "Delivery Cleared",
                Success = true
            };
        }

        public async Task<BaseResponse> CreateDelivery(CreateDeliveryDto createDelivery)
        {
            var user = await _userRepo.GetAsync(x => x.Id == createDelivery.UserId);
            var order = await _orderRepo.GetOrder(createDelivery.OrderId);
            var store = await _storeRepo.GetStoreById(createDelivery.StoreId);
            if(user == null || order == null || store == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Initiate Delivery",
                    Success = false
                };
            }
            var delivery = new Delivery()
            {
                UserId = createDelivery.UserId,
                StoreId = createDelivery.StoreId,
                OrderId = createDelivery.OrderId,
            };
            await _deliveryRepo.CreateAsync(delivery);
            order.isDelivered = true;
            await _orderRepo.UpdateAsync(order);
            var notification = new Notification()
            {
                UserId = user.Id,
                EntityId = delivery.Id,
                Entity = Entities.Enums.EntityType.Delivery,
                Details = $"Pickup your order {order.OrderNo} at {store.StoreName} {store.Address} {store.City} {store.State}",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Delivery Initiated",
                Success = true
            };
        }

        public async Task<DeliveryResponse> GetDeliveries()
        {
            var delivery = await _deliveryRepo.GetDeliveries();
            if (delivery == null)
            {
                return new DeliveryResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Deliveries",
                    Success = false
                };
            }
            var deliveryList = new List<GetDeliveryDto>();
            foreach (var x in delivery) deliveryList.Add(GetDeliveryDetails(x));
            return new DeliveryResponse
            {
                Data = deliveryList,
                Success = true,
                Message = "Deliveries Retrieved"
            };
        }

        public async Task<DeliveryResponse> GetStoreDeliveries(int StoreId)
        {
            var delivery = await _deliveryRepo.GetStoreDeliveries(StoreId);
            if (delivery == null)
            {
                return new DeliveryResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Deliveries",
                    Success = false
                };
            }
            var deliveryList = new List<GetDeliveryDto>();
            foreach (var x in delivery) deliveryList.Add(GetDeliveryDetails(x));
            return new DeliveryResponse
            {
                Data = deliveryList,
                Success = true,
                Message = "Deliveries Retrieved"
            };
        }

        public async Task<BaseResponse> UpdateDeliveryLocation(UpdateDeliveryDto updateDelivery)
        {
            var delivery = await _deliveryRepo.GetDelivery(updateDelivery.Id);
            if (delivery == null || (delivery != null && delivery.DeliveryStatus == true))
            {
                return new BaseResponse()
                {
                    Message = "Failed To Initiate Delivery",
                    Success = false
                };
            }
            delivery.StoreId = updateDelivery.StoreId;
            await _deliveryRepo.UpdateAsync(delivery);
            var notification = new Notification()
            {
                UserId = delivery.UserId,
                EntityId = delivery.Id,
                Entity = Entities.Enums.EntityType.Delivery,
                Details = $"Pickup your order {delivery.Order.OrderNo} at {delivery.Store.StoreName} {delivery.Store.Address} {delivery.Store.City} {delivery.Store.State}",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Delivery Location Updated",
                Success = true
            };
        }
        public GetDeliveryDto GetDeliveryDetails(Delivery x)
        {
            return new GetDeliveryDto()
            {
                Id = x.Id,
                UserId = x.UserId,
                User = new GetUserDto()
                {
                    Id = x.User.Id,
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Email = x.User.Email,
                    Picture = x.User.Picture,
                    PhoneNumber = x.User.PhoneNumber,
                    UserType = x.User.UserType
                },
                OrderId = x.OrderId,
                Order = new GetOrderDto()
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
                    OrderNo = x.Order.OrderNo,
                    StoreId = x.Order.StoreId,
                    Store = new GetStoreDetailsDto()
                    {
                        Id = x.Order.Store.Id,
                        Address = x.Order.Store.Address,
                        StoreName = x.Order.Store.StoreName,
                        State = x.Order.Store.State,
                        City = x.Order.Store.City,
                        QRCode = x.Order.Store.QRCode,
                        Latitude = x.Order.Store.Latitude,
                        Longitude = x.Order.Store.Longitude,
                    },
                    QRCode = x.Order.QRCode,
                    Products = x.Order.OrderProduct.Select(y => new GetOrderProductDto()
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
                    isPaid = x.Order.isPaid,
                    isCleared = x.Order.isCleared,
                    isDelivered = x.Order.isDelivered,
                    TransactionId = x.Order.TransactionId,
                    Transcation = new GetTransactionDto()
                    {
                        Id = x.Order.Transcation.Id,
                        UserId = x.Order.Transcation.UserId,
                        User = new GetUserDto()
                        {
                            FirstName = x.Order.Transcation.User.FirstName,
                            LastName = x.Order.Transcation.User.LastName,
                            Email = x.Order.Transcation.User.Email,
                            PhoneNumber = x.Order.Transcation.User.PhoneNumber,
                            Picture = x.Order.Transcation.User.Picture,
                        },
                        OrderId = x.Order.Transcation.OrderId,
                        VATRate = x.Order.Transcation.VATRate,
                        PurchaseDate = x.Order.Transcation.PurchaseDate,
                        Price = x.Order.Transcation.Price,
                        TransactionFee = x.Order.Transcation.TransactionFee,
                        ReferenceNo = x.Order.Transcation.ReferenceNo,
                        PaymentStatus = x.Order.Transcation.PaymentStatus,
                    }
                },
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
                DeliveryDate = x.DeliveryDate,
                DeliveryStatus = x.DeliveryStatus
            };
        }
    }
}
