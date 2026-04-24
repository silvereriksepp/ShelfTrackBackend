using App.DAL.DTO;
using App.DAL.Interfaces;
using App.Domain;
using Base.DAL.Interfaces;

namespace App.DAL.EF.Mappers;

public class LentOutMapper : IUOWMapper<LentOutDAL, LentOut>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public LentOutDAL? Map(LentOut? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new LentOutDAL
        {
            Id = domainEntity.Id,
            LentToPerson = domainEntity.LentToPerson,
            ItemId = domainEntity.ItemId,
            Description = domainEntity.Description
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public LentOut? Map(LentOutDAL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new LentOut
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