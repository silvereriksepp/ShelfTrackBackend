

using System.ComponentModel.DataAnnotations;
using Base.Interfaces;

namespace App.DAL.DTO;

public class ItemInSpaceDAL : IDomainId
{
    public Guid SpaceId { get; set; }
    public SpaceDAL? Space { get; set; }

    public Guid ItemId { get; set; }
    public ItemDAL? Item { get; set; }
    public Guid Id { get; set; }
    [MaxLength(200)]
    [Display(Name = "Description",  ResourceType = typeof(Base.Resources.Common.Commons))]
    public string? Description { get; set; }
}