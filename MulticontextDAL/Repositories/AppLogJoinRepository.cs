using Microsoft.EntityFrameworkCore;
using MulticontextDAL.Data;
using MulticontextDAL.Model;

namespace MulticontextDAL.Repositories
{
    public interface IAppLogJoinRepository
    {
        /// <summary>Schema1.TApplicationlog INNER JOIN Schema2.TApplicationlog_1 ON AppId (one SQL query, paged).</summary>
        Task<List<AppLogJoinResult>> GetJoinedAsync(int skip, int take, CancellationToken ct = default);

        /// <summary>
        /// Inserts one row into each schema with the SAME AppId, so the new pair shows up in the join.
        /// </summary>
        Task<AppLogJoinResult> AddJoinedAsync(string schema1Name, string schema2Name, CancellationToken ct = default);
    }

    /// <summary>
    /// LINQ only, no hand-written SQL: works the same on SQL Server, PostgreSQL, MySQL and Oracle.
    /// No extra "join" login: each schema is read with its own login (User1 / User2),
    /// and the LINQ join runs in memory on one small page of rows.
    /// </summary>
    public class AppLogJoinRepository : IAppLogJoinRepository
    {
        private readonly MultiContext _schema1;    // User1 -> Schema1
        private readonly MultiContext1 _schema2;   // User2 -> Schema2

        public AppLogJoinRepository(MultiContext schema1, MultiContext1 schema2)
        {
            _schema1 = schema1;
            _schema2 = schema2;
        }

        public async Task<List<AppLogJoinResult>> GetJoinedAsync(int skip, int take, CancellationToken ct = default)
        {
            // Every Schema2 row belongs to a Schema1 row (same AppId), so Schema2 drives the paging:
            // one page of Schema2 = one page of joined rows.

            // 1) Schema2 (User2 login): one page, sorted, only needed columns  -> SQL with ORDER BY + paging
            var schema2Page = await _schema2.TApplicationlog_1.AsNoTracking()
                .OrderBy(x => x.AppId)
                .Skip(skip).Take(take)
                .Select(x => new { x.AppId, x.Name })
                .ToListAsync(ct);

            if (schema2Page.Count == 0)
                return new List<AppLogJoinResult>();

            // 2) Schema1 (User1 login): only the rows for those AppIds  -> SQL WHERE AppId IN (...)
            var appIds = schema2Page.Select(x => x.AppId).ToList();
            var schema1Rows = await _schema1.TApplicationlog.AsNoTracking()
                .Where(x => appIds.Contains(x.AppId))
                .Select(x => new { x.AppId, x.Name })
                .ToListAsync(ct);

            // 3) LINQ inner join in memory (at most 'take' rows on each side)
            var result =
                from a in schema1Rows
                join b in schema2Page on a.AppId equals b.AppId
                orderby a.AppId
                select new AppLogJoinResult
                {
                    AppId = a.AppId,
                    Schema1Name = a.Name,
                    Schema2Name = b.Name
                };

            return result.ToList();
        }

        public async Task<AppLogJoinResult> AddJoinedAsync(string schema1Name, string schema2Name, CancellationToken ct = default)
        {
            // One transaction per schema (different logins / connections).
            // Schema1's transaction stays open until Schema2 succeeds; if anything fails, both roll back
            // (a transaction disposed without Commit is rolled back).
            await using var tx1 = await _schema1.Database.BeginTransactionAsync(ct);

            // 1) Schema1: the database generates the AppId
            var row1 = new TApplicationlog { Name = schema1Name };
            _schema1.TApplicationlog.Add(row1);
            await _schema1.SaveChangesAsync(ct);
            var appId = row1.AppId;

            // 2) Schema2 must not already have this AppId (LINQ)
            if (await _schema2.TApplicationlog_1.AsNoTracking().AnyAsync(x => x.AppId == appId, ct))
                throw new InvalidOperationException(
                    $"AppId {appId} already exists in the Schema2 table. Nothing was saved.");

            // 3) Schema2: plain EF insert with the same AppId (AppId is not generated in Schema2)
            await using (var tx2 = await _schema2.Database.BeginTransactionAsync(ct))
            {
                _schema2.TApplicationlog_1.Add(new TApplicationlog_1 { AppId = appId, Name = schema2Name });
                await _schema2.SaveChangesAsync(ct);
                await tx2.CommitAsync(ct);
            }

            // 4) Both inserts succeeded
            await tx1.CommitAsync(ct);

            return new AppLogJoinResult { AppId = appId, Schema1Name = schema1Name, Schema2Name = schema2Name };
        }
    }
}
