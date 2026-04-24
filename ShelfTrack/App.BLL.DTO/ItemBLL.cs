using System.ComponentModel.DataAnnotations;
using App.DAL.DTO;
using Base.Interfaces;
using Base.Resources.Common;

namespace App.BLL.DTO;

public class ItemBLL : IDomainId
{
    [MaxLength(128)]
    [Display(
        Name = "Name2",
        ResourceType = typeof(Commons)
    )]
    public string Name { get; set; } = default!;

    public ICollection<ItemInCategoryBLL>? ItemInCategories { get; set; }
    public ICollection<ItemInSpaceBLL>? ItemInSpaces { get; set; }
    public ICollection<LentOutBLL>? LentOuts { get; set; }
    public Guid Id { get; set; }
    [MaxLength(200)]
    [Display(Name = "Description",  ResourceType = typeof(Base.Resources.Common.Commons))]
    public string? Description { get; set; }
}