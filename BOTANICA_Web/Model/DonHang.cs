namespace BOTANICA_Web.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DonHang")]
    public partial class DonHang
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DonHang()
        {
            ChiTietDonHang = new HashSet<ChiTietDonHang>();
            ThanhToan = new HashSet<ThanhToan>();
        }

        [Key]
        public int MaDonHang { get; set; }

        public int MaTaiKhoan { get; set; }

        public int? MaKhuyenMai { get; set; }

        [Required]
        [StringLength(100)]
        public string TenNguoiNhan { get; set; }

        [Required]
        [StringLength(15)]
        public string SoDienThoaiGiao { get; set; }

        [Required]
        [StringLength(255)]
        public string DiaChiGiao { get; set; }

        [StringLength(500)]
        public string GhiChu { get; set; }

        public decimal TamTinh { get; set; }

        public decimal TienGiam { get; set; }

        public decimal PhiVanChuyen { get; set; }

        public decimal TongTien { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; }

        public DateTime NgayDat { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietDonHang> ChiTietDonHang { get; set; }

        public virtual KhuyenMai KhuyenMai { get; set; }

        public virtual TaiKhoan TaiKhoan { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ThanhToan> ThanhToan { get; set; }
    }
}
