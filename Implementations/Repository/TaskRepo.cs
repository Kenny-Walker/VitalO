using VitalO.Context;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repo
{
    public class TaskRepo : GenericRepo<Tasks>, ITaskRepo
    {
        public TaskRepo(VitalOContext Context)
        {
            _Context = Context;
        }
    }
}
