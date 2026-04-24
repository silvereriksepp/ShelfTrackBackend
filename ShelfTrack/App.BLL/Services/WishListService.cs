using App.BLL.DTO;
using App.BLL.Interfaces;
using App.BLL.Mappers;
using App.DAL.DTO;
using App.DAL.Interfaces;
using Base.BLL;
using Base.BLL.Interfaces;
using Base.DAL.Interfaces;

namespace App.BLL.Services;

public class WishListService : BaseService<WishListBLL, WishListDAL, IWishListRepository>, IWishListService
{
    public WishListService(IAppUOW serviceUOW) : base(serviceUOW, serviceUOW.WishListRepository, new WishListMapperBLL())
    {
    }
}