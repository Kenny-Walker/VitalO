using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class AIModelRepo : GenericRepo<AIModel>, IAIModelRepo
    {
        public AIModelRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<AIModel> GetAIModel(int Id)
        {
            return await _Context.AIModels.FirstOrDefaultAsync(x => x.Id == Id && x.IsDeleted == false);
        }

        public async Task<IList<AIModel>> GetAIModels()
        {
            return await _Context.AIModels.ToListAsync();
        }
    }
}
