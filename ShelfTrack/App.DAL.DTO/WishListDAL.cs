using System.ComponentModel.DataAnnotations;
using Base.Interfaces;

namespace App.DAL.DTO;

public class WishListDAL : IDomainId
{
    [MaxLength(256)]
    public string ItemName { get; set; } = default!;

    public Guid Id { get; set; }
    [MaxLength(200)]
    [Display(Name = "Description",  ResourceType = typeof(Base.Resources.Common.Commons))]
    public string? Description { get; set; }
}