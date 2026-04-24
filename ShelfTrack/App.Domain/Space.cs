using System.ComponentModel.DataAnnotations;
using App.Domain.Identity;
using Base.Domain;
using Base.Resources.Common;

namespace App.Domain;

public class Space : BaseEntityUser<AppUser>
{
    [MaxLength(128)]
    public string Name { get; set; } = default!;

    public Guid? UpperSpaceId { get; set; }
    public Space? UpperSpace { get; set; }

    public ICollection<Space>? SubSpaces { get; set; }

    public ICollection<ItemInSpace>? ItemInSpaces { get; set; }
}