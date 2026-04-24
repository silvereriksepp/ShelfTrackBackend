using App.BLL.DTO;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Models;

public class ItemInCategoriesCreateEditViewModel
{
    [ValidateNever]
    public SelectList CategorySelectList { get; set; } = default!;

    [ValidateNever]
    public SelectList ItemSelectList { get; set; } = default!;

    public ItemInCategoryBLL ItemInCategory { get; set; } = default!;
}
