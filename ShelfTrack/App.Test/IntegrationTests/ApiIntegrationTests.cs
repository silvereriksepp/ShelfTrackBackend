using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using App.DTO;
using App.DTO.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Xunit.Abstractions;

namespace App.Test.IntegrationTests;

// Replace 'WebApp.Startup' with your actual Startup class if different
public class ApiIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory<Program> _factory;
    private readonly ITestOutputHelper _testOutputHelper;


    public ApiIntegrationTests(CustomWebApplicationFactory<Program> factory, ITestOutputHelper testOutputHelper)
    {
        _client = factory.CreateClient();
        _factory = factory;
        _testOutputHelper = testOutputHelper;
    }

    [Fact]
    public async Task Get_HomePage_ReturnsSuccess()
    {
        // Replace "/" with your actual API endpoint
        var response = await _client.GetAsync("/");
        response.EnsureSuccessStatusCode();
    }

     [Fact]
    public async Task Register_New_User()
    {
        // Arrange
        var registrationData = new RegisterInfo()
        {
            Email = "test@test.ee",
            Password = "Password.123"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/account/register", registrationData);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseData = await response.Content.ReadFromJsonAsync<JWTResponse>();
        Assert.NotNull(responseData);
        Assert.True(responseData.JWT.Length > 128);
        Assert.True(responseData.RefreshToken.Length == Guid.NewGuid().ToString().Length);
    }


    [Fact]
    public async Task Login_Existing_User()
    {
        // Arrange
        var loginData = new LoginInfo()
        {
            Email = "user@taltech.ee",
            Password = "Foo.Bar.2"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/account/login", loginData);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseData = await response.Content.ReadFromJsonAsync<JWTResponse>();
        Assert.NotNull(responseData);
        Assert.True(responseData.JWT.Length > 128);
        Assert.True(responseData.RefreshToken.Length == Guid.NewGuid().ToString().Length);
    }

    [Fact]
    public async Task Login_Existing_User_Check_Rights()
    {
        // Arrange
        var loginData = new LoginInfo()
        {
            Email = "user@taltech.ee",
            Password = "Foo.Bar.2"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/account/login", loginData);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseData = await response.Content.ReadFromJsonAsync<JWTResponse>();
        Assert.NotNull(responseData);
        Assert.True(responseData.JWT.Length > 128);
        Assert.True(responseData.RefreshToken.Length == Guid.NewGuid().ToString().Length);


        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", responseData.JWT);

        var getResponse = await _client.GetAsync("/api/v1/items");
        getResponse.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task No_Bearer_Header_Unauthorized()
    {
        var getResponse = await _client.GetAsync("/api/v1/items");
        Assert.Equal(HttpStatusCode.Unauthorized, getResponse.StatusCode);
    }

    [Fact]
    public async Task JWT_Custom_Expiration()
    {
        // Arrange
        var loginData = new LoginInfo()
        {
            Email = "user@taltech.ee",
            Password = "Foo.Bar.2"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/account/login?jwtExpiresInSeconds=1", loginData);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseData = await response.Content.ReadFromJsonAsync<JWTResponse>();
        Assert.NotNull(responseData);
        Assert.True(responseData.JWT.Length > 128);
        Assert.True(responseData.RefreshToken.Length == Guid.NewGuid().ToString().Length);


        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", responseData.JWT);

        var getResponse = await _client.GetAsync("/api/v1/items");
        getResponse.EnsureSuccessStatusCode();


        // Wait for JWT to expire
        await Task.Delay(1500);
        var getResponseAuthExpired = await _client.GetAsync("/api/v1/items");

        Assert.Equal(HttpStatusCode.Unauthorized, getResponseAuthExpired.StatusCode);
    }


    [Fact]
    public async Task JWT_Refresh()
    {
        // Arrange
        var loginData = new LoginInfo()
        {
            Email = "user@taltech.ee",
            Password = "Foo.Bar.2"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/account/login?jwtExpiresInSeconds=1", loginData);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseData = await response.Content.ReadFromJsonAsync<JWTResponse>();
        Assert.NotNull(responseData);
        Assert.True(responseData.JWT.Length > 128);
        Assert.True(responseData.RefreshToken.Length == Guid.NewGuid().ToString().Length);



        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", responseData.JWT);

        var getResponse = await _client.GetAsync("/api/v1/items");
        getResponse.EnsureSuccessStatusCode();

        // Wait for JWT to expire
        await Task.Delay(1500);

        var getResponseAuthExpired = await _client.GetAsync("/api/v1/items");


        Assert.Equal(HttpStatusCode.Unauthorized, getResponseAuthExpired.StatusCode);
        // Refresh JWT
        var refreshResponse = await _client.PostAsJsonAsync("/api/v1/account/RefreshTokenData", new JWTResponse()
        {
            JWT = responseData.JWT,
            RefreshToken = responseData.RefreshToken
        });

        JWTResponse? refreshedResponseData = null;
        if (refreshResponse.IsSuccessStatusCode)
        {
            refreshedResponseData = await refreshResponse.Content.ReadFromJsonAsync<JWTResponse>();
            Assert.NotNull(refreshedResponseData);
        }
        else
        {
            var errorContent = await refreshResponse.Content.ReadAsStringAsync();
            throw new Exception($"Refresh token failed: {refreshResponse.StatusCode}, Content: {errorContent}");
        }

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", refreshedResponseData.JWT);

        var getResponse2 = await _client.GetAsync("/api/v1/items");
        getResponse2.EnsureSuccessStatusCode();
    }

}

