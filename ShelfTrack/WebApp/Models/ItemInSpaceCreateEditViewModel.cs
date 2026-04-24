using App.BLL.DTO;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Models;

public class ItemInSpaceCreateEditViewModel
{
    [ValidateNever]
    public SelectList SpaceSelectList { get; set; } = default!;

    [ValidateNever]
    public SelectList ItemSelectList { get; set; } = default!;

    public ItemInSpaceBLL ItemInSpace { get; set; } = default!;

}