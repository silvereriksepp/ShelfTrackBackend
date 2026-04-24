using Base.BLL.Interfaces;
using Base.DAL.Interfaces;
using Base.Interfaces;

namespace Base.BLL;

public class BaseService<TBLLEntity,TDALEntity, TDalRepository> : BaseService<TBLLEntity,TDALEntity, TDalRepository, Guid>, IBaseService<TBLLEntity>
where TDALEntity : class, IDomainId
where TBLLEntity : class, IDomainId
where TDalRepository : class, IBaseRepository<TDALEntity>
{
    public BaseService(IBaseUOW serviceUOW, TDalRepository serviceRepository, IBLLMapper<TBLLEntity, TDALEntity, Guid> bllMapper) : base(serviceUOW, serviceRepository, bllMapper)
    {
    }
}

public class BaseService<TBLLEntity, TDALEntity, TDalRepository, TKey> : IBaseService<TBLLEntity, TKey>
    where TDALEntity : class, IDomainId<TKey>
    where TBLLEntity : class, IDomainId<TKey>
    where TDalRepository : class, IBaseRepository<TDALEntity, TKey>
    where TKey : IEquatable<TKey>
{
    protected IBaseUOW ServiceUOW;
    protected TDalRepository ServiceRepository;
    protected IBLLMapper<TBLLEntity, TDALEntity, TKey> BLLMapper;


    public BaseService(IBaseUOW serviceUOW, TDalRepository serviceRepository, IBLLMapper<TBLLEntity, TDALEntity, TKey> bllMapper)
    {
        ServiceUOW = serviceUOW;
        ServiceRepository = serviceRepository;
        BLLMapper = bllMapper;
    }

    public virtual IEnumerable<TBLLEntity> All(TKey? userId = default)
    {
        var entities = ServiceRepository.All(userId);
        return entities.Select(e => BLLMapper.Map(e)!).ToList();
    }

    public virtual async Task<IEnumerable<TBLLEntity>> AllAsync(TKey? userId = default)
    {
        var entities = await ServiceRepository.AllAsync(userId);
        return entities.Select(e => BLLMapper.Map(e)!).ToList();
    }

    public virtual TBLLEntity? Find(TKey id, TKey? userId = default)
    {
        var entity = ServiceRepository.Find(id, userId);
        return BLLMapper.Map(entity);
    }

    public virtual async Task<TBLLEntity?> FindAsync(TKey id, TKey? userId = default)
    {
        var entity = await ServiceRepository.FindAsync(id, userId);
        return BLLMapper.Map(entity);
    }

    public virtual void Add(TBLLEntity entity, TKey? userId = default)
    {
        var dalEntity = BLLMapper.Map(entity);
        ServiceRepository.Add(dalEntity!, userId);
    }

    public virtual TBLLEntity? Update(TBLLEntity entity, TKey? userId = default)
    {
        var dalEntity = BLLMapper.Map(entity);
        var updatedEntity = ServiceRepository.Update(dalEntity!, userId);
        return BLLMapper.Map(updatedEntity);
    }

    public virtual async Task<TBLLEntity?> UpdateAsync(TBLLEntity entity, TKey? userId = default)
    {
        var dalEntity = BLLMapper.Map(entity);
        var updatedEntity = await ServiceRepository.UpdateAsync(dalEntity!, userId);
        return BLLMapper.Map(updatedEntity);
    }

    public virtual void Remove(TBLLEntity entity, TKey? userId = default)
    {
        Remove(entity.Id, userId);
    }

    public virtual void Remove(TKey id, TKey? userId = default)
    {
        var entity = ServiceRepository.Find(id, userId);
        if (entity != null)
        {
            ServiceRepository.Remove(entity, userId);
        }
    }

    public virtual async Task RemoveAsync(TKey id, TKey? userId = default)
    {
        var entity = await ServiceRepository.FindAsync(id, userId);
        if (entity != null)
        {
            await ServiceRepository.RemoveAsync(id, userId);
        }
    }

    public virtual bool Exists(TKey id, TKey? userId = default)
    {
        var entity = ServiceRepository.Find(id, userId);
        return entity != null;
    }

    public virtual async Task<bool> ExistsAsync(TKey id, TKey? userId = default)
    {
        var entity = await ServiceRepository.FindAsync(id, userId);
        return entity != null;
    }

    public async Task<IEnumerable<TBLLEntity>> AllAsyncWithout(TKey categoryId, TKey userId)
    {
        var entities = await ServiceRepository.AllAsyncWithout(categoryId, userId);
        return entities.Select(e => BLLMapper.Map(e)!).ToList();
    }
}