using Microsoft.EntityFrameworkCore;
using MulticontextDAL.Model;

namespace MulticontextDAL.Data
{
    /// <summary>Schema names for the join context (it maps tables from both schemas).</summary>
    public sealed class JoinSchemaSettings
    {
        public JoinSchemaSettings(string? schema1, string? schema2)
        {
            Schema1 = string.IsNullOrWhiteSpace(schema1) ? null : schema1.Trim();
            Schema2 = string.IsNullOrWhiteSpace(schema2) ? null : schema2.Trim();
        }

        public string? Schema1 { get; }
        public string? Schema2 { get; }
    }

    /// <summary>
    /// One context that sees BOTH schemas, so a LINQ join between them is translated into
    /// a single SQL INNER JOIN and runs inside the database (filter / sort / paging in SQL).
    /// Uses its own connection string (ConnectionStrings:JoinDb) whose login can read both schemas.
    /// Provider-neutral: works on SQL Server, PostgreSQL, Oracle (and MySQL, see notes).
    /// </summary>
    public class JoinContext : DbContext
    {
        private readonly JoinSchemaSettings _schemas;

        public JoinContext(DbContextOptions<JoinContext> options, JoinSchemaSettings schemas)
            : base(options)
        {
            _schemas = schemas;
        }

        public virtual DbSet<TApplicationlog> TApplicationlog { get; set; } = null!;
        public virtual DbSet<TApplicationlog_1> TApplicationlog_1 { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TApplicationlog>(e =>
            {
                e.ToTable("TApplicationlog", _schemas.Schema1);
                e.HasKey(x => x.AppId);
                e.Property(x => x.AppId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<TApplicationlog_1>(e =>
            {
                e.ToTable("TApplicationlog_1", _schemas.Schema2);
                e.HasKey(x => x.AppId);
                e.Property(x => x.AppId).ValueGeneratedNever();
            });
        }
    }
}
