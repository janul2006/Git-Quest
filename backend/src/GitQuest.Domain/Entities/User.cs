using Microsoft.AspNetCore.Identity;

namespace GitQuest.Domain.Entities;

public sealed class User : IdentityUser<Guid>
{
}
