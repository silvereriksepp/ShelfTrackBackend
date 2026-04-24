using Microsoft.AspNetCore.Identity;

namespace App.Domain.Identity;

public class AppUser : IdentityUser<Guid>
{
 public ICollection<Space>? Spaces { get; set; }

 public ICollection<Category>? Categories { get; set; }

 public ICollection<Item>? Items { get; set; }

 public ICollection<WishList>? WishLists { get; set; }

 public ICollection<LentOut>? LentOuts { get; set; }
 public ICollection<AppRefreshToken>? RefreshTokens { get; set; }
}