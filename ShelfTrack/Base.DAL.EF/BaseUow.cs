using Base.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Base.DAL.EF;

// ReSharper disable once InconsistentNaming
public class BaseUow<TDbContext> : IBaseUOW
where TDbContext : DbContext
{
    // ReSharper disable once InconsistentNaming
    protected readonly TDbContext _uowDbContext;

    public BaseUow(TDbContext uowDbContext)
    {
        _uowDbContext = uowDbContext;
    }

    public Task<int> SaveChangesAsync()
    {
        return _uowDbContext.SaveChangesAsync();
    }

    public int SaveChanges()
    {
        return _uowDbContext.SaveChanges();
    }
}