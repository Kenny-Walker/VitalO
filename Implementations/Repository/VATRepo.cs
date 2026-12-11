using VitalO.Context;
using VitalO.Entities;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class VATRepo : GenericRepo<VAT>, IVATRepo
    {
        public VATRepo(VitalOContext Context) 
        {
            _Context = Context;
        }
    }
}
