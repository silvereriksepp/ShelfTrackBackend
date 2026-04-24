using Base.BLL.Interfaces;
using Base.DAL.Interfaces;

namespace Base.BLL;

public class BaseBLL<TUow> : IBaseBLL
where TUow : IBaseUOW
{
    protected TUow BLLUow;

    public BaseBLL(TUow uow)
    {
        BLLUow = uow;
    }

    public async Task<int> SaveChangesAsync()
    {
       return await BLLUow.SaveChangesAsync();
    }
    public int SaveChanges()
    {
        return BLLUow.SaveChanges();
    }
}