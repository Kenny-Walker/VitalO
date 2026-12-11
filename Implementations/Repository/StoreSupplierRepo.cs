using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;

namespace VitalO.Implementations.Repository
{
    public class StoreSupplierRepo : GenericRepo<StoreSupplier>
    {
        public StoreSupplierRepo(VitalOContext Context) 
        {
            _Context = Context;
        }

    }
}
