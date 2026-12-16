using VitalO.Context;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;


namespace VitalO.Implementations.Repository
{
    public class WorkerChatMemberRepo : GenericRepo<WorkerChatMembers>, IWorkerChatMemberRepo
    {
        public WorkerChatMemberRepo(VitalOContext Context)
        {
            _Context = Context;
        }
    }
}
