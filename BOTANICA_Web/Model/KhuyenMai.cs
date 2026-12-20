namespace BOTANICA_Web.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("KhuyenMai")]
    public partial class KhuyenMai
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public KhuyenMai()
        {
            DonHang = new HashSet<DonHang>();
        }

        [Key]
        public int MaKhuyenMai { get; set; }

        [Required]
        [StringLength(30)]
        public string MaCode { get; set; }

        [Required]
        [StringLength(150)]
        public string TenChuongTrinh { get; set; }

        [Required]
        [StringLength(20)]
        public string LoaiGiam { get; set; }

        public decimal GiaTriGiam { get; set; }

        public decimal DonToiThieu { get; set; }

        public int SoLuongMa { get; set; }

        public int DaSuDung { get; set; }

        public DateTime NgayBatDau { get; set; }

        public DateTime NgayKetThuc { get; set; }

        public bool TrangThai { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DonHang> DonHang { get; set; }
    }
}
