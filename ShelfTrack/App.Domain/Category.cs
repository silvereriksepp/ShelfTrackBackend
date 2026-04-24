using System.ComponentModel.DataAnnotations;
using App.Domain.Identity;
using Base.Domain;
using Base.Resources.Common;

namespace App.Domain
{
    public class Category : BaseEntityUser<AppUser>

    {
        [MaxLength(128)]
        [Display(Name = "Name2", ResourceType = typeof(Commons))]
        public string Name { get; set; } = default!;

        public Guid? UpperCategoryId { get; set; }

        [Display(Name = "UpperCategory", ResourceType = typeof(App.Resources.Domain.Category))]
        public Category? UpperCategory { get; set; }

        public ICollection<Category>? SubCategories { get; set; }

        public ICollection<ItemInCategory>? ItemInCategories { get; set; }

    }
}