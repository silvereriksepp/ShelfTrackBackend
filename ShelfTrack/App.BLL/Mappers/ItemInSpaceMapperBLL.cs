using App.BLL.DTO;
using App.DAL.DTO;
using Base.BLL.Interfaces;

namespace App.BLL.Mappers;

public class ItemInSpaceMapperBLL : IBLLMapper<ItemInSpaceBLL, ItemInSpaceDAL>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public ItemInSpaceBLL? Map(ItemInSpaceDAL? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new ItemInSpaceBLL
        {
            Id = domainEntity.Id,
            SpaceId = domainEntity.SpaceId,
            ItemId = domainEntity.ItemId,
            Description = domainEntity.Description,
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public ItemInSpaceDAL? Map(ItemInSpaceBLL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new ItemInSpaceDAL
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