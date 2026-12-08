
using Microsoft.EntityFrameworkCore;
using FreelancerStudent.API.Models;
//Data là tầng kết nối giữa C# và Cơ sở dữ liệu

namespace FreelancerStudent.API.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) { }

        //Khai báo các bảng trong Database, tương ứng với các bảng trong CSDL
        public DbSet<Users> Users { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<FreelancerStudents> FreelancerStudents { get; set; }

        public DbSet<Admin> Admins { get; set; }

        public DbSet<ChuyenNganh> ChuyenNganhs { get; set; }

        public DbSet<KyNang> KyNangs { get; set; }

        public DbSet<NhaTuyenDung> NhaTuyenDungs { get; set; }

        public DbSet<JobPost> JobPosts { get; set; }
        public DbSet<HopDong> HopDongs { get; set; }

        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<LichSuGiaoDich> LichSuGiaoDichs { get; set; }

        public DbSet<UngTuyen> UngTuyens { get; set; }

        public DbSet<FreelancerStudent_KyNang> FreelancerStudent_KyNangs { get; set; }

        public DbSet<BaiDangTimViecFreelancerStudent> BaiDangTimViecFreelancerStudents { get; set; }

        public DbSet<PhongChat> PhongChats { get; set; }
        public DbSet<TinNhanChat> TinNhanChats { get; set; }

        public DbSet<GiaoDichNapTien> GiaoDichNapTiens { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }

        public DbSet<DuAnTrongPortfolio> DuAnTrongPortfolios { get; set; }

        public DbSet<Portfolio> Portfolios { get; set; }

        public DbSet<DuAnTrongPortfolio> DuAnTrongPortfolios { get; set; }

        public DbSet<GiaiDoan_HopDong> GiaiDoan_HopDongs { get; set; }

        public DbSet<Task_CongViec> Task_CongViecs { get; set; }

        public DbSet<ThongBao> ThongBaos { get; set; }
        
        public DbSet<BanGiao_SanPham> BanGiao_SanPhams { get; set; }

        public DbSet<YeuCauChinhSua> YeuCauChinhSuas { get; set; }
 
        public DbSet<LichSu_XuLyTaiKhoan> LichSu_XuLyTaiKhoans { get; set; }

        public DbSet<DieuChinhSoDu> DieuChinhSoDus { get; set; }

        public DbSet<DanhGia_NhanXet> DanhGia_NhanXets { get; set; }
        public DbSet<DanhGia_NhanXet_LichSu> DanhGia_NhanXet_LichSus { get; set; }
        public DbSet<CauHinhPhiHoaHong> CauHinhPhiHoaHongs { get; set; }
        public DbSet<TranhChap> TranhChaps { get; set; }
        public DbSet<YeuCauRutTien> YeuCauRutTiens { get; set; }
        public DbSet<MinhChung_FreelancerStudents> MinhChung_FreelancerStudents { get; set; }
        public DbSet<FreelancerYeuThich> FreelancerYeuThichs { get; set; }
        public DbSet<LuuViec_ChoFreelancer> LuuViec_ChoFreelancers { get; set; }
        public DbSet<UngThue> UngThues { get; set; }
        public DbSet<BaoCaoViPhamHopDong> BaoCaoViPhamHopDongs { get; set; }
        public DbSet<TepMinhChungViPham> TepMinhChungViPhams { get; set; }
        public DbSet<KhieuNaiViPham> KhieuNaiViPhams { get; set; }
        public DbSet<LichSuDiemUyTin> LichSuDiemUyTins { get; set; }


        //Sử dụng phương thức OnModelCreating và dối tượng modelBuilder để cấu hình toàn bộ quy tắc CSDL, quan hệ giữa các bảng, khóa chính/ ngoại,
        //index và dữ liệu mẫu
        //Cơ chế hoạt động
        //EF CORE sẽ tự động gọi phương thức này đúng 1 lần duy nhất khi ứng dụng khởi động và lần đầu tiên kết nối vào CSDL để
        //xây dựng sơ đồ dữ liệu trong bộ nhớ
        //Lệnh base.OnModelCreating(modelBuilder) ở dòng đầu tiên là bắt buộc để áp dụng tất cả cấu hình này mặc định từ class cha

        /*
        Cấu hình giữa các bảng

        modelBuilder.Entity<Users>()
        .HasOne(u => u.Role)                 // 1 User chỉ thuộc về 1 Role
        .WithMany(r => r.User)               // 1 Role có danh sách nhiều Users
        .HasForeignKey(u => u.maRole)        // Cột khóa ngoại nằm ở bảng Users là maRole
        .OnDelete(DeleteBehavior.Restrict);  // Quy tắc khi xóa (Xem giải thích bên dưới)

        */

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            //Cấu hình Roles và Users
            modelBuilder.Entity<Roles>
            (entity =>
            {
                entity.HasKey(r => r.maRole); //r là đối tượng trong Roles

                entity.HasMany(r => r.Users).WithOne(u => u.Roles).HasForeignKey(u => u.maRole); //r là đối tượng trong Roles và u.maRole trong Users chính là khóa ngoại đến Roles

            });

            modelBuilder.Entity<Portfolio>(entity =>
            {
                entity.HasKey(x => x.maPortfolio);

                entity.Property(x => x.maPortfolio)
                    .HasColumnName("maPortfolio")
                    .HasColumnType("varchar(20)");

                entity.Property(x => x.url_video)
                    .HasColumnName("url_video")
                    .HasColumnType("varchar(255)");

                entity.HasIndex(x => x.maFreelancerStudents)
                    .IsUnique();

                entity.HasOne(x => x.FreelancerStudent)
                    .WithMany()
                    .HasForeignKey(x => x.maFreelancerStudents)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<DuAnTrongPortfolio>(entity =>
            {
                entity.HasKey(x => x.maDA);

                entity.Property(x => x.maDA)
                    .HasColumnName("maDA")
                    .HasColumnType("varchar(20)");

                entity.Property(x => x.maPortfolio)
                    .HasColumnName("maPortfolio")
                    .HasColumnType("varchar(20)");

                entity.Property(x => x.tenDuAn).HasMaxLength(200);
                entity.Property(x => x.vaiTro).HasMaxLength(50);
                entity.Property(x => x.congnghe).HasMaxLength(50);
                entity.Property(x => x.linkGithub).HasMaxLength(255);
                entity.Property(x => x.linkDemo).HasMaxLength(255);
                entity.Property(x => x.link_file).HasMaxLength(255);
                entity.Property(x => x.laDuAnNoiBat).HasColumnName("laDuAnNoiBat");

                entity.HasOne(x => x.Portfolio)
                    .WithMany()
                    .HasForeignKey(x => x.maPortfolio)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<FreelancerStudents>(entity =>
            {
                entity.HasKey(f => f.maFreelancerStudents);

                entity.HasOne(f => f.User).WithOne(u => u.FreelancerStudents).HasForeignKey<FreelancerStudents>(f => f.maUser);
                //Một freelancer có một user, ở phía user cũng chỉ có 1 freelancerstudent ở freelancer thì có khóa ngoại là f.mauuser

                entity.HasOne(f => f.ChuyenNganh).WithMany(c => c.FreelancerStudents).HasForeignKey(f => f.maChuyenNganh);
                //Một freelancer có một chuyên ngành

                entity.HasMany(f => f.FreelancerStudent_KyNangs).WithOne(x => x.FreelancerStudent).HasForeignKey(x => x.maFreelancerStudents);

                entity.Property(f => f.chiPhiTu)
                    .HasPrecision(18, 2);
            });

            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasKey(a => a.maAdmin);

                entity.HasOne(a => a.User).WithOne(u => u.Admin).HasForeignKey<Admin>(u => u.maAdmin);
            });

            modelBuilder.Entity<KyNang>(entity =>
            {
                entity.HasKey(n => n.maKyNang);
            });


            modelBuilder.Entity<FreelancerStudent_KyNang>(entity =>
            {
                entity.HasKey(x => new
                {
                    x.maFreelancerStudents,
                    x.maKyNang
                });
                entity.HasOne(x => x.KyNang).WithMany(k => k.FreelancerStudent_KyNangs).HasForeignKey(k => k.maKyNang);
            });


            modelBuilder.Entity<NhaTuyenDung>(entity =>
            {
                entity.HasKey(n => n.maNhaTuyenDung);

                entity.HasIndex(n => n.maUser);

                entity.HasOne(n => n.User).WithOne(u => u.NhaTuyenDung).HasForeignKey<NhaTuyenDung>(n => n.maUser);
            });

            modelBuilder.Entity<JobPost>(entity =>
            {
                entity.HasKey(j => j.maJob);

                entity.HasOne(j => j.NhaTuyenDung).WithMany(n => n.JobPosts).HasForeignKey(f => f.maNhaTuyenDung)
                .OnDelete(DeleteBehavior.Cascade); //Nếu xóa nhà tuyển dụng thì xóa luôn bài đăng của ẻm

                entity.Property(j => j.thulao).HasPrecision(18, 2);
                entity.Property(j => j.phiDangBai).HasPrecision(18, 2);
            });

            modelBuilder.Entity<Wallet>(entity =>
            {
                entity.HasKey(w => w.maWallet);

                entity.HasOne(w => w.User)
                .WithOne(u => u.Wallet)
                .HasForeignKey<Wallet>(w => w.maUser)
                .OnDelete(DeleteBehavior.Cascade); //Xóa Users thì xóa luôn ví 

                entity.Property(w => w.soDuKhaDung).HasPrecision(18, 2);
                entity.Property(w => w.soDuDongBang).HasPrecision(18, 2);
            });

            modelBuilder.Entity<UngTuyen>(entity =>
            {
                entity.HasKey(u => u.maUngTuyen);

                //1 JobPost có nhiều đơn ứng tuyển
                entity.HasOne(u => u.JobPosts).WithMany(j => j.UngTuyens).HasForeignKey(u => u.maJob).OnDelete(DeleteBehavior.Cascade);

                //1 sinh viên có thể nộp nhiều đơn ứng tuyển
                entity.HasOne(u => u.FreelamcerStudents).WithMany(f => f.UngTuyens).HasForeignKey(u => u.maFreelancerStudent).OnDelete(DeleteBehavior.Cascade);

                entity.Property(u => u.thulaoDeXuat).HasPrecision(18, 2);
            });

            modelBuilder.Entity<UngThue>(entity =>
            {
                entity.HasKey(u => u.maYeuCau);
                entity.HasOne(u => u.NhaTuyenDung)
                      .WithMany()
                      .HasForeignKey(u => u.maNhaTuyenDung)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.FreelancerStudent)
                      .WithMany()
                      .HasForeignKey(u => u.maFreelancerStudent)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.JobPost)
                      .WithMany()
                      .HasForeignKey(u => u.maJob)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.Property(u => u.nganSachDeNghi).HasPrecision(18, 2);
            });

            modelBuilder.Entity<BaiDangTimViecFreelancerStudent>(entity =>
            {
                entity.HasKey(b => b.maBaiDang);

                entity.HasOne(b => b.FreelamcerStudents)
                .WithMany(f => f.BaiDangTimViecs)
                .HasForeignKey(b => b.maFreelancerStudent)
                .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<GiaoDichNapTien>(entity =>
           {
               entity.ToTable("GiaoDichNapTien");
               entity.HasKey(g => g.maNapTien);

               entity.HasIndex(g => g.maGiaoDich)
                .IsUnique();

               entity.HasOne(g => g.Wallet)
           .WithMany()
           .HasForeignKey(g => g.maWallet)
           .OnDelete(DeleteBehavior.Restrict);

               entity.Property(g => g.soTien).HasPrecision(18, 2);
           });


            modelBuilder.Entity<Portfolio>(entity =>
         {
             entity.HasKey(x => x.maPortfolio);

             entity.Property(x => x.maPortfolio)
                 .HasColumnName("maPortfolio")
                 .HasColumnType("varchar(20)");

             entity.Property(x => x.url_video)
                 .HasColumnName("url_video")
                 .HasColumnType("varchar(255)");

             entity.HasIndex(x => x.maFreelancerStudents)
                 .IsUnique();

             entity.HasOne(x => x.FreelancerStudent)
                 .WithMany()
                 .HasForeignKey(x => x.maFreelancerStudents)
                 .OnDelete(DeleteBehavior.Cascade);
         });

            modelBuilder.Entity<DuAnTrongPortfolio>(entity =>
            {
                entity.HasKey(x => x.maDA);

                entity.Property(x => x.maDA)
                    .HasColumnName("maDA")
                    .HasColumnType("varchar(20)");

                entity.Property(x => x.maPortfolio)
                    .HasColumnName("maPortfolio")
                    .HasColumnType("varchar(20)");

                entity.Property(x => x.tenDuAn).HasMaxLength(200);
                entity.Property(x => x.vaiTro).HasMaxLength(50);
                entity.Property(x => x.congnghe).HasMaxLength(50);
                entity.Property(x => x.linkGithub).HasMaxLength(255);
                entity.Property(x => x.linkDemo).HasMaxLength(255);
                entity.Property(x => x.link_file).HasMaxLength(255);
                entity.Property(x => x.laDuAnNoiBat).HasColumnName("laDuAnNoiBat");

                entity.HasOne(x => x.Portfolio)
                    .WithMany()
                    .HasForeignKey(x => x.maPortfolio)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<HopDong>(entity =>
             {
                 entity.ToTable("HopDong");

                 // Khóa chính
                 entity.HasKey(h => h.maHD);

                 entity.Property(h => h.maHD)
                     .HasMaxLength(20)
                     .IsUnicode(false);

                 entity.Property(h => h.maJob)
                     .HasMaxLength(20)
                     .IsUnicode(false);

                 // Một JobPost có thể liên kết hợp đồng
                 entity.HasOne(h => h.JobPost)
                     .WithMany()
                     .HasForeignKey(h => h.maJob)



                     .OnDelete(DeleteBehavior.Restrict);

                 // Một Freelancer có thể tham gia nhiều hợp đồng
                 entity.HasOne(h => h.FreelancerStudent)
                     .WithMany()
                     .HasForeignKey(h => h.maFreelancerStudent)
                     .OnDelete(DeleteBehavior.Restrict);

                 entity.Property(h => h.sotienkyquy)
                     .HasColumnType("decimal(18,2)");

                 entity.Property(h => h.trangThai)
                     .HasMaxLength(30);

                 entity.Property(h => h.dieuKhoan);

                 entity.Ignore(h => h.ngayHoanThanh);
                 entity.Ignore(h => h.ngayDongHopDong);
                 entity.Ignore(h => h.thanhToanTuDong);
             });

             modelBuilder.Entity<GiaiDoan_HopDong>(entity =>
             {
                 entity.ToTable("GiaiDoan_HopDong");
                 entity.HasKey(g => g.maGiaiDoan);

                 entity.HasOne(g => g.HopDong)
                     .WithMany(h => h.GiaiDoan_HopDongs)
                     .HasForeignKey(g => g.maHD)
                     .OnDelete(DeleteBehavior.Cascade);
             });

             modelBuilder.Entity<ThongBao>(entity =>
             {
                 entity.ToTable("ThongBao");
                 entity.HasKey(t => t.maThongBao);

                 entity.HasOne(t => t.User)
                     .WithMany()
                     .HasForeignKey(t => t.maUser)
                     .OnDelete(DeleteBehavior.Cascade);
             });

             modelBuilder.Entity<Task_CongViec>(entity =>
             {
                 entity.ToTable("Task_CongViec");
                 entity.HasKey(t => t.maTask);

                 entity.HasOne(t => t.HopDong)
                     .WithMany(h => h.Tasks)
                     .HasForeignKey(t => t.maHD)
                     .OnDelete(DeleteBehavior.Cascade);

                 entity.HasOne(t => t.GiaiDoan_HopDong)
                     .WithMany()
                     .HasForeignKey(t => t.maGiaiDoan)
                     .OnDelete(DeleteBehavior.SetNull);
             });

             
            modelBuilder.Entity<BanGiao_SanPham>(entity =>
            {
                entity.ToTable("BanGiao_SanPham");

                entity.HasKey(x => x.maBanGiao);

                entity.HasOne(x => x.HopDong)
                    .WithMany()
                    .HasForeignKey(x => x.maHD)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<YeuCauChinhSua>(entity =>
            {
                entity.ToTable("YeuCauChinhSua");

                entity.HasKey(x => x.maYeuCauChinhSua);

                entity.HasOne(x => x.BanGiaoSanPham)
                    .WithMany(x => x.YeuCauChinhSuas)
                    .HasForeignKey(x => x.maBanGiao)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<LichSu_XuLyTaiKhoan>(entity =>
            {
                entity.ToTable("LichSu_XuLyTaiKhoan");
                entity.HasKey(x => x.maLichSu);

                entity.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.maUser)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(x => x.Admin)
                    .WithMany()
                    .HasForeignKey(x => x.maAdmin)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<DieuChinhSoDu>(entity =>
            {
                entity.ToTable("DieuChinhSoDu");
                entity.HasKey(x => x.maDieuChinh);

                entity.HasOne(x => x.Wallet)
                    .WithMany()
                    .HasForeignKey(x => x.maWallet)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(x => x.Admin)
                    .WithMany()
                    .HasForeignKey(x => x.maAdmin)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.Property(x => x.soTienDieuChinh).HasPrecision(18, 2);
                entity.Property(x => x.soDuTruoc).HasPrecision(18, 2);
                entity.Property(x => x.soDuSau).HasPrecision(18, 2);
            });

            modelBuilder.Entity<YeuCauRutTien>(entity =>
            {
                entity.ToTable("YeuCauRutTien");
                entity.HasKey(x => x.maRutTien);

                entity.HasOne(x => x.Wallet)
                    .WithMany()
                    .HasForeignKey(x => x.maWallet)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Admin)
                    .WithMany()
                    .HasForeignKey(x => x.maAdminXuLy)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<MinhChung_FreelancerStudents>(entity =>
            {
                entity.ToTable("MinhChung_FreelancerStudents");
                entity.HasKey(x => x.maMinhChung);

                entity.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.maUser)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Admin)
                    .WithMany()
                    .HasForeignKey(x => x.nguoiXacMinh)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<BaoCaoViPhamHopDong>(entity =>
            {
                entity.ToTable("BaoCaoViPhamHopDong");
                entity.HasKey(x => x.MaBaoCao);

                entity.HasOne(x => x.HopDong)
                    .WithMany()
                    .HasForeignKey(x => x.MaHD)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.FreelancerStudent)
                    .WithMany()
                    .HasForeignKey(x => x.MaFreelancerStudent)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.NhaTuyenDungUser)
                    .WithMany()
                    .HasForeignKey(x => x.MaNhaTuyenDungUser)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.AdminUser)
                    .WithMany()
                    .HasForeignKey(x => x.MaAdminUser)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TepMinhChungViPham>(entity =>
            {
                entity.ToTable("TepMinhChungViPham");
                entity.HasKey(x => x.MaTep);

                entity.HasOne(x => x.BaoCao)
                    .WithMany(b => b.TepMinhChungs)
                    .HasForeignKey(x => x.MaBaoCao)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.NguoiTai)
                    .WithMany()
                    .HasForeignKey(x => x.MaNguoiTai)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<KhieuNaiViPham>(entity =>
            {
                entity.ToTable("KhieuNaiViPham");
                entity.HasKey(x => x.MaKhieuNai);

                entity.HasOne(x => x.BaoCao)
                    .WithMany()
                    .HasForeignKey(x => x.MaBaoCao)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.FreelancerStudent)
                    .WithMany()
                    .HasForeignKey(x => x.MaFreelancerStudent)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.AdminUser)
                    .WithMany()
                    .HasForeignKey(x => x.MaAdminUser)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<LichSuDiemUyTin>(entity =>
            {
                entity.ToTable("LichSuDiemUyTin");
                entity.HasKey(x => x.MaLichSu);

                entity.HasOne(x => x.FreelancerStudent)
                    .WithMany()
                    .HasForeignKey(x => x.MaFreelancerStudent)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.BaoCao)
                    .WithMany()
                    .HasForeignKey(x => x.MaBaoCao)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.NguoiThucHien)
                    .WithMany()
                    .HasForeignKey(x => x.MaNguoiThucHien)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}