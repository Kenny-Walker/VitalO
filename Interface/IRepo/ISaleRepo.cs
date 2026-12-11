using VitalO.Entities.Finance;

namespace VitalO.Interface.IRepo
{
    public interface ISaleRepo : IGenericRepo<Sale>
    {
        Task<IList<Sale>> GetSales();
        Task<IList<Sale>> GetProductSales(int ProductId);
    }
}
