using FreelancerStudent.Web.ViewModels;

namespace FreelancerStudent.Web.Services.Interfaces
{
    public interface IBaoCaoViPhamWebService
    {
        Task<ApiReponse<List<BaoCaoViPhamViewModel>>> LayDanhSachAsync();
        Task<ApiReponse<BaoCaoViPhamChiTietViewModel>> LayChiTietAsync(int maBaoCao);
        Task<ApiReponse<LichSuDiemUyTinViewModel>> LayLichSuDiemUyTinAsync();
        Task<ApiReponse<int?>> LayBaoCaoDangXuLyAsync(string maHD);
        Task<ApiReponse<BaoCaoViPhamViewModel>> TaoBaoCaoAsync(TaoBaoCaoViPhamViewModel model);
        Task<HttpResponseMessage> TaiMinhChungAsync(int maBaoCao, int maTep, bool download, CancellationToken cancellationToken);
        Task<ApiReponse<bool>> GuiGiaiTrinhAsync(GiaiTrinhViPhamViewModel model);
        Task<ApiReponse<bool>> PhanHoiAsync(PhanHoiViPhamViewModel model);
        Task<ApiReponse<bool>> KetLuanAsync(KetLuanViPhamViewModel model);
        Task<ApiReponse<bool>> GuiKhieuNaiAsync(GuiKhieuNaiViPhamViewModel model);
        Task<ApiReponse<List<KhieuNaiViPhamViewModel>>> LayDanhSachKhieuNaiAsync();
        Task<ApiReponse<bool>> KetLuanKhieuNaiAsync(KetLuanKhieuNaiViewModel model);
    }
}