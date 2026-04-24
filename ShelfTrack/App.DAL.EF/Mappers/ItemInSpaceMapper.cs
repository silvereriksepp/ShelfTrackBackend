using App.DAL.DTO;
using App.Domain;
using Base.DAL.Interfaces;

namespace App.DAL.EF.Mappers;

public class ItemInSpaceMapper : IUOWMapper<ItemInSpaceDAL, ItemInSpace>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public ItemInSpaceDAL? Map(ItemInSpace? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new ItemInSpaceDAL
        {
            Id = domainEntity.Id,
            SpaceId = domainEntity.SpaceId,
            ItemId = domainEntity.ItemId,
            Description = domainEntity.Description,
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public ItemInSpace? Map(ItemInSpaceDAL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new ItemInSpace
        {
            Id = dalEntity.Id,
            SpaceId = dalEntity.SpaceId,
            ItemId = dalEntity.ItemId,
            Description = dalEntity.Description,
        };
        _processedEntities.Remove(dalEntity.Id);
        return res;
    }
}