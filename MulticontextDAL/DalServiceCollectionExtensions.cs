using Microsoft.EntityFrameworkCore;
using MulticontextDAL.Data;
using MulticontextDAL.Repositories;

namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// The DAL owns the database wiring: provider + connection + schema for each context, and repositories.
    /// Provider is chosen by config ("Database:Provider"): SqlServer | PostgreSql | MySql | Oracle.
    /// </summary>
    public static class DalServiceCollectionExtensions
    {
        public static IServiceCollection AddDataAccessLayer(
            this IServiceCollection services,
            string provider,
            string schema1ConnectionString, string? schema1Name,   // User1 login
            string schema2ConnectionString, string? schema2Name)   // User2 login
        {
            // MySQL has no schemas inside a database (schema = database), so the schema name is not used there.
            // Point each MySQL connection string at the right database instead.
            if (IsMySql(provider))
            {
                schema1Name = null;
                schema2Name = null;
            }

            services.AddSingleton(new DbSchemaSettings<MultiContext>(schema1Name));
            services.AddSingleton(new DbSchemaSettings<MultiContext1>(schema2Name));

            services.AddDbContext<MultiContext>(o => UseProvider(o, provider, schema1ConnectionString));
            services.AddDbContext<MultiContext1>(o => UseProvider(o, provider, schema2ConnectionString));

            services.AddScoped<ISchema1LogRepository, Schema1LogRepository>();
            services.AddScoped<ISchema2LogRepository, Schema2LogRepository>();
            services.AddScoped<IAppLogJoinRepository, AppLogJoinRepository>();

            return services;
        }

        private static void UseProvider(DbContextOptionsBuilder options, string provider, string connectionString)
        {
            switch (provider.Trim().ToLowerInvariant())
            {
                case "sqlserver":
                case "mssql":
                    options.UseSqlServer(connectionString);
                    break;

                case "postgresql":
                case "postgres":
                case "npgsql":
                    options.UseNpgsql(connectionString);
                    break;

                case "mysql":
                    options.UseMySQL(connectionString);
                    break;

                case "oracle":
                    options.UseOracle(connectionString);
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unknown Database:Provider '{provider}'. Use SqlServer, PostgreSql, MySql or Oracle.");
            }
        }

        private static bool IsMySql(string provider) =>
            provider.Trim().Equals("mysql", StringComparison.OrdinalIgnoreCase);
    }
}
