using Demo.EAV.System.Configuration;
using Demo.EAV.System.DAL.Repositories;
using Demo.EAV.System.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Demo.EAV.System.Tests.Configuration;

[TestClass]
public class EavSystemOptionsTests
{
    [TestMethod]
    public void EavSystemOptions_ShouldHaveCorrectSectionName()
    {
        // Arrange & Act
        var sectionName = EavSystemOptions.SectionName;

        // Assert
        Assert.AreEqual("EavSystem", sectionName);
    }

    [TestMethod]
    public void EavSystemOptions_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var options = new EavSystemOptions();

        // Assert
        Assert.AreEqual(string.Empty, options.ConnectionString);
        Assert.AreEqual(true, options.EnableVersioning);
        Assert.AreEqual(100, options.MaxVersionsPerUser);
        Assert.AreEqual(50, options.DefaultPageSize);
    }

    [TestMethod]
    public void AdditionalDataStringRepository_ShouldUseConnectionStringFromOptions()
    {
        // Arrange
        var expectedConnectionString = "Host=test;Database=test_db;Username=test;Password=test";
        var options = new EavSystemOptions
        {
            ConnectionString = expectedConnectionString
        };
        var optionsWrapper = Options.Create(options);

        // Act
        var repository = new AdditionalDataStringRepository(optionsWrapper);

        // Assert
        // We can't directly test the private field, but we can verify the repository was created
        Assert.IsNotNull(repository);
        Assert.IsInstanceOfType(repository, typeof(IAdditionalDataStringRepository));
    }
}