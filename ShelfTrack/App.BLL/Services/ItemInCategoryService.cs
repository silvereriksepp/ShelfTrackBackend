using App.BLL.DTO;
using App.BLL.Interfaces;
using App.BLL.Mappers;
using App.DAL.DTO;
using App.DAL.Interfaces;
using Base.BLL;
using Base.BLL.Interfaces;
using Base.DAL.Interfaces;

namespace App.BLL.Services;

public class ItemInCategoryService : BaseService<ItemInCategoryBLL, ItemInCategoryDAL, IItemInCategoryRepository>, IItemInCategoryService
{
    public ItemInCategoryService(IAppUOW serviceUOW) : base(serviceUOW, serviceUOW.ItemInCategoryRepository, new ItemInCategoryMapperBLL())
    {
    }
}