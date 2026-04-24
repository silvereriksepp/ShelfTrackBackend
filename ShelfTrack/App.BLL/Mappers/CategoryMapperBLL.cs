using App.BLL.DTO;
using App.DAL.DTO;
using App.DAL.EF.Mappers;
using App.Domain;
using Base.BLL.Interfaces;

namespace App.BLL.Mappers;

public class CategoryMapperBLL : IBLLMapper<CategoryBLL, CategoryDAL>
{
    private readonly HashSet<Guid> _processedEntities = new();

    public CategoryBLL? Map(CategoryDAL? domainEntity)
    {
        if (domainEntity == null) return null;

        if (_processedEntities.Contains(domainEntity.Id))
            return null;

        _processedEntities.Add(domainEntity.Id);

        var result = new CategoryBLL
        {
            Id = domainEntity.Id,
            Name = domainEntity.Name,
            UpperCategoryId = domainEntity.UpperCategoryId,
            UpperCategory = domainEntity.UpperCategory != null && !_processedEntities.Contains(domainEntity.UpperCategory.Id)
                ? Map(domainEntity.UpperCategory)
                : null,
            SubCategories = domainEntity.SubCategories?.Where(s => !_processedEntities.Contains(s.Id))
                .Select(s => Map(s)!).ToList(),
            ItemInCategories = domainEntity.ItemInCategories?.Select(i => new ItemInCategoryMapperBLL().Map(i)!).ToList(),
            Description = domainEntity.Description
        };

        _processedEntities.Remove(domainEntity.Id);
        return result;
    }

    public CategoryDAL? Map(CategoryBLL? dalEntity)
    {
        if (dalEntity == null) return null;

        if (_processedEntities.Contains(dalEntity.Id))
            return null;

        _processedEntities.Add(dalEntity.Id);

        var result = new CategoryDAL
        {
            Id = dalEntity.Id,
            Name = dalEntity.Name,
            UpperCategoryId = dalEntity.UpperCategoryId,
            UpperCategory = dalEntity.UpperCategory != null && !_processedEntities.Contains(dalEntity.UpperCategory.Id)
                ? Map(dalEntity.UpperCategory)
                : null,
            SubCategories = dalEntity.SubCategories?.Where(s => !_processedEntities.Contains(s.Id))
                .Select(s => Map(s)!).ToList(),
            ItemInCategories = dalEntity.ItemInCategories?.Select(i => new ItemInCategoryMapperBLL().Map(i)!).ToList(),
            Description = dalEntity.Description
        };

        _processedEntities.Remove(dalEntity.Id);
        return result;
    }
}