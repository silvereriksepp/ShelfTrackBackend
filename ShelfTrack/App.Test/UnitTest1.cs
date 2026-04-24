using App.BLL.DTO;
using App.BLL.Services;
using App.DAL.DTO;
using App.DAL.EF;
using Base.Interfaces;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace App.Test;

public class UnitTest1
{
    private readonly ITestOutputHelper _testOutputHelper;

    public UnitTest1(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    private AppDbContext SetUpContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        // use random guid as db instance id
        optionsBuilder.UseInMemoryDatabase(Guid.NewGuid().ToString());

        var context = new AppDbContext(optionsBuilder.Options);
        return context;
    }

    private CategoryService SetUpService(AppDbContext context)
    {
        var uow = new AppUOW(context);
        var service = new CategoryService(uow);
        return service;
    }

    private void SaveChanges(AppDbContext context)
    {
        var addedEntries =  context.ChangeTracker.Entries()
            .Where(e => e is { Entity: IDomainMeta});
        foreach (var entry in addedEntries)
        {
            (entry.Entity as IDomainMeta)!.CreatedAt = DateTime.UtcNow;
            (entry.Entity as IDomainMeta)!.CreatedBy = "systemTest";
        }
        context.SaveChanges();
    }

    [Fact]
    public void Test_mapper_null()
    {
        //Arrange
        var mapper = new App.BLL.Mappers.CategoryMapperBLL();
        //Act
        var result = mapper.Map((CategoryDAL?)null);
        //Assert
        Assert.Null(result);
    }

    [Fact]
    public void Test_CategoryServiceAdd()
    {
        //Arrange
        // set up mock database - inmemory
        var context = SetUpContext();
        var service = SetUpService(context);
        var categoryId = Guid.NewGuid();
        var testObject = new CategoryBLL
        {
            Id = categoryId,
            Name = "TestCategory"
        };
        service.Add(testObject);

        SaveChanges(context);

        //Act
        var value1 = (testObject.Id, testObject.Name);
        var resultObject = service.All().First();
        var value2 = (resultObject.Id, resultObject.Name);
        Assert.Equal(value1, value2);
    }

    [Fact]
    public void Test_CategoryServiceUpdate()
    {
        // Arrange
        var context = SetUpContext();
        var service = SetUpService(context);
        var categoryId = Guid.NewGuid();
        var testObject = new CategoryBLL { Id = categoryId, Name = "OriginalName" };
        service.Add(testObject);
        SaveChanges(context);

        // Act
        testObject.Name = "UpdatedName";
        service.Update(testObject);
        SaveChanges(context);
    }

    [Fact]
    public void Test_CategoryServiceDelete()
    {
        // Arrange
        var context = SetUpContext();
        var service = SetUpService(context);
        var categoryId = Guid.NewGuid();
        var testObject = new CategoryBLL { Id = categoryId, Name = "ToDelete" };
        service.Add(testObject);
        SaveChanges(context);

        // Act
        service.Remove(testObject.Id);
        SaveChanges(context);
        var deleted = service.Find(categoryId);

        // Assert
        Assert.Null(deleted);
    }

    [Fact]
    public void Test_CategoryServiceAll()
    {
        // Arrange
        var context = SetUpContext();
        var service = SetUpService(context);
        service.Add(new CategoryBLL { Id = Guid.NewGuid(), Name = "Cat1" });
        service.Add(new CategoryBLL { Id = Guid.NewGuid(), Name = "Cat2" });
        SaveChanges(context);

        // Act
        var all = service.All().ToList();

        // Assert
        Assert.True(all.Count >= 2);
    }

    [Fact]
    public void Test_CategoryServiceFindById()
    {
        // Arrange
        var context = SetUpContext();
        var service = SetUpService(context);
        var categoryId = Guid.NewGuid();
        var testObject = new CategoryBLL { Id = categoryId, Name = "FindMe" };
        service.Add(testObject);
        SaveChanges(context);

        // Act
        var found = service.Find(categoryId);

        // Assert
        Assert.NotNull(found);
        Assert.Equal("FindMe", found!.Name);
    }

    [Fact]
    public void Test_CategoryMapperBLL_NestedAndCollections()
    {
        // Arrange
        var subCatId = Guid.NewGuid();
        var upperCatId = Guid.NewGuid();
        var catId = Guid.NewGuid();
        var dal = new CategoryDAL
        {
            Id = catId,
            Name = "Main",
            Description = "desc",
            UpperCategoryId = upperCatId,
            UpperCategory = new CategoryDAL { Id = upperCatId, Name = "Upper" },
            SubCategories = new List<CategoryDAL> { new CategoryDAL { Id = subCatId, Name = "Sub" } },
            ItemInCategories = new List<ItemInCategoryDAL>()
        };
        var mapper = new App.BLL.Mappers.CategoryMapperBLL();

        // Act
        var bll = mapper.Map(dal);

        // Assert
        Assert.NotNull(bll);
        Assert.Equal("Main", bll!.Name);
        Assert.Equal("Upper", bll.UpperCategory!.Name);
        Assert.Single(bll.SubCategories!);
        Assert.Equal("Sub", bll.SubCategories!.First().Name);
    }

    [Fact]
    public void Test_CategoryMapperBLL_Reverse()
    {
        // Arrange
        var subCatId = Guid.NewGuid();
        var upperCatId = Guid.NewGuid();
        var catId = Guid.NewGuid();
        var bll = new CategoryBLL
        {
            Id = catId,
            Name = "Main",
            Description = "desc",
            UpperCategoryId = upperCatId,
            UpperCategory = new CategoryBLL { Id = upperCatId, Name = "Upper" },
            SubCategories = new List<CategoryBLL> { new CategoryBLL { Id = subCatId, Name = "Sub" } },
            ItemInCategories = new List<ItemInCategoryBLL>()
        };
        var mapper = new App.BLL.Mappers.CategoryMapperBLL();

        // Act
        var dal = mapper.Map(bll);

        // Assert
        Assert.NotNull(dal);
        Assert.Equal("Main", dal!.Name);
        Assert.Equal("Upper", dal.UpperCategory!.Name);
        Assert.Single(dal.SubCategories!);
        Assert.Equal("Sub", dal.SubCategories!.First().Name);
    }

    [Fact]
    public void Test_CategoryMapperBLL_EmptyCollections()
    {
        // Arrange
        var catId = Guid.NewGuid();
        var dal = new CategoryDAL
        {
            Id = catId,
            Name = "Empty",
            SubCategories = new List<CategoryDAL>(),
            ItemInCategories = new List<ItemInCategoryDAL>()
        };
        var mapper = new App.BLL.Mappers.CategoryMapperBLL();

        // Act
        var bll = mapper.Map(dal);

        // Assert
        Assert.NotNull(bll);
        Assert.Empty(bll!.SubCategories!);
        Assert.Empty(bll.ItemInCategories!);
    }

    [Fact]
    public void Test_CategoryMapperBLL_CircularReference()
    {
        // Arrange
        var catId = Guid.NewGuid();
        var dal = new CategoryDAL { Id = catId, Name = "Self" };
        dal.UpperCategory = dal; // circular
        var mapper = new App.BLL.Mappers.CategoryMapperBLL();

        // Act
        var bll = mapper.Map(dal);

        // Assert
        Assert.NotNull(bll);
        Assert.Null(bll!.UpperCategory); // Should not infinitely recurse
    }
}
