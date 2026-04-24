using Base.DAL.Interfaces;
using Base.Domain;
using Base.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Base.DAL.EF;

public class BaseRepository<TDALEntity,TDomainEntity> : BaseRepository<TDALEntity ,TDomainEntity, Guid>, IBaseRepository<TDALEntity>
where TDomainEntity : class, IDomainId
where TDALEntity : class, IDomainId
{
    public BaseRepository(DbContext repositoryDbContext, IUOWMapper<TDALEntity, TDomainEntity> iuowMapper) : base(repositoryDbContext, iuowMapper)
    {
    }
}

public class BaseRepository<TDALEntity, TDomainEntity, TKey> : IBaseRepository<TDALEntity, TKey>
    where TDomainEntity : class, IDomainId<TKey>
    where TDALEntity : class, IDomainId<TKey>
where TKey : IEquatable<TKey>
{
    protected DbContext RepositoryDbContext;
    protected DbSet<TDomainEntity> RepositoryDbSet;
    protected IUOWMapper<TDALEntity, TDomainEntity, TKey> IuowMapper;

    public BaseRepository(DbContext repositoryDbContext, IUOWMapper<TDALEntity, TDomainEntity, TKey> iuowMapper)
    {
        IuowMapper = iuowMapper;
        RepositoryDbContext = repositoryDbContext;
        RepositoryDbSet = RepositoryDbContext.Set<TDomainEntity>();
    }

    protected virtual IQueryable<TDomainEntity> GetQuery(TKey? userId = default!)
    {
        var query = RepositoryDbSet.AsQueryable();

        if (ShouldUseUserId(userId))
        {
            query = query.Where(e => ((IDomainUserId<TKey>)e).UserId.Equals(userId));
        }

        return query;
    }

    public virtual IEnumerable<TDALEntity> All(TKey? userId = default!)
    {
        return GetQuery(userId)
            .ToList()
            .Select(e => IuowMapper.Map(e)!);
    }

    public virtual async Task<IEnumerable<TDALEntity>> AllAsync(TKey? userId = default!)
    {
        return (await GetQuery(userId)
                .ToListAsync())
            .Select(e => IuowMapper.Map(e)!);
    }

    public virtual TDALEntity? Find(TKey id, TKey? userId = default!)
    {
        var query = GetQuery(userId);
        var res = query.FirstOrDefault(e => e.Id.Equals(id));
        return IuowMapper.Map(res);
    }

    public virtual async Task<TDALEntity?> FindAsync(TKey id, TKey? userId = default!)
    {
        var query = GetQuery(userId);
        var res = await query.FirstOrDefaultAsync(e => e.Id.Equals(id));
        return IuowMapper.Map(res);
    }

    public virtual void Add(TDALEntity entity, TKey? userId = default!)
    {
        var dbEntity = IuowMapper.Map(entity);

        if (ShouldUseUserId(userId))
        {
            ((IDomainUserId<TKey>)dbEntity!).UserId = userId!;
        }

        RepositoryDbSet.Add(dbEntity!);
    }

    public virtual TDALEntity? Update(TDALEntity entity, TKey? userId = default!)
    {
        var domainEntity = IuowMapper.Map(entity)!;

        if (ShouldUseUserId(userId))
        {
            var dbEntity = RepositoryDbSet
                .AsNoTracking()
                .FirstOrDefault(e => e.Id.Equals(entity.Id));

            if (dbEntity == null || !((IDomainUserId<TKey>)dbEntity).UserId.Equals(userId)) return null;
            if (ShouldUseUserId(userId) && !((IDomainUserId<TKey>)dbEntity).UserId.Equals(userId)) return null;
        }


        return IuowMapper.Map(RepositoryDbSet.Update(domainEntity).Entity)!;
    }

    public virtual async Task<TDALEntity?> UpdateAsync(TDALEntity entity, TKey? userId = default!)
    {
        var domainEntity = IuowMapper.Map(entity)!;

        if (ShouldUseUserId(userId))
        {
            var dbEntity = await RepositoryDbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id.Equals(entity.Id));

            if (dbEntity == null || !((IDomainUserId<TKey>)dbEntity).UserId.Equals(userId)) return null;
            if (ShouldUseUserId(userId) && !((IDomainUserId<TKey>)dbEntity).UserId.Equals(userId)) return null;
        }

        return IuowMapper.Map(RepositoryDbSet.Update(domainEntity).Entity)!;
    }


    private bool ShouldUseUserId(TKey? userId = default!)
    {
        return typeof(IDomainUserId<TKey>).IsAssignableFrom(typeof(TDomainEntity)) &&
               userId != null &&
               !EqualityComparer<TKey>.Default.Equals(userId, default);
    }

    public virtual void Remove(TDALEntity entity, TKey? userId = default!)
    {
        Remove(entity.Id, userId);
    }

    public virtual void Remove(TKey id, TKey? userId)
    {
        var query = GetQuery(userId);
        query = query.Where(e => e.Id.Equals(id));
        var dbEntity = query.FirstOrDefault();
        if (dbEntity != null)
        {
            RepositoryDbSet.Remove(dbEntity);
        }
    }

    public virtual async Task RemoveAsync(TKey id, TKey? userId = default!)
    {
        var query = GetQuery(userId);
        query = query.Where(e => e.Id.Equals(id));
        var dbEntity = await query.FirstOrDefaultAsync();
        if (dbEntity != null)
        {
            RepositoryDbSet.Remove(dbEntity);
        }
    }

    public virtual bool Exists(TKey id, TKey? userId = default)
    {
        var query = GetQuery(userId);
        return query.Any(e => e.Id.Equals(id));
    }

    public virtual async Task<bool> ExistsAsync(TKey id, TKey? userId = default)
    {
        var query = GetQuery(userId);
        return await query.AnyAsync(e => e.Id.Equals(id));
    }


    public async Task<IEnumerable<TDALEntity>> AllAsyncWithout(TKey categoryId, TKey userId)
    {
        return (await GetQuery(userId).Where(c=> !c.Id.Equals(categoryId))
                .ToListAsync())
            .Select(e => IuowMapper.Map(e)!);
    }
}