using App.BLL.DTO;
using App.BLL.Interfaces;
using App.BLL.Mappers;
using App.DAL.DTO;
using App.DAL.Interfaces;
using Base.BLL;
using Base.BLL.Interfaces;
using Base.DAL.Interfaces;

namespace App.BLL.Services;

public class ItemInSpaceService : BaseService<ItemInSpaceBLL, ItemInSpaceDAL, IItemInSpaceRepository>,IItemInSpaceService
{
    public ItemInSpaceService(IAppUOW serviceUOW) : base(serviceUOW, serviceUOW.ItemInSpaceRepository, new ItemInSpaceMapperBLL())
    {
    }
}