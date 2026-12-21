using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repo
{
    public class StoreSupplierRepo : GenericRepo<StoreSupplier>, IStoreSupplierRepo
    {
        public StoreSupplierRepo(VitalOContext Context) 
        {
            _Context = Context;
        }

    }
}
