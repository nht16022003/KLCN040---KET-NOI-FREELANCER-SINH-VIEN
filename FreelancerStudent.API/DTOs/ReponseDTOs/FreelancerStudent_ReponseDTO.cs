using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreelancerStudent.API.Models
{

    public class FreelancerStudent_ReponseDTO
    {
        public int maFreelancerStudents { get; set; }


        public string maChuyenNganh { get; set; } = string.Empty;

        public string tenChuyenNganh { get; set; } = string.Empty;


        public int maUser { get; set; }

        public string? tenUser { get; set; }

        public string maTruong { get; set; } = string.Empty;

        public string tenTruong { get; set; } = string.Empty;

        public string diaDiemTruong { get; set; } = string.Empty;
        public string diaDiemFreelancerStudent { get; set; } = string.Empty;

        public string? ngonNgu { get; set; }

        public string? kyNangCoBan { get; set; }

        public int namThu { get; set; } = 1;

        public double GPA { get; set; } = 0;

        public string nienKhoa { get; set; } = string.Empty;

        public string? gioithieu { get; set; }


        public string? avatar { get; set; }


        public bool trangthaiNhanViec { get; set; } = true;

        public decimal? chiPhiTu { get; set; }

        public double diemDanhGiaTrungBinh { get; set; }
        public int soLuotDanhGia { get; set; }
        public decimal diemUyTin { get; set; } = 5m;
        public int soLanViPham { get; set; } = 0;
        public DateTime ngayTao { get; set; } = DateTime.UtcNow;
        public bool daXacMinhSinhVien { get; set; } = false;
        public string? trangThaiXacMinh { get; set; }
        public List<string> danhSachKyNang { get; set; } = new();
    }
}
