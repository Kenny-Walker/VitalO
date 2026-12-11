using VitalO.Context;
using VitalO.Entities.Identity;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repo
{
    public class UserRepo : GenericRepo<User>, IUserRepo
    {
        public UserRepo(VitalOContext Context)
        {
            _Context = Context;
        }
    }
}
