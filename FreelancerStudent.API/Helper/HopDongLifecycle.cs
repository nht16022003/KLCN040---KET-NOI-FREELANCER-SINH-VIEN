using FreelancerStudent.API.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace FreelancerStudent.API.Helper;

internal static class HopDongLifecycle
{
    internal const string KetThuc = "KetThuc";

    // Giữ khóa hàng hợp đồng đến cuối giao dịch để kết luận báo cáo và cập nhật tiến độ không ghi đè nhau.
    internal static Task<string?> KhoaTrangThaiAsync(ApplicationDBContext context, string maHD) =>
        context.Database.SqlQuery<string?>($"""
            SELECT trangThai AS [Value] FROM HopDong WITH (UPDLOCK, HOLDLOCK)
            WHERE maHD = {maHD}
            """).SingleOrDefaultAsync();

    internal static async Task KiemTraDangThucHienAsync(ApplicationDBContext context, string maHD)
    {
        var trangThai = await KhoaTrangThaiAsync(context, maHD);
        if (trangThai != "DangThucHien")
            throw new InvalidOperationException(trangThai == KetThuc
                ? "Hợp đồng đã kết thúc."
                : "Hợp đồng không ở trạng thái đang thực hiện.");
    }

    internal static async Task<IDbContextTransaction> BatDauCapNhatTienDoAsync(ApplicationDBContext context, string maHD)
    {
        var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            await KiemTraDangThucHienAsync(context, maHD);
            return transaction;
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }
    }
}
