namespace BOTANICA_Web.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ChiTietGioHang")]
    public partial class ChiTietGioHang
    {
        [Key]
        public int MaChiTietGH { get; set; }

        public int MaGioHang { get; set; }

        public int MaSanPham { get; set; }

        public int SoLuong { get; set; }

        public DateTime NgayThem { get; set; }

        public virtual GioHang GioHang { get; set; }

        public virtual SanPham SanPham { get; set; }
    }
}
