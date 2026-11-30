using Microsoft.EntityFrameworkCore;
using MulticontextDAL.Data;
using MulticontextDAL.Model;

namespace MulticontextDAL.Repositories
{
    // All LINQ / EF Core querying lives here in the DAL. No hand-written SQL, so it works on any provider.

    public class Schema1LogRepository : ISchema1LogRepository
    {
        private readonly MultiContext _db;
        public Schema1LogRepository(MultiContext db) => _db = db;

        public Task<List<TApplicationlog>> GetAllAsync(CancellationToken ct = default) =>
            _db.TApplicationlog.AsNoTracking().OrderBy(x => x.AppId).ToListAsync(ct);

        public async Task<TApplicationlog> AddAsync(string name, CancellationToken ct = default)
        {
            var row = new TApplicationlog { Name = name };
            _db.TApplicationlog.Add(row);
            await _db.SaveChangesAsync(ct);
            return row; // AppId filled in by the database
        }

        public Task<bool> ExistsAsync(int appId, CancellationToken ct = default) =>
            _db.TApplicationlog.AsNoTracking().AnyAsync(x => x.AppId == appId, ct);
    }

    public class Schema2LogRepository : ISchema2LogRepository
    {
        private readonly MultiContext1 _db;
        public Schema2LogRepository(MultiContext1 db) => _db = db;

        public Task<List<TApplicationlog_1>> GetAllAsync(CancellationToken ct = default) =>
            _db.TApplicationlog_1.AsNoTracking().OrderBy(x => x.AppId).ToListAsync(ct);

        public async Task<TApplicationlog_1> AddAsync(int appId, string name, CancellationToken ct = default)
        {
            var row = new TApplicationlog_1 { AppId = appId, Name = name };
            _db.TApplicationlog_1.Add(row);
            await _db.SaveChangesAsync(ct);
            return row;
        }

        public Task<bool> ExistsAsync(int appId, CancellationToken ct = default) =>
            _db.TApplicationlog_1.AsNoTracking().AnyAsync(x => x.AppId == appId, ct);
    }
}
