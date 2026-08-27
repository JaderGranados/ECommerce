using System.Xml.Linq;
using NetArchTest.Rules;

namespace ECommerce.Architecture.Tests;

public class ProjectReferenceTests
{
    private static readonly string SolutionDirectory =
        GetSolutionDirectory();

    [Fact]
    public void Domain_ShouldNotReferenceOtherProjects()
    {
        var references = GetProjectReferences(
            "src/ECommerce.Domain/ECommerce.Domain.csproj");

        Assert.Empty(references);
    }

    [Fact]
    public void Application_ShouldReferenceOnlyDomain()
    {
        var references = GetProjectReferences(
            "src/ECommerce.Application/ECommerce.Application.csproj");

        Assert.All(
            references,
            reference =>
                Assert.EndsWith(
                    "ECommerce.Domain.csproj",
                    reference));
    }

    [Fact]
    public void Infrastructure_ShouldNotReferenceApi()
    {
        var references = GetProjectReferences(
            "src/ECommerce.Infrastructure/ECommerce.Infrastructure.csproj");

        Assert.DoesNotContain(
            references,
            reference =>
                reference.EndsWith(
                    "ECommerce.Api.csproj"));
    }

    [Fact]
    public void Api_ShouldNotReferenceInfrastructureThroughApplication()
    {
        var references = GetProjectReferences(
            "src/ECommerce.Api/ECommerce.Api.csproj");

        Assert.Contains(
            references,
            reference =>
                reference.EndsWith(
                    "ECommerce.Application.csproj"));
    }

    private static string[] GetProjectReferences(
        string relativePath)
    {
        var path = Path.Combine(
            SolutionDirectory,
            relativePath);

        var document = XDocument.Load(path);

        return document
            .Descendants("ProjectReference")
            .Select(x =>
                x.Attribute("Include")?.Value)
            .Where(x => x is not null)
            .Cast<string>()
            .ToArray();
    }

    private static string GetSolutionDirectory()
    {
        var directory = new DirectoryInfo(
            AppContext.BaseDirectory);

        while (directory is not null)
        {
            var srcDirectory = Path.Combine(
                directory.FullName,
                "src");

            if (Directory.Exists(srcDirectory))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Could not find repository root.");
    }

    [Fact]
    public void Domain_ShouldNotDependOnMediatR()
    {
        var result = Types
            .InAssembly(
                typeof(Domain.Orders.Order).Assembly)
            .ShouldNot()
            .HaveDependencyOn("MediatR")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Application_ShouldNotDependOnEntityFramework()
    {
        var result = Types
            .InAssembly(
                typeof(Application.ApplicationAssembly)
                    .Assembly)
            .ShouldNot()
            .HaveDependencyOn("Microsoft.EntityFrameworkCore")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }
}