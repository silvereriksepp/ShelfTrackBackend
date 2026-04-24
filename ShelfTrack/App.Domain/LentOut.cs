using System.ComponentModel.DataAnnotations;
using App.Domain.Identity;
using Base.Domain;
using Base.Resources.Common;

namespace App.Domain;

public class LentOut : BaseEntityUser<AppUser>
{
    [MaxLength(256)]
    public string LentToPerson { get; set; } = default!;

    public Guid ItemId { get; set; }
    public Item? Item { get; set; }

}