using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class TokenRepo : GenericRepo<Token>, ITokenRepo
    {
        public TokenRepo(VitalOContext Context) 
        {
            _Context = Context;
        }

        public async Task<Token> GetTokenById(int id)
        {
            return await _Context.Tokens.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Token> GetTokenByTokenKey(string Key)
        {
            return await _Context.Tokens.Include(x => x.User).FirstOrDefaultAsync(x => x.TokenKey == Key);
        }
    }
}
