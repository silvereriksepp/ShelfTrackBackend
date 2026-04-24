using System.ComponentModel.DataAnnotations;
using App.DAL.DTO;
using Base.Interfaces;

namespace App.BLL.DTO;

public class LentOutBLL : IDomainId
{
    [MaxLength(256)]
    public string LentToPerson { get; set; } = default!;

    public Guid ItemId { get; set; }
    public ItemBLL? Item { get; set; }
    public Guid Id { get; set; }
    [MaxLength(200)]
    [Display(Name = "Description",  ResourceType = typeof(Base.Resources.Common.Commons))]
    public string? Description { get; set; }
}