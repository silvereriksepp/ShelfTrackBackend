using System.ComponentModel.DataAnnotations;
using App.Domain.Identity;
using Base.Domain;

namespace App.Domain;

public class WishList : BaseEntityUser<AppUser>
{
    [MaxLength(256)]
    public string ItemName { get; set; } = default!;
}