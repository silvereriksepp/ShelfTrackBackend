using Base.DAL.Interfaces;

namespace App.DAL.Interfaces;

// ReSharper disable once InconsistentNaming
public interface IAppUOW : IBaseUOW
{
    ICategoriesRepository CategoriesRepository { get; }
    IItemsRepository ItemsRepository { get; }
    IItemInCategoryRepository ItemInCategoryRepository { get; }
    IItemInSpaceRepository ItemInSpaceRepository { get; }
    IWishListRepository WishListRepository { get; }
    ISpaceRepository SpaceRepository { get; }
    ILentOutRepository LentOutRepository { get; }
    public Task<int> GetUsersCountAsync();
}