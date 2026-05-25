namespace GitQuest.Application.Authentication;

public sealed record RegisterDto(
    string Email,
    string UserName,
    string Password);
