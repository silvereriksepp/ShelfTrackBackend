using System.ComponentModel.DataAnnotations;
using App.DAL.DTO;
using Base.Interfaces;

namespace App.BLL.DTO;

public class SpaceBLL : IDomainId
{
    [MaxLength(128)]
    public string Name { get; set; } = default!;

    public Guid? UpperSpaceId { get; set; }
    public SpaceBLL? UpperSpace { get; set; }

    public ICollection<SpaceBLL>? SubSpaces { get; set; }

    public ICollection<ItemInSpaceBLL>? ItemInSpaces { get; set; }
    public Guid Id { get; set; }
    [MaxLength(200)]
    [Display(Name = "Description",  ResourceType = typeof(Base.Resources.Common.Commons))]
    public string? Description { get; set; }
}