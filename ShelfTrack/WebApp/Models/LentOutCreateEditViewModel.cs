using App.BLL.DTO;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Models;

public class LentOutCreateEditViewModel
{
    public LentOutBLL LentOut { get; set; } = default!;

    [ValidateNever]
    public SelectList ItemSelectList { get; set; } = default!;

}