using App.DAL.EF.Repositories;
using App.DAL.Interfaces;
using Base.DAL.EF;

namespace App.DAL.EF;

public class AppUOW : BaseUow<AppDbContext>, IAppUOW
{

    public AppUOW(AppDbContext uowDbContext) : base(uowDbContext)
    {
    }

    private ICategoriesRepository? _categoriesRepository;
    public ICategoriesRepository CategoriesRepository =>
        _categoriesRepository ??= new CategoriesRepository(_uowDbContext);


    private IItemsRepository? _itemsRepository;
    public IItemsRepository ItemsRepository =>
        _itemsRepository ??= new ItemRepository(_uowDbContext);


    private IItemInCategoryRepository? _itemInCategoryRepository;
    public IItemInCategoryRepository ItemInCategoryRepository =>
        _itemInCategoryRepository ??= new ItemInCategoryRepository(_uowDbContext);


    private IItemInSpaceRepository? _itemInSpaceRepository;
    public IItemInSpaceRepository ItemInSpaceRepository =>
        _itemInSpaceRepository ??= new ItemInSpaceRepository(_uowDbContext);


    private ISpaceRepository? _spacesRepository;
    public ISpaceRepository SpaceRepository =>
        _spacesRepository ??= new SpaceRepository(_uowDbContext);


    private ILentOutRepository? _lentOutRepository;

    public ILentOutRepository LentOutRepository =>
        _lentOutRepository ??= new LentOutRepository(_uowDbContext);


    private IWishListRepository? _wishListRepository;
    public IWishListRepository WishListRepository =>
       _wishListRepository ??= new WishListRepository(_uowDbContext);

    public async Task<int> GetUsersCountAsync()
    {
        return await _uowDbContext.GetUsersCountAsync();
    }
}