using App.DAL.DTO;
using App.DAL.Interfaces;
using App.Domain;
using Base.DAL.Interfaces;

namespace App.DAL.EF.Mappers;

public class ItemInCategoryMapper : IUOWMapper<ItemInCategoryDAL, ItemInCategory>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public ItemInCategoryDAL? Map(ItemInCategory? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new ItemInCategoryDAL
        {
            Id = domainEntity.Id,
            CategoryId = domainEntity.CategoryId,
            ItemId = domainEntity.ItemId,
            Description = domainEntity.Description,

        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public ItemInCategory? Map(ItemInCategoryDAL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new ItemInCategory
        {
            Id = dalEntity.Id,
            CategoryId = dalEntity.CategoryId,
            ItemId = dalEntity.ItemId,
            Description = dalEntity.Description,
        };
        _processedEntities.Remove(dalEntity.Id);
        return res;
    }
}