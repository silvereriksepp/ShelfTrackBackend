using App.DAL.DTO;
using App.DAL.Interfaces;
using App.Domain;
using Base.DAL.Interfaces;

namespace App.DAL.EF.Mappers;

public class SpaceMapper : IUOWMapper<SpaceDAL, Space>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public SpaceDAL? Map(Space? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new SpaceDAL
        {
            Id = domainEntity.Id,
            Name = domainEntity.Name,
            UpperSpaceId = domainEntity.UpperSpaceId,
            UpperSpace = domainEntity.UpperSpace != null ? Map(domainEntity.UpperSpace) : null,
            SubSpaces = domainEntity.SubSpaces?.Select(s => Map(s)!).ToList(),
            ItemInSpaces = domainEntity.ItemInSpaces?.Select(i => new ItemInSpaceMapper().Map(i)!).ToList(),
            Description = domainEntity.Description
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public Space? Map(SpaceDAL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new Space
        {
            Id = dalEntity.Id,
            Name = dalEntity.Name,
            UpperSpaceId = dalEntity.UpperSpaceId,
            UpperSpace = dalEntity.UpperSpace != null ? Map(dalEntity.UpperSpace) : null,
            SubSpaces = dalEntity.SubSpaces?.Select(s => Map(s)!).ToList(),
            ItemInSpaces = dalEntity.ItemInSpaces?.Select(i => new ItemInSpaceMapper().Map(i)!).ToList(),
            Description = dalEntity.Description
        };
        _processedEntities.Remove(dalEntity.Id);
        return res;
    }
}