using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ICardService
    {
        Task<BaseResponse> AddCard(CreateCardDto createCardDto);
        Task<BaseResponse> UpdateCard(UpdateCardDto updateCardDto);
        Task<CardResponse> GetCard(int UserId);
    }
}
