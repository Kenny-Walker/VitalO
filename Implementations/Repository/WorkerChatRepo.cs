using VitalO.Context;
using VitalO.Entities;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class WorkerChatRepo : GenericRepo<WorkerChat>, IWorkerChatRepo
    {
        public WorkerChatRepo(VitalOContext Context)
        {
            _Context = Context;
        }
    }
    public class WorkerTeamChatRepo : GenericRepo<WorkerTeamChat>, IWorkerTeamChatRepo
    {
        public WorkerTeamChatRepo(VitalOContext Context)
        {
            _Context = Context;
        }
    }
}
