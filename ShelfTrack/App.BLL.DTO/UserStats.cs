namespace App.BLL.DTO;

public class UserStats
{
    public int SpaceCount { get; set; }
    public int CategoryCount { get; set; }
    public int ItemCount { get; set; }
    public int ItemsLentOutCount { get; set; }
    public int ItemsInWishlistCount { get; set; }

    public string? SpaceWithMostItems { get; set; }
    public Guid? SpaceWithMostItemsId { get; set; }
    public int ItemCountInspaceWithMostItems { get; set; }

    public string? CategoryWithMostItems { get; set; }
    public Guid? CategoryWithMostItemsId { get; set; }
    public int ItemCountInCategoryWithMostItems { get; set; }
}