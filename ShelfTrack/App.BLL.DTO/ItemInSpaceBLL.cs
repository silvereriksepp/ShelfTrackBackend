using System.ComponentModel.DataAnnotations;
using App.DAL.DTO;
using Base.Interfaces;

namespace App.BLL.DTO;

public class ItemInSpaceBLL : IDomainId
{
    public Guid SpaceId { get; set; }
    public SpaceBLL? Space { get; set; }

    public Guid ItemId { get; set; }
    public ItemBLL? Item { get; set; }
    public Guid Id { get; set; }
    [MaxLength(200)]
    [Display(Name = "Description",  ResourceType = typeof(Base.Resources.Common.Commons))]
    public string? Description { get; set; }
}