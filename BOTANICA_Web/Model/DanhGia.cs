namespace BOTANICA_Web.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DanhGia")]
    public partial class DanhGia
    {
        [Key]
        public int MaDanhGia { get; set; }

        public int MaTaiKhoan { get; set; }

        public int MaSanPham { get; set; }

        public byte SoSao { get; set; }

        [StringLength(1000)]
        public string NhanXet { get; set; }

        public DateTime NgayDanhGia { get; set; }

        public bool TrangThaiHienThi { get; set; }

        public virtual SanPham SanPham { get; set; }

        public virtual TaiKhoan TaiKhoan { get; set; }
    }
}
