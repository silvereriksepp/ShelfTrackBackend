using App.BLL.DTO;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Models;

public class SpaceCreateEditViewModel
{
    public SpaceBLL Space { get; set; } = default!;

    [ValidateNever]
    public SelectList SpaceSelectList { get; set; } = default!;

}