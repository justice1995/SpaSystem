namespace MenuSystem.Application.Common;

public record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NotFound = new("NotFound", "Không tìm thấy dữ liệu.");
    public static readonly Error Conflict = new("Conflict", "Dữ liệu đã tồn tại.");
    public static readonly Error Validation = new("Validation", "Dữ liệu không hợp lệ.");
}
