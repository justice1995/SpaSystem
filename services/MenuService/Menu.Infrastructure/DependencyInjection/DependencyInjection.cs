using MenuSystem.Application.Common.Interfaces;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Common.Interfaces.Repositories;
using MenuSystem.Infrastructure.Persistence;
using MenuSystem.Infrastructure.Persistence.UnitOfWork;
using MenuSystem.Infrastructure.Queries;
using MenuSystem.Infrastructure.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Data;

namespace MenuSystem.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<MenuDbContext>(opt =>
            opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IDbConnection>(_ =>
            new SqlConnection(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IMenuItemRepository, MenuItemRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IMenuItemQuery, MenuItemQuery>();
        services.AddScoped<ICategoryQuery, CategoryQuery>();

        services.Decorate<IMenuItemQuery, CachedMenuItemQuery>();
        services.Decorate<ICategoryQuery, CachedCategoryQuery>();

        services.AddStackExchangeRedisCache(opt =>
        {
            opt.Configuration = configuration.GetConnectionString("Redis");
            opt.InstanceName = "MenuApi:";
        });

        return services;
    }
}
