using System.ComponentModel.DataAnnotations;
using Base.Interfaces;
using Base.Resources.Common;

namespace App.DAL.DTO;

public class ItemDAL : IDomainId
{
    [MaxLength(128)]
    [Display(
        Name = "Name2",
        ResourceType = typeof(Commons)
    )]
    public string Name { get; set; } = default!;

    public ICollection<ItemInCategoryDAL>? ItemInCategories { get; set; }
    public ICollection<ItemInSpaceDAL>? ItemInSpaces { get; set; }
    public ICollection<LentOutDAL>? LentOuts { get; set; }
    public Guid Id { get; set; }
    [MaxLength(200)]
    [Display(Name = "Description",  ResourceType = typeof(Commons))]
    public string? Description { get; set; }
}