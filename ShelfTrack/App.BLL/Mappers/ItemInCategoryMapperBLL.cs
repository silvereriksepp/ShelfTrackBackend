using App.BLL.DTO;
using App.DAL.DTO;
using Base.BLL.Interfaces;

namespace App.BLL.Mappers;

public class ItemInCategoryMapperBLL : IBLLMapper<ItemInCategoryBLL, ItemInCategoryDAL>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public ItemInCategoryBLL? Map(ItemInCategoryDAL? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new ItemInCategoryBLL
        {
            Id = domainEntity.Id,
            CategoryId = domainEntity.CategoryId,
            ItemId = domainEntity.ItemId,
            Description = domainEntity.Description,
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public ItemInCategoryDAL? Map(ItemInCategoryBLL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new ItemInCategoryDAL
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