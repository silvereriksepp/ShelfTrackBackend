using App.BLL.DTO;
using App.BLL.Interfaces;
using App.BLL.Services;
using App.DAL.Interfaces;
using Base.BLL;

namespace App.BLL;

public class AppBLL : BaseBLL<IAppUOW>, IAppBLL
{
    public AppBLL(IAppUOW uow) : base(uow)
    {
    }


    private ICategoryService? _categoryService;
    public ICategoryService CategoryService =>
        _categoryService ??= new CategoryService(BLLUow);

    private IItemInCategoryService? _itemInCategoryService;
    public IItemInCategoryService ItemInCategoryService =>
        _itemInCategoryService ??= new ItemInCategoryService(BLLUow);

    private IItemService? _itemService;
    public IItemService ItemService =>
        _itemService ??= new ItemService(BLLUow);

    private IItemInSpaceService? _itemInSpaceService;
    public IItemInSpaceService ItemInSpaceService =>
        _itemInSpaceService ??= new ItemInSpaceService(BLLUow);

    private ILentOutService? _lentOutService;
    public ILentOutService LentOutService =>
        _lentOutService ??= new LentOutService(BLLUow);

    private ISpaceService? _spaceService;
    public ISpaceService SpaceService =>
        _spaceService ??= new SpaceService(BLLUow);

    private IWishListService? _wishListService;
    public IWishListService WishListService =>
        _wishListService ??= new WishListService(BLLUow);

    public async Task<UserStats> GetStats(Guid userId)
    {
        var stats = new UserStats();

        var items = await ItemService.AllAsync(userId);
        stats.ItemCount = items.Count();

        var categories = await CategoryService.AllAsync(userId);
        var categoryBlls = categories.ToList();
        stats.CategoryCount = categoryBlls.Count();

        var spaces = await SpaceService.AllAsync(userId);
        var spaceBlls = spaces.ToList();
        stats.SpaceCount = spaceBlls.Count();

        var lentOuts = await LentOutService.AllAsync(userId);
        stats.ItemsLentOutCount = lentOuts.Count();

        var wishLists = await WishListService.AllAsync(userId);
        stats.ItemsInWishlistCount = wishLists.Count();

        // Find the spaceId used the most
        var itemsInSpaces = await ItemInSpaceService.AllAsync(userId);
        var mostUsedSpace = itemsInSpaces
            .GroupBy(iis => iis.SpaceId)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();
        if (mostUsedSpace != null)
        {
            stats.SpaceWithMostItemsId = mostUsedSpace.Key;
            stats.ItemCountInspaceWithMostItems = mostUsedSpace.Count();
            var space = spaceBlls.FirstOrDefault(s => s.Id == mostUsedSpace.Key);
            stats.SpaceWithMostItems = space?.Name;
        }

        // Find the spaceId used the most
                var itemsInCategories = await ItemInCategoryService.AllAsync(userId);
                var mostUsedCategory = itemsInCategories
                    .GroupBy(iis => iis.CategoryId)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault();
                if (mostUsedCategory != null)
                {
                    stats.CategoryWithMostItemsId = mostUsedCategory.Key;
                    stats.ItemCountInCategoryWithMostItems = mostUsedCategory.Count();
                    var category = categoryBlls.FirstOrDefault(s => s.Id == mostUsedCategory.Key);
                    stats.CategoryWithMostItems = category?.Name;
                }

        return stats;
    }

    public async Task<IEnumerable<ItemBLL>> GetFilteredItems(string? filter, Guid id, List<Guid>? categoryIds, List<Guid>? spaceIds)
    {
        var all = await ItemService.AllAsync(id);

        // Filter by name
        if (filter != null && filter.Trim() != ""){
            all = all.Where(i => StringContains(i.Name, filter));
        }
        // Filter by categories
        if (categoryIds != null && categoryIds.Count > 0)
        {
            var newCategoryIds = await GetAllSubCategories(categoryIds, id);
            var itemsInCategories = await ItemInCategoryService.AllAsync(id);
            var filteredItemIds = itemsInCategories
                .Where(iis => newCategoryIds!.Contains(iis.CategoryId))
                .Select(iis => iis.ItemId)
                .ToHashSet();

            all = all.Where(i => filteredItemIds.Contains(i.Id));
        }
        // Filter by Spaces
        if (spaceIds != null && spaceIds.Count > 0)
        {
            var newSpaceIds = await GetAllSubSpaces(spaceIds, id);

            var itemsInSpaces = await ItemInSpaceService.AllAsync(id);
            var filteredItemIds = itemsInSpaces
                .Where(iis => newSpaceIds!.Contains(iis.SpaceId))
                .Select(iis => iis.ItemId)
                .ToHashSet();

            all = all.Where(i => filteredItemIds.Contains(i.Id));
        }

        return all.ToList();
    }

