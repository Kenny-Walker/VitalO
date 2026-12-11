using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IPAYEService
    {
        Task<BaseResponse> AddPAYE(CreatePAYEDto createPAYE);
        Task<PAYEResponse> GetPAYE();
        Task<BaseResponse> UpdatePAYE(UpdatePAYEDto updatePAYE);
        Task<BaseResponse> DeletePAYE(int Id);
    }
}
