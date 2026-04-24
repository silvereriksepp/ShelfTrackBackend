using App.Domain.Identity;
using Base.Domain;

namespace App.Domain;

public class ItemInSpace : BaseEntityUser<AppUser>
{
    public Guid SpaceId { get; set; }
    public Space? Space { get; set; }

    public Guid ItemId { get; set; }
    public Item? Item { get; set; }
}