using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.InvalidateTokens
{
    public interface IInvalidateTokenServices
    {
        IEnumerable<InvalidatedToken> GetInvalidateToken();

        InvalidatedToken GetInvalidTokenWithKey(string tokenId);

        bool AddInvalidateToken(InvalidatedToken token);

        bool DeleteInvalidateToken(string tokenId);
    }
}
