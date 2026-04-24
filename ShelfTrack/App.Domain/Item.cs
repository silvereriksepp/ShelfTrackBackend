using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;
using App.Domain.Identity;
using Base.Domain;
using Base.Resources.Common;
using Microsoft.Extensions.Primitives;

namespace App.Domain;

public class Item : BaseEntityUser<AppUser>
{
    [MaxLength(128)]
    [Display(
        Name = "Name2",
        ResourceType = typeof(Commons)
    )]
    public string Name { get; set; } = default!;

    public ICollection<ItemInCategory>? ItemInCategories { get; set; }
    public ICollection<ItemInSpace>? ItemInSpaces { get; set; }
    public ICollection<LentOut>? LentOuts { get; set; }
}