using multicontext_BLL.Dtos;
using MulticontextDAL.Repositories;

namespace multicontext_BLL.Services
{
    /// <summary>
    /// Business rules only. No EF Core, no LINQ: data access goes through DAL repositories.
    /// </summary>
    public class AppLogService : IAppLogService
    {
        private readonly ISchema1LogRepository _schema1Repo;
        private readonly ISchema2LogRepository _schema2Repo;
        private readonly IAppLogJoinRepository _joinRepo;

        public AppLogService(
            ISchema1LogRepository schema1Repo,
            ISchema2LogRepository schema2Repo,
            IAppLogJoinRepository joinRepo)
        {
            _schema1Repo = schema1Repo;
            _schema2Repo = schema2Repo;
            _joinRepo = joinRepo;
        }

        public const int MaxPageSize = 500;

        public async Task<IReadOnlyList<AppLogJoinDto>> GetJoinedLogsAsync(int page, int pageSize, CancellationToken ct = default)
        {
            if (page < 1)
                throw new ArgumentException("page must be 1 or more.", nameof(page));
            if (pageSize < 1 || pageSize > MaxPageSize)
                throw new ArgumentException($"pageSize must be between 1 and {MaxPageSize}.", nameof(pageSize));

            var skip = (page - 1) * pageSize;
            var rows = await _joinRepo.GetJoinedAsync(skip, pageSize, ct);   // LINQ join happens in the DAL
            var result = new List<AppLogJoinDto>(rows.Count);
            foreach (var r in rows)
                result.Add(new AppLogJoinDto(r.AppId, r.Schema1Name, r.Schema2Name));
            return result;
        }

        public async Task<AppLogJoinDto> AddJoinedLogAsync(string schema1Name, string schema2Name, CancellationToken ct = default)
        {
            ValidateName(schema1Name);
            ValidateName(schema2Name);
            var row = await _joinRepo.AddJoinedAsync(schema1Name.Trim(), schema2Name.Trim(), ct);
            return new AppLogJoinDto(row.AppId, row.Schema1Name, row.Schema2Name);
        }

        public async Task<IReadOnlyList<AppLogDto>> GetSchema1LogsAsync(CancellationToken ct = default)
        {
            var rows = await _schema1Repo.GetAllAsync(ct);
            var result = new List<AppLogDto>(rows.Count);
            foreach (var r in rows)
                result.Add(new AppLogDto(r.AppId, r.Name));
            return result;
        }

        public async Task<AppLogDto> AddSchema1LogAsync(string name, CancellationToken ct = default)
        {
            ValidateName(name);
            var row = await _schema1Repo.AddAsync(name.Trim(), ct);
            return new AppLogDto(row.AppId, row.Name);
        }

        public async Task<IReadOnlyList<AppLogDto>> GetSchema2LogsAsync(CancellationToken ct = default)
        {
            var rows = await _schema2Repo.GetAllAsync(ct);
            var result = new List<AppLogDto>(rows.Count);
            foreach (var r in rows)
                result.Add(new AppLogDto(r.AppId, r.Name));
            return result;
        }

        public async Task<AppLogDto> AddSchema2LogAsync(int appId, string name, CancellationToken ct = default)
        {
            ValidateName(name);
            if (appId <= 0)
                throw new ArgumentException("AppId is required.", nameof(appId));

            // Business rule: a Schema2 row must belong to an existing Schema1 row (checked with the Schema1 login)
            if (!await _schema1Repo.ExistsAsync(appId, ct))
                throw new ArgumentException($"AppId {appId} does not exist in Schema1.", nameof(appId));

            if (await _schema2Repo.ExistsAsync(appId, ct))
                throw new InvalidOperationException($"AppId {appId} already exists in Schema2.");

            var row = await _schema2Repo.AddAsync(appId, name.Trim(), ct);
            return new AppLogDto(row.AppId, row.Name);
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.", nameof(name));
        }
    }
}
