using VitalO.Entities;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class SupplierService : ISupplierService
    {
        ISupplierRepo _supplierRepo;
        IStoreRepo _storeRepo;
        IStoreSupplierRepo _storeSupplierRepo;
        INotificationRepo _notificationRepo;
        public SupplierService(ISupplierRepo supplierRepo, IStoreRepo storeRepo, IStoreSupplierRepo storeSupplierRepo, INotificationRepo notificationRepo)
        {
            _supplierRepo = supplierRepo;
            _storeRepo = storeRepo;
            _storeSupplierRepo = storeSupplierRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> AddSupplier(AddSupplierDto addSupplier)
        {
            var supplier = new Supplier()
            {
                SupplierName = addSupplier.SupplierName,
                Address = addSupplier.Address,
                Email = addSupplier.Email,
                PhoneNumber = addSupplier.PhoneNumber,
            };
            await _supplierRepo.CreateAsync(supplier);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = supplier.Id,
                Entity = Entities.Enums.EntityType.Supplier,
                Details = "New Supplier Added"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message ="Supplier Added",
                Success = true
            };
        }

        public async Task<BaseResponse> AssignStoreSupplier(AddStoreSupplierDto assignStoreSupplier)
        {
            var ss = await _storeSupplierRepo.GetAsync(x => x.StoreId == assignStoreSupplier.StoreId && x.SupplierId == assignStoreSupplier.SupplierId);
            var supplier = await _supplierRepo.GetSupplier(assignStoreSupplier.SupplierId);
            var store = await _storeRepo.GetStoreById(assignStoreSupplier.StoreId);
            if ((store == null || supplier == null) || ss != null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Assign Supplier",
                    Success = false
                };
            }
            var storeSupplier = new StoreSupplier()
            {
                StoreId = assignStoreSupplier.StoreId,
                SupplierId = assignStoreSupplier.SupplierId,
            };
            await _storeSupplierRepo.CreateAsync(storeSupplier);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = supplier.Id,
                Entity = Entities.Enums.EntityType.Supplier,
                Details = $"New Store Assigned to {supplier.SupplierName}"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Supplier Added",
                Success = true
            };
        }

        public async Task<SupplierResponse> GetStoreSuppliers(int StoreId)
        {
            var supplier = await _supplierRepo.GetStoreSuppliers(StoreId);
            if (supplier == null)
            {
                return new SupplierResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Suppliers",
                    Success = false
                };
            }
            var supplierList = new List<GetSupplierDto>();
            foreach (var x in supplier) supplierList.Add(GetSupplierDetails(x));
            return new SupplierResponse
            {
                Data = supplierList,
                Success = true,
                Message = "Suppliers Retrieved"
            };
        }

        public async Task<SupplierResponse> GetSuppliers()
        {
            var supplier = await _supplierRepo.GetSuppliers();
            if (supplier == null)
            {
                return new SupplierResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Suppliers",
                    Success = false
                };
            }
            var supplierList = new List<GetSupplierDto>();
            foreach (var x in supplier) supplierList.Add(GetSupplierDetails(x));
            return new SupplierResponse
            {
                Data = supplierList,
                Success = true,
                Message = "Suppliers Retrieved"
            };
        }
        public GetSupplierDto GetSupplierDetails(Supplier d)
        {
            return new GetSupplierDto
            {
                Id = d.Id,
                SupplierName = d.SupplierName,
                Address = d.Address,
                Email = d.Email,
                PhoneNumber = d.PhoneNumber,
                Stores = d.StoreSuppliers.Select(t => new GetStoreSupplierDto
                {
                    Id = t.Id,
                    StoreId = t.StoreId,
                    Store = new GetStoreDetailsDto()
                    {
                        Id = t.Id,
                        StoreName = t.Store.StoreName, 
                        Address = t.Store.Address,
                        State = t.Store.State, 
                        City = t.Store.City,
                        Latitude = t.Store.Latitude, 
                        Longitude = t.Store.Longitude,
                        QRCode = t.Store.QRCode
                    }
                }).ToList(),
            };
        }
    }
}
