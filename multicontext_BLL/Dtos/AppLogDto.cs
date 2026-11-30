namespace multicontext_BLL.Dtos
{
    /// <summary>What the API sees. Keeps DAL entities out of the controllers.</summary>
    public record AppLogDto(int AppId, string? Name);
}
