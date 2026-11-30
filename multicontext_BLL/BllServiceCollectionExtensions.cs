using multicontext_BLL.Services;

namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Single entry point for the API. Passes connection strings + schema names down to the DAL
    /// (which does UseSqlServer) and registers the BLL services.
    /// </summary>
    public static class BllServiceCollectionExtensions
    {
        public static IServiceCollection AddBusinessLayer(
            this IServiceCollection services,
            string provider,                                   // SqlServer | PostgreSql | MySql | Oracle
            string schema1ConnectionString, string? schema1Name,
            string schema2ConnectionString, string? schema2Name)
        {
            // DAL: DbContexts (UseSqlServer + schema) + repositories
            services.AddDataAccessLayer(
                provider,
                schema1ConnectionString, schema1Name,
                schema2ConnectionString, schema2Name);

            // BLL services
            services.AddScoped<IAppLogService, AppLogService>();

            return services;
        }
    }
}
