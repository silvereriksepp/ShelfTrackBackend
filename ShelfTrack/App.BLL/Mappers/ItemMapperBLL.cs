using App.BLL.DTO;
using App.DAL.DTO;
using Base.BLL.Interfaces;

namespace App.BLL.Mappers;

public class ItemMapperBLL : IBLLMapper<ItemBLL, ItemDAL>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public ItemBLL? Map(ItemDAL? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new ItemBLL
        {
            Id = domainEntity.Id,
            Name = domainEntity.Name,
            ItemInCategories = domainEntity.ItemInCategories?.Select(i => new ItemInCategoryMapperBLL().Map(i)!).ToList(),
            ItemInSpaces = domainEntity.ItemInSpaces?.Select(i => new ItemInSpaceMapperBLL().Map(i)!).ToList(),
            LentOuts = domainEntity.LentOuts?.Select(l => new LentOutMapperBLL().Map(l)!).ToList(),
            Description = domainEntity.Description
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public ItemDAL? Map(ItemBLL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new ItemDAL
        {
            Id = dalEntity.Id,
            Name = dalEntity.Name,
            ItemInCategories = dalEntity.ItemInCategories?.Select(i => new ItemInCategoryMapperBLL().Map(i)!).ToList(),
            ItemInSpaces = dalEntity.ItemInSpaces?.Select(i => new ItemInSpaceMapperBLL().Map(i)!).ToList(),
            LentOuts = dalEntity.LentOuts?.Select(l => new LentOutMapperBLL().Map(l)!).ToList(),
            Description = dalEntity.Description
        };
        _processedEntities.Remove(dalEntity.Id);
        return res;
    }
}