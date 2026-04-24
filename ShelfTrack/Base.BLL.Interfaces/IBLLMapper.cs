using Base.Interfaces;

namespace Base.BLL.Interfaces;

public interface IBLLMapper<TBLLEntity, TDALEntity> : IBLLMapper<TBLLEntity, TDALEntity, Guid>
    where TBLLEntity : class, IDomainId
    where TDALEntity : class, IDomainId
{
}

public interface IBLLMapper<TBLLEntity, TDALEntity, TKey>
    where TKey : IEquatable<TKey>
    where TBLLEntity : class, IDomainId<TKey>
    where TDALEntity : class, IDomainId<TKey>
{
    public TDALEntity? Map(TBLLEntity? bllEntity);
    public TBLLEntity? Map(TDALEntity? dalEntity);
}