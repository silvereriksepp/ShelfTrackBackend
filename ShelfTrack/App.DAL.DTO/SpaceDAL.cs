using System.ComponentModel.DataAnnotations;
using Base.Interfaces;


namespace App.DAL.DTO;

public class SpaceDAL : IDomainId
{
    [MaxLength(128)]
    public string Name { get; set; } = default!;

    public Guid? UpperSpaceId { get; set; }
    public SpaceDAL? UpperSpace { get; set; }

    public ICollection<SpaceDAL>? SubSpaces { get; set; }

    public ICollection<ItemInSpaceDAL>? ItemInSpaces { get; set; }
    public Guid Id { get; set; }
    [MaxLength(200)]
    [Display(Name = "Description",  ResourceType = typeof(Base.Resources.Common.Commons))]
    public string? Description { get; set; }
}