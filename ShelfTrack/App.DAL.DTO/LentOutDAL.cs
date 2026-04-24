using System.ComponentModel.DataAnnotations;
using Base.Interfaces;


namespace App.DAL.DTO;

public class LentOutDAL : IDomainId
{
    [MaxLength(256)]
    public string LentToPerson { get; set; } = default!;

    public Guid ItemId { get; set; }
    public ItemDAL? Item { get; set; }
    public Guid Id { get; set; }
    [MaxLength(200)]
    [Display(Name = "Description",  ResourceType = typeof(Base.Resources.Common.Commons))]
    public string? Description { get; set; }
}