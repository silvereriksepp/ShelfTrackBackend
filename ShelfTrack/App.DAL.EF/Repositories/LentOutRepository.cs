using App.DAL.DTO;
using App.DAL.EF.Mappers;
using App.DAL.Interfaces;
using App.Domain;
using Base.DAL.EF;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class LentOutRepository : BaseRepository<LentOutDAL, LentOut>, ILentOutRepository
{
    public LentOutRepository(DbContext repositoryDbContext) : base(repositoryDbContext, new LentOutMapper())
    {
    }
}