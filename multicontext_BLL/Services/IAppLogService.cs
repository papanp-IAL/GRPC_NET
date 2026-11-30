using multicontext_BLL.Dtos;

namespace multicontext_BLL.Services
{
    public interface IAppLogService
    {
        // Schema1 (User1Login)
        Task<IReadOnlyList<AppLogDto>> GetSchema1LogsAsync(CancellationToken ct = default);
        Task<AppLogDto> AddSchema1LogAsync(string name, CancellationToken ct = default);

        // Schema2 (User2Login)
        Task<IReadOnlyList<AppLogDto>> GetSchema2LogsAsync(CancellationToken ct = default);
        // AppId must already exist in Schema1 (Schema2 rows always share Schema1's AppId)
        Task<AppLogDto> AddSchema2LogAsync(int appId, string name, CancellationToken ct = default);

        // Schema1 INNER JOIN Schema2 on AppId
        Task<IReadOnlyList<AppLogJoinDto>> GetJoinedLogsAsync(int page, int pageSize, CancellationToken ct = default);

        // Insert into both schemas with the same AppId (so the pair appears in the join)
        Task<AppLogJoinDto> AddJoinedLogAsync(string schema1Name, string schema2Name, CancellationToken ct = default);
    }
}
