using Microsoft.EntityFrameworkCore;

namespace MulticontextDAL.Data
{
    /// <summary>
    /// Schema name for one DbContext, read from configuration.
    /// Generic so MultiContext and MultiContext1 each get their own value from DI.
    /// Empty / null schema = no schema prefix in SQL, so SQL Server uses the login's DEFAULT_SCHEMA.
    /// </summary>
    public sealed class DbSchemaSettings<TContext> where TContext : DbContext
    {
        public DbSchemaSettings(string? schema)
        {
            Schema = string.IsNullOrWhiteSpace(schema) ? null : schema.Trim();
        }

        public string? Schema { get; }
    }
}
