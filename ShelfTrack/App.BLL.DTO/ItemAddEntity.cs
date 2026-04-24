namespace App.BLL.DTO;

public class ItemAddEntity
{
    public Guid? SpaceId { get; set; }
    public Guid? CategoryId { get; set; }
    public ItemBLL Item { get; set; } = default!;

}