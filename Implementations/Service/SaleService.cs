using VitalO.Entities.Finance;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class SaleService : ISaleService
    {
        ISaleRepo _saleRepo;
        public SaleService(ISaleRepo saleRepo)
        {
            _saleRepo = saleRepo;
        }

        public async Task<SaleResponse> GetSales()
        {
            var sale = await _saleRepo.GetSales();
            if (sale == null)
            {
                return new SaleResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Sales",
                    Success = false
                };
            }
            var saleList = new List<GetSaleDto>();
            foreach (var x in sale) saleList.Add(GetSaleDetails(x));
            return new SaleResponse
            {
                Data = saleList,
                Success = true,
                Message = "sales Retrieved"
            };
        }
        public GetSaleDto GetSaleDetails(Sale x)
        {
            return new GetSaleDto()
            {
               Id = x.Id,
               ProductId = x.Id,
               Product = new GetProductDetailsDto()
               {
                   Id = x.Product.Id,
                   ProductName = x.Product.ProductName,
                   ProductImage = x.Product.ProductImage,
                   Type = x.Product.Type,
                   Description = x.Product.Description,
                   Price = x.Product.Price,
                   Quantity = x.Product.Quantity,
                   QRCode = x.Product.QRCode,
               },
               SalesToday = x.SalesToday,
               TotalSales = x.TotalSales,
               RevenueToday = x.RevenueToday,
               TotalRevenue = x.TotalRevenue,
               Date = x.Date
            };
        }
    }
}
