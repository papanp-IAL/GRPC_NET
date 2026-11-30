namespace GRPC.Models
{
    /// <summary>Request body for POST /api/AppLog/joined : { "schema1Name": "...", "schema2Name": "..." }</summary>
    public class CreateJoinedAppLogRequest
    {
        public string? Schema1Name { get; set; }
        public string? Schema2Name { get; set; }
    }
}
