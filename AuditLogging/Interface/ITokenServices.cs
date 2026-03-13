using AuditLogging.Dto;
using AuditLogging.Entity;

namespace AuditLogging.Interface
{
    public interface ITokenServices
    {
        Task<TokenResponseDto> CreateTokenHandler(User user);
    }
}
