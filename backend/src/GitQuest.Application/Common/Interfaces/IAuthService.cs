using GitQuest.Application.Authentication;

namespace GitQuest.Application.Common.Interfaces;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(RegisterDto request, CancellationToken cancellationToken);

    Task<AuthResult> LoginAsync(LoginDto request, CancellationToken cancellationToken);
}
