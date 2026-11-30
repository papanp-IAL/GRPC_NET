namespace multicontext_BLL.Dtos
{
    /// <summary>Joined row returned to the API: AppId with the Name from each schema.</summary>
    public record AppLogJoinDto(int AppId, string? Schema1Name, string? Schema2Name);
}
