using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;
using System.Security.Cryptography;
using System;
using System.Net;
using System.Text;
using System.IO;
using System.Net.Http;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace VitalO.Implementations.Service
{
    public class TokenService : ITokenService
    {
        ITokenRepo _tokenRepo;
        ICustomerRepo _customerRepo;
        private IUserRepo _userRepo;
        private readonly IConfiguration configuration;
        private static readonly HttpClient client = new HttpClient();
        public TokenService(ITokenRepo tokenRepo, ICustomerRepo customerRepo, IConfiguration configuration, IUserRepo userRepo) 
        {
            _tokenRepo = tokenRepo;
            _customerRepo = customerRepo;
            this.configuration = configuration;
            _userRepo = userRepo;
        }

        public async Task<BaseResponse> SendToken(CreateTokenDto createToken)
        {
            var user = await _userRepo.GetAsync(x => x.Id == createToken.UserId && x.IsDeleted == false);
            if(user == null)
            {
                return new BaseResponse()
                { 
                    Message = "User Doesn't exist",
                    Success = false
                };
            }
            var token = new Token()
            {
                UserId = createToken.UserId,
                TokenKey = RandomNumberGenerator.GetInt32(100000, 9000000).ToString(),
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow.AddMinutes(30),
                Key = TokenPass.Active,
            };
            await _tokenRepo.CreateAsync(token);
            return new BaseResponse()
            {
                Message = "Token Sent",
                Success = true
            };
        }

        public async Task<BaseResponse> CheckToken()
        {
            var tokens = await _tokenRepo.GetAllAsync(x => x.Key == TokenPass.Active);
            foreach (var x in tokens)
            {
                if(DateTime.Now > x.StartTime && DateTime.Now < x.EndTime)
                {
                    return new BaseResponse()
                    {
                        Message = "Token Active",
                        Success = true,
                    };
                }
                x.Key = TokenPass.Inactive;
                await _tokenRepo.UpdateAsync(x);
                return new BaseResponse()
                {
                    Message = "Token Expired",
                    Success = true,
                };
            }
            return new BaseResponse()
            {
                Message = "Token Doesn't Exist",
                Success = false,
            };
        }

        public async Task<TokenResponse> ViewTokens()
        {
            var tokens = await _tokenRepo.GetAllAsync();
            if (tokens == null)
            {
                return new TokenResponse()
                {
                    Message = "No Tokens Found",
                    Success = false
                };
            }
            var tokenDtos = tokens.Select(GetTokenDetails).ToList();
            return new TokenResponse()
            {
                Message = "Tokens Found",
                Success = true,
                Data = tokenDtos
            };
        }
        public GetTokenDto GetTokenDetails(Token x)
        {
            return new GetTokenDto()
            {
                Id = x.Id,
                UserId = x.UserId,
                User = new GetUserDto()
                {
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Email = x.User.Email,
                    Picture = x.User.Picture,
                    UserType = x.User.UserType,
                },
                TokenKey = x.TokenKey,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                Key = x.Key
            };
        }
    }
}
