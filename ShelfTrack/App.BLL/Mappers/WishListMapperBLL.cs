using App.BLL.DTO;
using App.DAL.DTO;
using Base.BLL.Interfaces;

namespace App.BLL.Mappers;

public class WishListMapperBLL : IBLLMapper<WishListBLL, WishListDAL>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public WishListBLL? Map(WishListDAL? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new WishListBLL
        {
            Id = domainEntity.Id,
            ItemName = domainEntity.ItemName,
            Description = domainEntity.Description
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public WishListDAL? Map(WishListBLL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new WishListDAL
        {
            Id = dalEntity.Id,
            ItemName = dalEntity.ItemName,
            Description = dalEntity.Description
        };
        _processedEntities.Remove(dalEntity.Id);
        return res;
    }
}