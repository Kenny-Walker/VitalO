using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IVATService
    {
        Task<BaseResponse> CreateVAT(CreateVATDto createVAT);
        Task<BaseResponse> DeleteVAT(int id);
    }
}
