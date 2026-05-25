namespace GitQuest.Application.Authentication;

public sealed record LoginDto(
    string Email,
    string Password);
