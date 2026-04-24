using App.BLL.DTO;
using Base.BLL.Interfaces;

namespace App.BLL.Interfaces;


public interface IAppBLL : IBaseBLL
{
    ICategoryService CategoryService { get; }
    IItemInCategoryService ItemInCategoryService { get; }
    IItemService ItemService { get; }
    IItemInSpaceService ItemInSpaceService { get; }
    ILentOutService LentOutService { get; }
    ISpaceService SpaceService { get; }
    IWishListService WishListService { get; }

    public Task<UserStats> GetStats(Guid userId);
    public Task<IEnumerable<ItemBLL>> GetFilteredItems(string? filter, Guid id, List<Guid>? categoryIds,
        List<Guid>? spaceIds);

    public void AddSpaceAndCatToItem(Guid id, ItemAddEntity entity);
    public Task<IEnumerable<CategoryBLL>> GetCategorySelectionAsync(Guid userId, Guid? categoryId = null);
    public Task<IEnumerable<SpaceBLL>> GetSpaceSelectionAsync(Guid userId, Guid? spaceId = null);
    public Task<int> GetUsersCountAsync();

}