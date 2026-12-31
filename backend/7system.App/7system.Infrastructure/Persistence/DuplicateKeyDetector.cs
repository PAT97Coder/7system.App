using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace _7system.Infrastructure.Persistence;

/// <summary>
/// Nhận diện lỗi vi phạm unique constraint của SQL Server để chuyển thành lỗi xung đột (HTTP 409)
/// thay vì lỗi hệ thống chung (HTTP 500).
/// </summary>
public static class DuplicateKeyDetector
{
    // 2601: unique index violation. 2627: unique constraint violation.
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;

    public static bool IsDuplicateKeyNumber(int sqlErrorNumber) =>
        sqlErrorNumber is UniqueIndexViolation or UniqueConstraintViolation;

    public static bool IsDuplicateKey(Exception exception) =>
        FindSqlException(exception) is { } sqlException
        && IsDuplicateKeyNumber(sqlException.Number);

    /// <summary>
    /// Lấy mã lỗi SQL Server để log nội bộ. Trả về null nếu không phải lỗi SQL Server.
    /// </summary>
    public static int? GetSqlErrorNumber(Exception exception) =>
        FindSqlException(exception)?.Number;

    private static SqlException? FindSqlException(Exception? exception)
    {
        while (exception is not null)
        {
            if (exception is SqlException sqlException)
                return sqlException;

            exception = exception is DbUpdateException or AggregateException
                ? exception.InnerException
                : null;
        }

        return null;
    }
}
