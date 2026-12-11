using Microsoft.AspNetCore.Mvc;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class CardService : ICardService
    {
        private ICardRepo _cardRepo;
        private IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public CardService(ICardRepo cardRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _cardRepo = cardRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> AddCard(CreateCardDto createCardDto)
        {
            var user = await _userRepo.GetAsync(x => x.Id == createCardDto.UserId);
            if (user == null)
            {
                return new BaseResponse()
                {
                    Message = "Invalid User",
                    Success = false
                };
            }
            var card = new Card()
            {
                UserId = createCardDto.UserId,
                CardNumber = createCardDto.CardNumber,
                CVV = createCardDto.CVV,
                MY = createCardDto.MY,
            };
            await _cardRepo.CreateAsync(card);
            var notification = new Notification()
            {
                UserId = createCardDto.UserId,
                EntityId = card.Id,
                Entity = Entities.Enums.EntityType.Card,
                Details = "Card Added"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Card details created",
                Success = true
            };
        }

        public async Task<CardResponse> GetCard(int UserId)
        {
            var card = await _cardRepo.GetCard(UserId);
            if (card == null)
            {
                return new CardResponse()
                { 
                    Data = null,
                    Success = false,
                    Message = "Failed to retrieve card details"
                };
            }
            return new CardResponse()
            {
                Data = GetCardDetails(card),
                Message = "Card Retrieved",
                Success = true
            };
        }

        public async Task<BaseResponse> UpdateCard(UpdateCardDto updateCardDto)
        {
            var card = await _cardRepo.GetCard(updateCardDto.UserId);
            var user = await _userRepo.GetAsync(c => c.Id == updateCardDto.UserId);
            if(card != null && user.PassCode == updateCardDto.PassCode)
            {
                card.MY = updateCardDto.MY;
                card.CardNumber = updateCardDto.CardNumber;
                card.CVV = updateCardDto.CVV;
                await _cardRepo.UpdateAsync(card);
                var notification = new Notification()
                {
                    UserId = updateCardDto.UserId,
                    EntityId = card.Id,
                    Entity = Entities.Enums.EntityType.Card,
                    Details = "Card Updated"
                };
                await _notificationRepo.CreateAsync(notification);
                return new BaseResponse()
                {
                    Message = "Card Updated",
                    Success = true
                };
            }
            return new BaseResponse()
            {
                Message = "Failed to retrieve card",
                Success = false
            };
        }
        public GetCardDto GetCardDetails(Card x)
        {
            return new GetCardDto()
            {
                UserId = x.UserId,
                CardNumber = x.CardNumber,
                CVV = x.CVV,
                MY = x.MY,
                User = new GetUserDto()
                {
                    Id = x.Id,
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Email = x.User.Email,
                    Picture = x.User.Picture,
                    PhoneNumber = x.User.PhoneNumber,
                }
            };
        }
    }
}
