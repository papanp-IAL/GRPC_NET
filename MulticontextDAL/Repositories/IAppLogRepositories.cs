using MulticontextDAL.Model;

namespace MulticontextDAL.Repositories
{
    /// <summary>Schema1.TApplicationlog (User1 login)</summary>
    public interface ISchema1LogRepository
    {
        Task<List<TApplicationlog>> GetAllAsync(CancellationToken ct = default);
        Task<TApplicationlog> AddAsync(string name, CancellationToken ct = default);
        Task<bool> ExistsAsync(int appId, CancellationToken ct = default);
    }

    /// <summary>Schema2.TApplicationlog_1 (User2 login). AppId is supplied by the caller (Schema1's AppId).</summary>
    public interface ISchema2LogRepository
    {
        Task<List<TApplicationlog_1>> GetAllAsync(CancellationToken ct = default);
        Task<TApplicationlog_1> AddAsync(int appId, string name, CancellationToken ct = default);
        Task<bool> ExistsAsync(int appId, CancellationToken ct = default);
    }
}
