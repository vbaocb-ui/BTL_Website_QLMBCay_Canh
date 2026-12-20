namespace BOTANICA_Web.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HinhAnh")]
    public partial class HinhAnh
    {
        [Key]
        public int MaHinhAnh { get; set; }

        public int MaSanPham { get; set; }

        [Required]
        [StringLength(255)]
        public string DuongDan { get; set; }

        [StringLength(150)]
        public string MoTaAnh { get; set; }

        public bool LaAnhChinh { get; set; }

        public virtual SanPham SanPham { get; set; }
    }
}
