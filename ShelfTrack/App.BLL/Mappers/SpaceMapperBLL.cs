using App.BLL.DTO;
using App.DAL.DTO;
using Base.BLL.Interfaces;

namespace App.BLL.Mappers;

public class SpaceMapperBLL : IBLLMapper<SpaceBLL, SpaceDAL>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public SpaceBLL? Map(SpaceDAL? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var res = new SpaceBLL
        {
            Id = domainEntity.Id,
            Name = domainEntity.Name,
            UpperSpaceId = domainEntity.UpperSpaceId,
            UpperSpace = domainEntity.UpperSpace != null ? Map(domainEntity.UpperSpace) : null,
            SubSpaces = domainEntity.SubSpaces?.Select(s => Map(s)!).ToList(),
            ItemInSpaces = domainEntity.ItemInSpaces?.Select(i => new ItemInSpaceMapperBLL().Map(i)!).ToList(),
            Description = domainEntity.Description
        };
        _processedEntities.Remove(domainEntity.Id);
        return res;
    }

    public SpaceDAL? Map(SpaceBLL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var res = new SpaceDAL
        {
            Id = dalEntity.Id,
            Name = dalEntity.Name,
            UpperSpaceId = dalEntity.UpperSpaceId,
            UpperSpace = dalEntity.UpperSpace != null ? Map(dalEntity.UpperSpace) : null,
            SubSpaces = dalEntity.SubSpaces?.Select(s => Map(s)!).ToList(),
            ItemInSpaces = dalEntity.ItemInSpaces?.Select(i => new ItemInSpaceMapperBLL().Map(i)!).ToList(),
            Description = dalEntity.Description
        };
        _processedEntities.Remove(dalEntity.Id);
        return res;
    }
}