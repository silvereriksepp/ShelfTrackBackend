using App.BLL.DTO;
using App.BLL.Interfaces;
using App.BLL.Mappers;
using App.DAL.DTO;
using App.DAL.EF.Repositories;
using App.DAL.Interfaces;
using Base.BLL;


namespace App.BLL.Services;

public class CategoryService : BaseService<CategoryBLL, CategoryDAL, ICategoriesRepository>, ICategoryService
{
    public CategoryService(IAppUOW serviceUOW) : base(serviceUOW, serviceUOW.CategoriesRepository , new CategoryMapperBLL())
    {
    }


}