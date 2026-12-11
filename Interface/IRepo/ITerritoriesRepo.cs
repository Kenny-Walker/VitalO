using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IStateRepo : IGenericRepo<State>
    {
        Task<State> GetState(int Id);
        Task<IList<State>> GetStates();

    }

    public interface IRegionRepo : IGenericRepo<Region>
    {
        Task<Region> GetRegion(int Id);
        Task<IList<Region>> GetRegions();
    }
}
