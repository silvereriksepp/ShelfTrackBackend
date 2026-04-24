using Base.Interfaces;

namespace Base.DAL.Interfaces;

public interface IUOWMapper<TDALEntity, TDomainEntity> : IUOWMapper<TDALEntity, TDomainEntity, Guid>
    where TDomainEntity : class, IDomainId
    where TDALEntity : class, IDomainId
{
}

public interface IUOWMapper<TDALEntity, TDomainEntity, TKey>
    where TKey : IEquatable<TKey>
    where TDomainEntity : class, IDomainId<TKey>
    where TDALEntity : class, IDomainId<TKey>
{
    public TDALEntity? Map(TDomainEntity? domainEntity);
    public TDomainEntity? Map(TDALEntity? dalEntity);
}