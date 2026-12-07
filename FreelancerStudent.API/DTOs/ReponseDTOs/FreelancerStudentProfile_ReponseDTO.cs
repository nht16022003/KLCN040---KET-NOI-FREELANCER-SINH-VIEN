using FreelancerStudent.API.DTOs.ReponseDTOs;

namespace FreelancerStudent.API.DTOs.ReponsesDTO
{
    public class FreelancerStudentProfile_ReponseDTO
    {
        public ProfileUserResponse User { get; set; } = new();
        public ProfileFreelancerResponse FreelancerStudent { get; set; } = new();
        public ProfileMajorResponse? ChuyenNganh { get; set; }
        public ProfilePortfolioResponse? Portfolio { get; set; }
        public List<ProfileSkillResponse> KyNangs { get; set; } = new();
        public List<ProfileProjectResponse> DuAns { get; set; } = new();
        public ProfileEvidenceResponse? MinhChung { get; set; }
        public List<string> TatCaKyNangGoiY { get; set; } = new();
    }

    public class ProfileUserResponse
    {
        public int MaUser { get; set; }
        public string TenTaiKhoanUser { get; set; } = string.Empty;
        public string HotenUser { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Sodienthoai { get; set; }
        public string? AvatarUrl { get; set; }
        public DateTime? Ngaysinh { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class ProfileFreelancerResponse
    {
        public int MaFreelancerStudents { get; set; }
        public int MaUser { get; set; }
        public string MaChuyenNganh { get; set; } = string.Empty;
        public string TenTruong { get; set; } = string.Empty;
        public string MaTruong { get; set; } = string.Empty;
        public string DiaDiemFreelancerStudent { get; set; } = string.Empty;
        public string? NgonNgu { get; set; }
        public string? KyNangCoBan { get; set; }
        public int NamThu { get; set; }
        public double GPA { get; set; }
        public string NienKhoa { get; set; } = string.Empty;
        public string? Gioithieu { get; set; }
        public bool TrangthaiNhanViec { get; set; }
        public decimal? ChiPhiTu { get; set; }
        public decimal DiemDanhGiaTrungBinh { get; set; }
        public int SoLuotDanhGia { get; set; }
        public decimal DiemUyTin { get; set; } = 5m;
        public int SoLanViPham { get; set; } = 0;
        public double TyLeHaiLong { get; set; }
        public int SoDuAnHoanThanh { get; set; }
        public int SoKhachHang { get; set; }
        public List<DanhGia_ReponseDTO> DanhGiaGanDay { get; set; } = new();
    }

    public class ProfileMajorResponse
    {
        public string TenChuyenNganh { get; set; } = string.Empty;
    }

    public class ProfilePortfolioResponse
    {
        public string? MoTaBanThan { get; set; }
        public string? Url_video { get; set; }
    }

    public class ProfileSkillResponse
    {
        public string TenKyNang { get; set; } = string.Empty;
    }

    public class ProfileProjectResponse
    {
        public string MaDA { get; set; } = string.Empty;
        public bool LaDuAnNoiBat { get; set; }
        public string TenDuAn { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public string MoTa { get; set; } = string.Empty;
        public string Congnghe { get; set; } = string.Empty;
        public string? LinkGithub { get; set; }
        public string? LinkDemo { get; set; }
        public string? Link_file { get; set; }
    }

    public class ProfileEvidenceResponse
    {
        public string LoaiMinhChung { get; set; } = string.Empty;
        public string TrangThaiGuiMinhChung { get; set; } = string.Empty;
        public string? FileMinhChung { get; set; }
        public DateTime? NgayNop { get; set; }
        public DateTime? NgayXacMinh { get; set; }
        public string? LyDoTuChoi { get; set; }
        public bool DaXacMinh => TrangThaiGuiMinhChung == "Đã xác minh";

        // Đồng bộ bổ sung cho Web và Mobile
        public string? Mssv { get; set; }
        public string? NienKhoa { get; set; }
        public bool HetHanNienKhoa { get; set; }
        public int? NamKetThucNienKhoa { get; set; }
        public string? ThongBao { get; set; }
    }
}
