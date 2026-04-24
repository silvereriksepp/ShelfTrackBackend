using App.DAL.DTO;
using App.DAL.EF.Mappers;
using App.DAL.Interfaces;
using App.Domain;
using Base.DAL.EF;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;
public class ItemInSpaceRepository: BaseRepository<ItemInSpaceDAL, ItemInSpace>, IItemInSpaceRepository
{
    public ItemInSpaceRepository(DbContext repositoryDbContext) : base(repositoryDbContext, new ItemInSpaceMapper())
    {
    }
}