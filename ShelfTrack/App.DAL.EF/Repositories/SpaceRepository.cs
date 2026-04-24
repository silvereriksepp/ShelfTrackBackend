using App.DAL.DTO;
using App.DAL.EF.Mappers;
using App.DAL.Interfaces;
using App.Domain;
using Base.DAL.EF;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class SpaceRepository : BaseRepository<SpaceDAL, Space>, ISpaceRepository
{
    public SpaceRepository(DbContext repositoryDbContext) : base(repositoryDbContext, new SpaceMapper())
    {
    }
}