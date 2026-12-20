namespace BOTANICA_Web.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SanPham")]
    public partial class SanPham
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SanPham()
        {
            ChiTietDonHang = new HashSet<ChiTietDonHang>();
            ChiTietGioHang = new HashSet<ChiTietGioHang>();
            DanhGia = new HashSet<DanhGia>();
            HinhAnh = new HashSet<HinhAnh>();
        }

        [Key]
        public int MaSanPham { get; set; }

        public int MaDanhMuc { get; set; }

        [Required]
        [StringLength(150)]
        public string TenSanPham { get; set; }

        public decimal GiaBan { get; set; }

        public decimal? GiaGoc { get; set; }

        public int SoLuong { get; set; }

        public string MoTa { get; set; }

        public string HuongDanChamSoc { get; set; }

        [StringLength(100)]
        public string KichThuoc { get; set; }

        [StringLength(255)]
        public string AnhDaiDien { get; set; }

        public bool LaSanPhamMoi { get; set; }

        public int LuotBan { get; set; }

        public bool TrangThai { get; set; }

        public DateTime NgayTao { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietDonHang> ChiTietDonHang { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietGioHang> ChiTietGioHang { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DanhGia> DanhGia { get; set; }

        public virtual DanhMuc DanhMuc { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<HinhAnh> HinhAnh { get; set; }
    }
}
