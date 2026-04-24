namespace Base.DAL.Interfaces;

// ReSharper disable once InconsistentNaming
public interface IBaseUOW
{
    public Task<int> SaveChangesAsync();
    public int SaveChanges();
}