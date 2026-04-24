using App.BLL.DTO;
using App.DAL.DTO;
using Base.BLL.Interfaces;

namespace App.BLL.Mappers;

public class LentOutMapperBLL : IBLLMapper<LentOutBLL, LentOutDAL>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public LentOutBLL? Map(LentOutDAL? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new LentOutBLL
        {
            Id = domainEntity.Id,
            LentToPerson = domainEntity.LentToPerson,
            ItemId = domainEntity.ItemId,
            Description = domainEntity.Description
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public LentOutDAL? Map(LentOutBLL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new LentOutDAL
        {
            Id = dalEntity.Id,
            LentToPerson = dalEntity.LentToPerson,
            ItemId = dalEntity.ItemId,
            Description = dalEntity.Description
        };
        _processedEntities.Remove(dalEntity.Id);
        return res;
    }
}