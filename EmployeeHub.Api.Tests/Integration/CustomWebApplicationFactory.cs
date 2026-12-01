
using EmployeeHub.Api.Tests.Authentication;
using EmployeeHub.Application.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace EmployeeHub.Api.Tests.Integration;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private static readonly KeyValuePair<string, string?>[]
        TestSettings =
        [
            new("Jwt:Key",
                "EmployeeHub-Test-Only-JWT-Key-Not-For-Production-2026-123456789"),

            new("Jwt:Issuer", "EmployeeHub.Api.Tests"),

            new("Jwt:Audience", "EmployeeHub.Client.Tests"),

            new("Jwt:ExpirationMinutes", "30")
        ];

    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Provide configuration before Program.cs reads Jwt:Key.
        builder.ConfigureHostConfiguration(configuration =>
        {
            configuration.AddInMemoryCollection(TestSettings);
        });

        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove the application's SQL Server DbContext registration.
            services.RemoveAll<
                IDbContextOptionsConfiguration<AppDbContext>>();

            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            // Register an isolated database for integration tests.
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase(
                    $"EmployeeHubTests_{Guid.NewGuid():N}");
            });

            // Replace JWT authentication with test authentication.
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "Test";
                options.DefaultChallengeScheme = "Test";
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                "Test",
                options => { });
        });
    }
}
