namespace dta1.Contracts;

public record ApiErrorResponse
{
    public int Status { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Details { get; init; } = string.Empty;
}
