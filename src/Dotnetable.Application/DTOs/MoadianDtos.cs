namespace Dotnetable.Application.DTOs;

public sealed class MoadianConnectionDto
{
    public string? FiscalId { get; init; }
    public string? ApiBase { get; init; }
    public bool HasToken { get; init; }
}
