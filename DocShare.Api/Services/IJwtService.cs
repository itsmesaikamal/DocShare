using DocShare.Api.Models;

namespace DocShare.Api.Services{
public interface IJwtService
{
    string GenerateToken(User user);
}
}