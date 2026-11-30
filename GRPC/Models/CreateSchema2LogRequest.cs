namespace GRPC.Models
{
    /// <summary>Request body for POST /api/AppLog/schema2 : { "appId": 1, "name": "..." } (appId must exist in Schema1)</summary>
    public class CreateSchema2LogRequest
    {
        public int AppId { get; set; }
        public string? Name { get; set; }
    }
}
