namespace GitQuest.Application.Authentication;

public sealed record AuthResult(
    bool Succeeded,
    AuthResponseDto? Value,
    IReadOnlyCollection<string> Errors)
{
    public static AuthResult Success(AuthResponseDto value)
    {
        return new AuthResult(true, value, Array.Empty<string>());
    }

    public static AuthResult Failure(params string[] errors)
    {
        return new AuthResult(false, null, errors);
    }

    public static AuthResult Failure(IEnumerable<string> errors)
    {
        return new AuthResult(false, null, errors.ToArray());
    }
}
