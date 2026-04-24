using App.DAL.DTO;
using App.DAL.Interfaces;
using App.Domain;
using Base.DAL.Interfaces;

namespace App.DAL.EF.Mappers;

public class WishListMapper : IUOWMapper<WishListDAL, WishList>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public WishListDAL? Map(WishList? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new WishListDAL
        {
            Id = domainEntity.Id,
            ItemName = domainEntity.ItemName,
            Description = domainEntity.Description
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public WishList? Map(WishListDAL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new WishList
        {
            Id = dalEntity.Id,
            ItemName = dalEntity.ItemName,
            Description = dalEntity.Description
        };
        _processedEntities.Remove(dalEntity.Id);
        return res;
    }
}