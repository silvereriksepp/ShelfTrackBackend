using App.DAL.DTO;
using App.DAL.Interfaces;
using App.Domain;
using Base.DAL.Interfaces;

namespace App.DAL.EF.Mappers;

public class ItemMapper : IUOWMapper<ItemDAL, Item>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public ItemDAL? Map(Item? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new ItemDAL
        {
            Id = domainEntity.Id,
            Name = domainEntity.Name,
            ItemInCategories = domainEntity.ItemInCategories?.Select(i => new ItemInCategoryMapper().Map(i)!).ToList(),
            ItemInSpaces = domainEntity.ItemInSpaces?.Select(i => new ItemInSpaceMapper().Map(i)!).ToList(),
            LentOuts = domainEntity.LentOuts?.Select(l => new LentOutMapper().Map(l)!).ToList(),
            Description = domainEntity.Description
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public Item? Map(ItemDAL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new Item
        {
            Id = dalEntity.Id,
            Name = dalEntity.Name,
            ItemInCategories = dalEntity.ItemInCategories?.Select(i => new ItemInCategoryMapper().Map(i)!).ToList(),
            ItemInSpaces = dalEntity.ItemInSpaces?.Select(i => new ItemInSpaceMapper().Map(i)!).ToList(),
            LentOuts = dalEntity.LentOuts?.Select(l => new LentOutMapper().Map(l)!).ToList(),
            Description = dalEntity.Description
        };
        _processedEntities.Remove(dalEntity.Id);
        return res;
    }
}