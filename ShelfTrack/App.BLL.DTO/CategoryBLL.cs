using System.ComponentModel.DataAnnotations;
using App.DAL.DTO;
using App.Resources.Domain;
using Base.Interfaces;
using Base.Resources.Common;

namespace App.BLL.DTO;

public class CategoryBLL : IDomainId
{
    [MaxLength(128)]
    [Display(Name = "Name2", ResourceType = typeof(Commons))]
    public string Name { get; set; } = default!;

    public Guid? UpperCategoryId { get; set; }

    [Display(Name = "UpperCategory", ResourceType = typeof(Category))]
    public CategoryBLL? UpperCategory { get; set; }

    public ICollection<CategoryBLL>? SubCategories { get; set; }

    public ICollection<ItemInCategoryBLL>? ItemInCategories { get; set; }

    public Guid Id { get; set; }

    [MaxLength(200)]
    [Display(Name = "Description",  ResourceType = typeof(Base.Resources.Common.Commons))]
    public string? Description { get; set; }
}