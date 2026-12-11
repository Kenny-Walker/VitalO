using VitalO.Entities.Finance;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class IncomeService : IIncomeService
    {
        IIncomeRepo _incomeRepo;
        public IncomeService(IIncomeRepo incomeRepo)
        {
            _incomeRepo = incomeRepo;
        }

        public async Task<IncomeResponse> GetIncomes()
        {
            var income = await _incomeRepo.GetIncomes();
            if(income == null)
            {
                return new IncomeResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Income",
                    Success = false
                };
            }
            var IncomeList = new List<GetIncomeDto>();
            foreach (var x in income) IncomeList.Add(GetIncomeDetails(x));
            return new IncomeResponse
            {
                Data = IncomeList,
                Success = true,
                Message = "Incomes Retrieved"
            };
        }

        public async Task<IncomeResponse> GetStoreIncome(int StoreId)
        {
            var income = await _incomeRepo.GetStoreIncomes(StoreId);
            if (income == null)
            {
                return new IncomeResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Income",
                    Success = false
                };
            }
            var IncomeList = new List<GetIncomeDto>();
            foreach (var x in income) IncomeList.Add(GetIncomeDetails(x));
            return new IncomeResponse
            {
                Data = IncomeList,
                Success = true,
                Message = "Emails Retrieved"
            };
        }
        public GetIncomeDto GetIncomeDetails(Income x)
        {
            return new GetIncomeDto()
            {
                Id = x.Id,
                ProductId = x.ProductId,
                Product = new GetProductDetailsDto()
                {
                    Id = x.Product.Id,
                    ProductName = x.Product.ProductName,
                    ProductImage = x.Product.ProductImage,
                    Type = x.Product.Type,
                    Description = x.Product.Description,
                    Quantity = x.Product.Quantity,
                    Price = x.Product.Price,
                    QRCode = x.Product.QRCode
                },
                StoreId = x.StoreId,
                Store = new GetStoreDetailsDto()
                {
                    Id = x.Store.Id,
                    StoreName = x.Store.StoreName,
                    Address = x.Store.Address,
                    City = x.Store.City,
                    State = x.Store.State,
                    QRCode = x.Store.QRCode,
                    Latitude = x.Store.Latitude,
                    Longitude = x.Store.Longitude,
                },
                IncomeToday = x.IncomeToday,
                IncomeMonth = x.IncomeMonth,
                Description = x.Description,
                Date = x.Date
            };
        }
    }
}
