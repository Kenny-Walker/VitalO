using VitalO.Entities.Finance;

namespace VitalO.Interface.IRepo
{
    public interface ITaxRateRepo : IGenericRepo<TaxRate>
    {
        Task<TaxRate> CurrentTaxRate(bool Current);
        Task<IList<TaxRate>> GetTaxRates();
    }
}
