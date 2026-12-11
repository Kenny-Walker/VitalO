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
                StartTime = DateTime.Now,
                EndTIme = DateTime.Now.AddMinutes(30),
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
                if(DateTime.Now > x.StartTime && DateTime.Now < x.EndTIme)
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

    }
}
