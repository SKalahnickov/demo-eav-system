using Demo.EAV.System.BLL.Services;
using Demo.EAV.System.Tests.Extensions;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Demo.EAV.System.Tests;

/// <summary>
/// Integration tests for EAV system with mock repositories
/// </summary>
[TestClass]
public class AdditionalDataServiceIntegrationTests
{
    private ServiceProvider _serviceProvider;
    private AdditionalDataService _service;

    [TestInitialize]
    public void Setup()
    {
        var services = new ServiceCollection();
        
        // Add logging
        services.AddLogging(builder => builder.AddConsole());
        
        // Add mock repositories
        services.AddMockRepositories();
        
        // Add business service
        services.AddScoped<AdditionalDataService>();
        
        _serviceProvider = services.BuildServiceProvider();
        _service = _serviceProvider.GetRequiredService<AdditionalDataService>();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _serviceProvider?.Dispose();
    }

    [TestMethod]
    public async Task SaveUserData_Should_CreateNewVersion()
    {
        // Arrange
        const long userId = 1001;
        var userData = new Dictionary<string, object>
        {
            ["Name"] = "John Doe",
            ["Age"] = 30L,
            ["Salary"] = 75000.50m,
            ["HireDate"] = new DateTime(2023, 1, 15)
        };

        // Act
        var result = await _service.SaveUserDataAsync(userId, userData);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be(userId);
        result.VersionId.Should().Be(1);
        result.Data.Should().HaveCount(4);
        result.Data["Name"].Should().Be("John Doe");
        result.Data["Age"].Should().Be(30L);
        result.Data["Salary"].Should().Be(75000.50m);
        result.Data["HireDate"].Should().Be(new DateTime(2023, 1, 15));
    }

    [TestMethod]
    public async Task GetUserData_Should_ReturnLatestVersion_WhenVersionNotSpecified()
    {
        // Arrange
        const long userId = 1002;
        var userData1 = new Dictionary<string, object> { ["Name"] = "Jane" };
        var userData2 = new Dictionary<string, object> { ["Name"] = "Jane Smith" };

        await _service.SaveUserDataAsync(userId, userData1);
        await _service.SaveUserDataAsync(userId, userData2);

        // Act
        var result = await _service.GetUserDataAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result.VersionId.Should().Be(2);
        result.Data["Name"].Should().Be("Jane Smith");
    }

    [TestMethod]
    public async Task MergeUserData_Should_CombineWithExistingData()
    {
        // Arrange
        const long userId = 1003;
        var initialData = new Dictionary<string, object>
        {
            ["Name"] = "Bob Wilson",
            ["Email"] = "bob@company.com"
        };

        var newData = new Dictionary<string, object>
        {
            ["Email"] = "bob.wilson@company.com", // Update
            ["Phone"] = "123-456-7890" // Add new
        };

        await _service.SaveUserDataAsync(userId, initialData);

        // Act
        var result = await _service.MergeUserDataAsync(userId, newData);

        // Assert
        result.Should().NotBeNull();
        result.Data.Should().HaveCount(3);
        result.Data["Name"].Should().Be("Bob Wilson"); // Preserved
        result.Data["Email"].Should().Be("bob.wilson@company.com"); // Updated
        result.Data["Phone"].Should().Be("123-456-7890"); // Added
    }

    [TestMethod]
    public async Task GetUserVersions_Should_ReturnAllVersions()
    {
        // Arrange
        const long userId = 1004;
        await _service.SaveUserDataAsync(userId, new Dictionary<string, object> { ["Name"] = "Alice" });
        await _service.SaveUserDataAsync(userId, new Dictionary<string, object> { ["Name"] = "Alice Johnson" });
        await _service.SaveUserDataAsync(userId, new Dictionary<string, object> { ["Name"] = "Alice Johnson", ["Age"] = 25L });

        // Act
        var versions = await _service.GetUserVersionsAsync(userId);

        // Assert
        versions.Should().HaveCount(3);
        versions.Select(v => v.VersionId).Should().BeEquivalentTo(new[] { 1L, 2L, 3L });
    }

    [TestMethod]
    public async Task DeleteUserField_Should_MarkFieldAsDeleted()
    {
        // Arrange
        const long userId = 1005;
        var userData = new Dictionary<string, object>
        {
            ["Name"] = "Charlie Brown",
            ["Email"] = "charlie@test.com",
            ["Age"] = 35L
        };

        var savedData = await _service.SaveUserDataAsync(userId, userData);

        // Act
        await _service.DeleteUserFieldAsync(userId, "Email", savedData.VersionId);

        // Assert
        var retrievedData = await _service.GetUserDataAsync(userId, savedData.VersionId);
        retrievedData.Data.Should().HaveCount(2);
        retrievedData.Data.Should().ContainKey("Name");
        retrievedData.Data.Should().ContainKey("Age");
        retrievedData.Data.Should().NotContainKey("Email");
    }

    [TestMethod]
    public async Task SaveUserData_WithComplexTypes_Should_HandleAllTypes()
    {
        // Arrange
        const long userId = 1006;
        var complexData = new Dictionary<string, object>
        {
            ["Name"] = "Complex User",
            ["Age"] = 42L,
            ["Salary"] = 125000.75m,
            ["StartDate"] = new DateTime(2020, 6, 15),
            ["IsActive"] = "true",
            ["ProjectCount"] = 15L,
            ["Bonus"] = 25000.00m,
            ["LastLogin"] = new DateTime(2024, 1, 20, 14, 30, 0)
        };

        // Act
        var result = await _service.SaveUserDataAsync(userId, complexData);

        // Assert
        result.Should().NotBeNull();
        result.Data.Should().HaveCount(8);
        
        // Verify all types are preserved
        result.Data["Name"].Should().BeOfType<string>();
        result.Data["Age"].Should().BeOfType<long>();
        result.Data["Salary"].Should().BeOfType<decimal>();
        result.Data["StartDate"].Should().BeOfType<DateTime>();
        result.Data["IsActive"].Should().BeOfType<string>();
        result.Data["ProjectCount"].Should().BeOfType<long>();
        result.Data["Bonus"].Should().BeOfType<decimal>();
        result.Data["LastLogin"].Should().BeOfType<DateTime>();
    }
}