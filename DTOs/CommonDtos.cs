namespace ClothERP.DTOs;

public record ApiResponse<T>(bool Success, string Message, T? Data = default);
public record PagedResponse<T>(bool Success, List<T> Items, int Total, int Page, int PageSize);

