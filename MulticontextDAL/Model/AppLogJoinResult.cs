namespace MulticontextDAL.Model
{
    /// <summary>One row of Schema1.TApplicationlog INNER JOIN Schema2.TApplicationlog_1 ON AppId.</summary>
    public class AppLogJoinResult
    {
        public int AppId { get; set; }
        public string? Schema1Name { get; set; }
        public string? Schema2Name { get; set; }
    }
}
