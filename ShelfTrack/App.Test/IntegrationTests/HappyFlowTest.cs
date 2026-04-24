using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using App.BLL.DTO;
using App.DAL.DTO;
using App.DTO;
using App.DTO.Identity;
using App.Resources.Domain;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Xunit.Abstractions;

namespace App.Test.IntegrationTests;

// Replace 'WebApp.Startup' with your actual Startup class if different
public class HappyFlowTest : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory<Program> _factory;
    private readonly ITestOutputHelper _testOutputHelper;


    public HappyFlowTest(CustomWebApplicationFactory<Program> factory, ITestOutputHelper testOutputHelper)
    {
        _client = factory.CreateClient();
        _factory = factory;
        _testOutputHelper = testOutputHelper;
    }

    [Fact]
    public async Task HappyFlow()
    {
        //register new account
        var registrationForm = new RegisterInfo()
        {
            Email = "test@testing.com",
            Password = "TestPassword1!"
        };
        
        var registerResponse = await _client.PostAsJsonAsync("/api/v1/account/register", registrationForm);
        registerResponse.EnsureSuccessStatusCode();
        
        //log in
        var loginResponse = await _client.PostAsJsonAsync("/api/v1/account/login", registrationForm);
        loginResponse.EnsureSuccessStatusCode();
        var loginData = await loginResponse.Content.ReadFromJsonAsync<JWTResponse>();
        Assert.NotNull(loginData);
        
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginData.JWT);
        

        var itemId = Guid.NewGuid();
        var spaceId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        
        //Add items
        var itemData = new ItemAddEntity()
        {
            SpaceId = null,
            CategoryId = null,
            Item = new ItemBLL()
            {
                Id = itemId,
                Name = "Happy Flow Test",
                Description = "Happy Flow Description",
            }
        };
        
        var addItemResponse = await _client.PostAsJsonAsync("/api/v1/items", itemData);
        addItemResponse.EnsureSuccessStatusCode();
        
        //get items
        var getItemResponse = await _client.GetAsync("/api/v1/items");
        getItemResponse.EnsureSuccessStatusCode();
        
        var getItemResponseData = await getItemResponse.Content.ReadFromJsonAsync<IList<ItemBLL>>();
        var itemCount = getItemResponseData!.Count;
        Assert.Equal(1, itemCount);
        
        //Create category
        var categoryData = new CategoryBLL()
        {
            Id = categoryId,
            Name = "HappyFlowTestCategory",
            Description = "HappyFlowTestCategoryDescription"
        };
        
        var addCategoryResponse = await _client.PostAsJsonAsync("/api/v1/categories", categoryData);
        addCategoryResponse.EnsureSuccessStatusCode();

        //Create Space
        var spaceData = new SpaceBLL()
        {
            Id = spaceId,
            Name = "HappyFlowTestSpace",
            Description = "HappyFlowTestSpaceDescription"
        };
        
        var addSpaceResponse = await _client.PostAsJsonAsync("/api/v1/spaces", spaceData);
        addSpaceResponse.EnsureSuccessStatusCode();
        
        //Get Category
        var getCategoryResponse = await _client.GetAsync("/api/v1/categories");
        getCategoryResponse.EnsureSuccessStatusCode();
        
        //Get Space
        var getSpaceResponse = await _client.GetAsync("/api/v1/spaces");
        getSpaceResponse.EnsureSuccessStatusCode();
        
        
        //Get item by id
        var getItemByIdResponse = await _client.GetAsync("/api/v1/items/" + itemId);
        getItemByIdResponse.EnsureSuccessStatusCode();
        
        
        //Put item in category
        var itemInCategoryData = new ItemInCategoryBLL() 
        {   
            CategoryId = categoryId,
            ItemId = itemId, 
        };
        
        var addItemInCategoryResponse = await _client.PostAsJsonAsync("/api/v1/ItemInCategories", itemInCategoryData);
        addItemInCategoryResponse.EnsureSuccessStatusCode();
        
        //Put item in space
        var itemInSpaceData = new ItemInSpaceBLL() { ItemId = itemId, SpaceId = spaceId };
        
        var addItemInSpaceResponse = await _client.PostAsJsonAsync("/api/v1/ItemInSpace", itemInSpaceData);
        addItemInSpaceResponse.EnsureSuccessStatusCode();
        
        //get space by id
        var getSpaceByIdResponse = await _client.GetAsync("/api/v1/spaces/" + spaceId);
        getSpaceByIdResponse.EnsureSuccessStatusCode();
        
        //get category by id
        var getCategoryByIdResponse = await _client.GetAsync("/api/v1/categories/" + categoryId);
        getCategoryByIdResponse.EnsureSuccessStatusCode();
        
        //Edit item
        var itemUpdateData = new ItemAddEntity()
        {
            SpaceId = null,
            CategoryId = null,
            Item = new ItemBLL()
            {
                Id = itemId,
                Name = "Happy Flow Test Update Item",
                Description = "Happy Flow Description Update",
            }
        };
        
        var updateItemResponse = await _client.PutAsJsonAsync("/api/v1/items/" + itemId, itemUpdateData);
        updateItemResponse.EnsureSuccessStatusCode();
        
        //delete item
        var deleteItemResponse = await _client.DeleteAsync($"/api/v1/items/{itemId}");
        deleteItemResponse.EnsureSuccessStatusCode();
        
        //get items again
        var getItemsAgainResponse = await _client.GetAsync("/api/v1/items");
        getItemsAgainResponse.EnsureSuccessStatusCode();
        
        var getItemsAgainResponseData = await getItemsAgainResponse.Content.ReadFromJsonAsync<IList<ItemBLL>>();
        var itemCount2 = getItemsAgainResponseData!.Count;
        
        Assert.Equal(0, itemCount2);
        
        //logout
        var logoutData = new JWTResponse()
        {
            RefreshToken = loginData.RefreshToken,
        };
        
        var getLogoutResponse = await _client.PostAsJsonAsync("api/v1/account/logout", logoutData);
        getLogoutResponse.EnsureSuccessStatusCode();
    }
    
}

