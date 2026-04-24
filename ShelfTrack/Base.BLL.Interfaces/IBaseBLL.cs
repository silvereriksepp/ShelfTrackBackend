namespace Base.BLL.Interfaces;

public interface IBaseBLL
{
    public Task<int> SaveChangesAsync();
    public int SaveChanges();
}