using App.Domain.Identity;
using Base.Domain;

namespace App.Domain;

public class ItemInCategory : BaseEntityUser<AppUser>
{
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }

    public Guid ItemId { get; set; }
    public Item? Item { get; set; }
}