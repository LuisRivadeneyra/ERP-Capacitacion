namespace Summit.Capacitacion.Entities.Dtos.Common;

public class PaginatedResponseDto<T>
{
    public List<T> Data { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
    public string Message { get; set; }

    public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
}
