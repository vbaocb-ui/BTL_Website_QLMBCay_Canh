namespace BOTANICA_Web.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiaChiGiaoHang")]
    public partial class DiaChiGiaoHang
    {
        [Key]
        public int MaDiaChi { get; set; }

        public int MaTaiKhoan { get; set; }

        [Required]
        [StringLength(100)]
        public string TenNguoiNhan { get; set; }

        [Required]
        [StringLength(15)]
        public string SoDienThoaiNhan { get; set; }

        [Required]
        [StringLength(255)]
        public string DiaChiChiTiet { get; set; }

        public bool MacDinh { get; set; }

        public virtual TaiKhoan TaiKhoan { get; set; }
    }
}