    public async Task<List<Guid>?> GetAllSubSpaces(List<Guid>? spaces, Guid id)
    {
        if (spaces == null || !spaces.Any())
        {
            return null;
        }

        var allSpaces = await SpaceService.AllAsync(id);
        var result = new HashSet<Guid>(spaces);

        void AddSubSpaces(Guid spaceId)
        {
            var subSpaces = allSpaces
                .Where(c => c.UpperSpaceId == spaceId)
                .Select(c => c.Id);

            foreach (var subSpacesId in subSpaces)
            {
                if (result.Add(subSpacesId))
                {
                    AddSubSpaces(subSpacesId);
                }
            }
        }

        foreach (var spacesId in spaces)
        {
            AddSubSpaces(spacesId);
        }

        return result.ToList();
    }

    public async Task<List<Guid>?> GetAllSubCategories(List<Guid>? categories, Guid id)
    {
        if (categories == null || !categories.Any())
        {
            return null;
        }

        var allCategories = await CategoryService.AllAsync(id);
        var result = new HashSet<Guid>(categories);

        void AddSubCategories(Guid categoryId)
        {
            var subCategories = allCategories
                .Where(c => c.UpperCategoryId == categoryId)
                .Select(c => c.Id);

            foreach (var subCategoryId in subCategories)
            {
                if (result.Add(subCategoryId))
                {
                    AddSubCategories(subCategoryId);
                }
            }
        }

        foreach (var categoryId in categories)
        {
            AddSubCategories(categoryId);
        }

        return result.ToList();
    }


    public void AddSpaceAndCatToItem(Guid id, ItemAddEntity entity)
    {
        if (entity.CategoryId != null && entity.CategoryId != Guid.Empty)
        {
            var iic = new ItemInCategoryBLL
            {
                Id = Guid.NewGuid(),
                CategoryId = entity.CategoryId.Value,
                ItemId = entity.Item.Id
            };
            ItemInCategoryService.Add(iic, id);
        }

        if (entity.SpaceId != null && entity.SpaceId != Guid.Empty)
        {
            var iis = new ItemInSpaceBLL
            {
                Id = Guid.NewGuid(),
                SpaceId = entity.SpaceId.Value,
                ItemId = entity.Item.Id
            };
            ItemInSpaceService.Add(iis, id);
        }
    }


    public async Task<IEnumerable<CategoryBLL>> GetCategorySelectionAsync(Guid userId, Guid? categoryId = null)
    {
        var selection = await CategoryService.AllAsync(userId);
        if (categoryId == null || categoryId.Value == Guid.Empty)
        {
            selection = selection.Where(i => i.UpperCategoryId == null);
        }
        else
        {
            selection = selection.Where(i => i.UpperCategoryId == categoryId.Value);
        }
        return selection.ToList();
    }

    public async Task<IEnumerable<SpaceBLL>> GetSpaceSelectionAsync(Guid userId, Guid? spaceId = null)
        {
            var selection = await SpaceService.AllAsync(userId);
            if (spaceId == null || spaceId.Value == Guid.Empty)
            {
                selection = selection.Where(i => i.UpperSpaceId == null);
            }
            else
            {
                selection = selection.Where(i => i.UpperSpaceId == spaceId.Value);
            }
            return selection.ToList();
        }


    public static bool StringContains(string source, string toCheck, bool ignoreCase = true)
    {
        if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(toCheck))
        {
            return false;
        }

        return source.IndexOf(toCheck, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) >= 0;
    }

    public async Task<int> GetUsersCountAsync()
    {
        return await BLLUow.GetUsersCountAsync();
    }

}

