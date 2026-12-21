using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repo
{
    public class AIModelRepo : GenericRepo<AIModel>, IAIModelRepo
    {
        public AIModelRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<AIModel> GetAIModel(int Id)
        {
            return await _Context.AIModels.Include(x => x.ParentLineages.Where(l => l.IsDeleted == false)).FirstOrDefaultAsync(x => x.Id == Id && x.IsDeleted == false);
        }

        public async Task<IList<AIModel>> GetAIModels()
        {
            return await _Context.AIModels.Include(x => x.ParentLineages.Where(l => l.IsDeleted == false)).Where(x => x.IsDeleted == false).OrderByDescending(x => x.IsActive).ThenByDescending(x => x.Id).ToListAsync();
        }

        public async Task<AIModel?> GetActiveAIModel(AiCapabilities? requiredCapability = null)
        {
            var query = _Context.AIModels.Include(x => x.ParentLineages.Where(l => l.IsDeleted == false)).Where(x => x.IsDeleted == false && x.IsActive);

            if (requiredCapability.HasValue && requiredCapability.Value != AiCapabilities.None)
            {
                var flag = requiredCapability.Value;
                query = query.Where(x => (x.Capabilities & flag) == flag);
            }

            return await query.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
        }
    }
}