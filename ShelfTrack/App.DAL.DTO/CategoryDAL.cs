using System.ComponentModel.DataAnnotations;
using Base.Interfaces;
using Base.Resources.Common;
using Category = App.Resources.Domain.Category;

namespace App.DAL.DTO
{
    public class CategoryDAL : IDomainId
    {
        [MaxLength(128)]
        [Display(Name = "Name2", ResourceType = typeof(Commons))]
        public string Name { get; set; } = default!;

        public Guid? UpperCategoryId { get; set; }

        [Display(Name = "UpperCategory", ResourceType = typeof(Category))]
        public CategoryDAL? UpperCategory { get; set; }

        public ICollection<CategoryDAL>? SubCategories { get; set; }

        public ICollection<ItemInCategoryDAL>? ItemInCategories { get; set; }

        public Guid Id { get; set; }

        [MaxLength(200)]
        [Display(Name = "Description",  ResourceType = typeof(Base.Resources.Common.Commons))]
        public string? Description { get; set; }
    }
}
