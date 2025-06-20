using ApiTemplate.Context;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.Config.IoC;

public static class Database
{
    public static void AddDatabase(this IServiceCollection services, ConfigurationManager configuration)
    {     
        services.AddDbContextPool<ApiContext>(opt =>
        {
            opt.UseNpgsql(configuration.GetConnectionString("Database"), opt =>
            {

            });
        });
    }
}
