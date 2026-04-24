using App.BLL.DTO;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace WebApp.Models;

public class CategoryCreateEditViewModel
{
    public CategoryBLL Category { get; set; } = default!;

    [ValidateNever]
    public SelectList CategorySelectList { get; set; } = default!;

}