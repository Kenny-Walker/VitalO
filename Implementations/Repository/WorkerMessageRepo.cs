using VitalO.Context;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class WorkerMessageRepo : GenericRepo<WorkerMessage>, IWorkerMessageRepo
    {
        public WorkerMessageRepo(VitalOContext Context)
        {
            _Context = Context;
        }
    }
    public class WorkerTeamMessageRepo : GenericRepo<WorkerTeamMessage>, IWorkerTeamMessageRepo
    {
        public WorkerTeamMessageRepo(VitalOContext Context)
        {
            _Context = Context;
        }
    }
}
