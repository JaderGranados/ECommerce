using NetArchTest.Rules;

namespace ECommerce.Architecture.Tests;

public class CleanArchitectureTests
{
    [Fact]
    public void Domain_ShouldNotDependOnApplication()
    {
        var result = Types
            .InAssembly(typeof(Domain.Orders.Order).Assembly)
            .ShouldNot()
            .HaveDependencyOn("ECommerce.Application")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Domain_ShouldNotDependOnInfrastructure()
    {
        var result = Types
            .InAssembly(typeof(Domain.Orders.Order).Assembly)
            .ShouldNot()
            .HaveDependencyOn("ECommerce.Infrastructure")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Domain_ShouldNotDependOnApi()
    {
        var result = Types
            .InAssembly(typeof(Domain.Orders.Order).Assembly)
            .ShouldNot()
            .HaveDependencyOn("ECommerce.Api")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Application_ShouldNotDependOnInfrastructure()
    {
        var result = Types
            .InAssembly(
                typeof(Application.ApplicationAssembly)
                    .Assembly)
            .ShouldNot()
            .HaveDependencyOn("ECommerce.Infrastructure")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }


    [Fact]
    public void Application_ShouldNotDependOnApi()
    {
        var result = Types
            .InAssembly(
                typeof(Application.ApplicationAssembly)
                    .Assembly)
            .ShouldNot()
            .HaveDependencyOn("ECommerce.Api")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnApi()
    {
        var result = Types
            .InAssembly(
                typeof(Infrastructure.InfrastructureAssembly)
                    .Assembly)
            .ShouldNot()
            .HaveDependencyOn("ECommerce.Api")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }
}