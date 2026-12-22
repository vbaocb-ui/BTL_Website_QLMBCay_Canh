using System;
using System.Collections.Generic;
using System.Linq;
using BOTANICA_Web.Model;

namespace BOTANICA_Web
{
    public partial class ProductDetail : System.Web.UI.Page
    {
        private int ProductId => int.TryParse(Request.QueryString["id"], out int id) ? id : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDetail();
            }
        }

        private void LoadDetail()
        {
            if (ProductId <= 0)
            {
                pnlDetail.Visible = false;
                pnlNotFound.Visible = true;
                return;
            }

            using (var db = new ModelCayCanh())
            {
                var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == ProductId && p.TrangThai);
                if (sp == null)
                {
                    pnlDetail.Visible = false;
                    pnlNotFound.Visible = true;
                    return;
                }

                lblCategory.Text = sp.DanhMuc.TenDanhMuc;
                lblName.Text = sp.TenSanPham;
                lblPrice.Text = string.Format("{0:N0}đ", sp.GiaBan);
                lblOriginalPrice.Text = sp.GiaGoc.HasValue ? string.Format("{0:N0}đ", sp.GiaGoc.Value) : string.Empty;
                lblSize.Text = string.IsNullOrWhiteSpace(sp.KichThuoc) ? "Đang cập nhật" : sp.KichThuoc;
                lblStock.Text = sp.SoLuong.ToString();
                lblSold.Text = sp.LuotBan.ToString();
                lblDesc.Text = string.IsNullOrWhiteSpace(sp.MoTa) ? "Đang cập nhật mô tả." : sp.MoTa;
                lblCare.Text = string.IsNullOrWhiteSpace(sp.HuongDanChamSoc) ? "Tưới nước vừa đủ, đặt nơi thoáng mát." : sp.HuongDanChamSoc;
                imgMain.ImageUrl = string.IsNullOrWhiteSpace(sp.AnhDaiDien) ? "images/kim-ngan.jpg" : sp.AnhDaiDien;

                rptGallery.DataSource = db.HinhAnh
                    .Where(h => h.MaSanPham == ProductId)
                    .Select(h => new { h.DuongDan, h.MoTaAnh })
                    .ToList();
                rptGallery.DataBind();

                var reviews = db.DanhGia
                    .Where(dg => dg.MaSanPham == ProductId && dg.TrangThaiHienThi)
                    .OrderByDescending(dg => dg.NgayDanhGia)
                    .Select(dg => new
                    {
                        dg.TaiKhoan.HoTen,
                        dg.SoSao,
                        dg.NhanXet,
                        dg.NgayDanhGia
                    })
                    .ToList();

                rptReviews.DataSource = reviews;
                rptReviews.DataBind();
                lblNoReviews.Visible = !reviews.Any();

                if (reviews.Any())
                {
                    double avg = reviews.Average(r => r.SoSao);
                    lblAvgRating.Text = $"★ {avg:0.0} / 5 ({reviews.Count} đánh giá)";
                }
                else
                {
                    lblAvgRating.Text = "Chưa có đánh giá";
                }

                var related = db.SanPham
                    .Where(p => p.TrangThai && p.MaDanhMuc == sp.MaDanhMuc && p.MaSanPham != ProductId)
                    .OrderByDescending(p => p.LuotBan)
                    .Take(4)
                    .Select(p => new
                    {
                        p.MaSanPham,
                        p.TenSanPham,
                        p.GiaBan,
                        p.AnhDaiDien
                    })
                    .ToList();

                pnlRelated.Visible = related.Any();
                rptRelated.DataSource = related;
                rptRelated.DataBind();
            }
        }

        protected void btnAddCart_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtQty.Text.Trim(), out int qty) || qty <= 0) qty = 1;

            using (var db = new ModelCayCanh())
            {
                var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == ProductId && p.TrangThai);
                if (sp == null || sp.SoLuong <= 0)
                {
                    lblCartMsg.CssClass = "small text-danger d-block mt-2";
                    lblCartMsg.Text = "Sản phẩm tạm hết hàng.";
                    return;
                }

                if (qty > sp.SoLuong) qty = sp.SoLuong;

                if (Session["MaTaiKhoan"] == null)
                {
                    var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
                    var existing = cart.FirstOrDefault(x => x.MaSanPham == ProductId);
                    if (existing != null)
                        existing.SoLuong = Math.Min(sp.SoLuong, existing.SoLuong + qty);
                    else
                        cart.Add(new CartItem
                        {
                            MaSanPham = sp.MaSanPham,
                            TenSanPham = sp.TenSanPham,
                            GiaBan = sp.GiaBan,
                            SoLuong = qty
                        });
                    Session["Cart"] = cart;
                }
                else
                {
                    int maTk = Convert.ToInt32(Session["MaTaiKhoan"]);
                    var gh = db.GioHang.FirstOrDefault(g => g.MaTaiKhoan == maTk);
                    if (gh == null)
                    {
                        gh = new GioHang { MaTaiKhoan = maTk, NgayCapNhat = DateTime.Now };
                        db.GioHang.Add(gh);
                        db.SaveChanges();
                    }

                    var ct = db.ChiTietGioHang.FirstOrDefault(c => c.MaGioHang == gh.MaGioHang && c.MaSanPham == ProductId);
                    if (ct != null)
                        ct.SoLuong = Math.Min(sp.SoLuong, ct.SoLuong + qty);
                    else
                        db.ChiTietGioHang.Add(new ChiTietGioHang
                        {
                            MaGioHang = gh.MaGioHang,
                            MaSanPham = ProductId,
                            SoLuong = qty,
                            NgayThem = DateTime.Now
                        });
                    gh.NgayCapNhat = DateTime.Now;
                    db.SaveChanges();
                }

                lblCartMsg.CssClass = "small text-success d-block mt-2";
                lblCartMsg.Text = $"Đã thêm {qty} sản phẩm vào giỏ hàng!";
            }
        }

        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            if (Session["MaTaiKhoan"] == null)
            {
                lblReviewMsg.CssClass = "small text-danger d-block mt-2";
                lblReviewMsg.Text = "Vui lòng đăng nhập để gửi đánh giá.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                lblReviewMsg.CssClass = "small text-danger d-block mt-2";
                lblReviewMsg.Text = "Vui lòng nhập nội dung nhận xét.";
                return;
            }

            int maTk = Convert.ToInt32(Session["MaTaiKhoan"]);
            byte stars = byte.Parse(ddlStars.SelectedValue);

            using (var db = new ModelCayCanh())
            {
                db.DanhGia.Add(new DanhGia
                {
                    MaTaiKhoan = maTk,
                    MaSanPham = ProductId,
                    SoSao = stars,
                    NhanXet = txtComment.Text.Trim(),
                    NgayDanhGia = DateTime.Now,
                    TrangThaiHienThi = true
                });
                db.SaveChanges();
            }

            txtComment.Text = string.Empty;
            lblReviewMsg.CssClass = "small text-success d-block mt-2";
            lblReviewMsg.Text = "Cảm ơn bạn đã gửi đánh giá!";
            LoadDetail();
        }
    }
}
