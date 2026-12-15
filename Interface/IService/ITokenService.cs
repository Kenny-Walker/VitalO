using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ITokenService
    {
        Task<BaseResponse> SendToken(CreateTokenDto createToken);
        Task<BaseResponse> CheckToken();
        Task<TokenResponse> ViewTokens();

    }
}
