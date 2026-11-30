namespace GRPC.Models
{
    /// <summary>Request body for POST /api/AppLog/schema1|schema2 : { "name": "..." }</summary>
    public class CreateAppLogRequest
    {
        public string? Name { get; set; }
    }
}
