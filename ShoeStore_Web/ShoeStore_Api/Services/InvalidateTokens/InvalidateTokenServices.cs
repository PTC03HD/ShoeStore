using GenericRepository.GenericRepository;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.InvalidateTokens
{
    public class InvalidateTokenServices : IInvalidateTokenServices
    {
        private readonly IGenericRepository<InvalidatedToken, string> invalidTokenRepo;

        public InvalidateTokenServices(IGenericRepository<InvalidatedToken, string> invalidTokenRepo)
        {
            this.invalidTokenRepo = invalidTokenRepo;
        }

        public bool AddInvalidateToken(InvalidatedToken token)
        {
            if (token == null || token?.TokenId == null)
            {
                throw new ArgumentNullException("token is null");
            }
            int check = invalidTokenRepo.Insert(token);
            invalidTokenRepo.SaveChanges();
            return check > 0;
        }

        public bool DeleteInvalidateToken(string tokenId)
        {
            if (tokenId == null)
            {
                throw new ArgumentNullException("token id is null");
            }
            int check = invalidTokenRepo.Delete(tokenId);
            invalidTokenRepo.SaveChanges();
            return check > 0;
        }

        public IEnumerable<InvalidatedToken> GetInvalidateToken()
        {
            return invalidTokenRepo.Select().ToList();
        }

        public InvalidatedToken GetInvalidTokenWithKey(string tokenId)
        {
            if (tokenId == null)
            {
                throw new ArgumentNullException("token Id is null");
            }
            return invalidTokenRepo.SelectWithKey(tokenId);
        }
    }
}
