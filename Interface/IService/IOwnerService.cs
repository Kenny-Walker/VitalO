using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IOwnerService
    {
        Task<OwnerResponse> GetAllOwners();
        Task<BaseResponse> CreateOwner(CreateOwnerDto createOwner);
        Task<BaseResponse> UpdateOwner(UpdateOwnerDto updateOwner);
        Task<BaseResponse> DeleteOwner(int Id);
        Task<BaseResponse> GetOwnerByUserId(int UserId);
        Task<BaseResponse> UpdatePassword(UpdateOwnerPasswordDto resetOwnerPassword);
    }
}
