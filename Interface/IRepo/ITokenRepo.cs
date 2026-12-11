using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface ITokenRepo : IGenericRepo<Token>
    {
        Task<Token> GetTokenById(int Id);
        Task<Token> GetTokenByTokenKey(string Key);
    }
}
