using Microsoft.Extensions.Configuration;

namespace Services;

public class AuthService : IAuthService
{
    private readonly IConfiguration _cfg;
    public AuthService(IConfiguration cfg) => _cfg = cfg;
}
