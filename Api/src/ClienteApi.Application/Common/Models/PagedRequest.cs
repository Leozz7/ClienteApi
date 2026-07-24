namespace ClienteApi.Application.Common.Models;

public abstract class PagedRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
