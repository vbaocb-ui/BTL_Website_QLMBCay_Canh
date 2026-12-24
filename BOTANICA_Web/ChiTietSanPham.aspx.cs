using System;
using System.Linq;
using System.Web.UI.WebControls;
using BOTANICA_Web.Helpers;
using BOTANICA_Web.Model;

namespace BOTANICA_Web
{
    public partial class ProductDetail : System.Web.UI.Page
    {
        private int ProductId => int.TryParse(Request.QueryString["id"], out int id) ? id : 0;
        private int CurrentUserId => Session["MaTaiKhoan"] != null ? Convert.ToInt32(Session["MaTaiKhoan"]) : 0;

        /// <summary>Tải chi tiết sản phẩm và cập nhật số lượng giỏ hàng trên header.</summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDetail();
            }
            lblCartCount.Text = CartHelper.GetCartCount().ToString();
        }

        /// <summary>Truy vấn và hiển thị thông tin sản phẩm, thư viện ảnh, đánh giá và sản phẩm liên quan.</summary>
        private void LoadDetail()
        {
            if (ProductId <= 0)
            {
                pnlDetail.Visible = false;
                pnlNotFound.Visible = true;
                return;
            }

            var replies = AppDataStore.GetReviewRepliesMap();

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
                        dg.MaDanhGia,
                        dg.MaTaiKhoan,
                        dg.TaiKhoan.HoTen,
                        dg.SoSao,
                        dg.NhanXet,
                        dg.NgayDanhGia
                    })
                    .ToList()
                    .Select(dg => new
                    {
                        dg.MaDanhGia,
                        dg.HoTen,
                        dg.SoSao,
                        dg.NhanXet,
                        dg.NgayDanhGia,
                        IsMine = (CurrentUserId > 0 && dg.MaTaiKhoan == CurrentUserId),
                        AdminReply = replies.ContainsKey(dg.MaDanhGia) ? replies[dg.MaDanhGia].ReplyText : ""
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

        /// <summary>Thêm sản phẩm hiện tại (kèm số lượng và tùy chọn chậu) vào giỏ hàng.</summary>
        private bool AddCurrentProductToCart(out int addedQty)
        {
            addedQty = 0;
            if (!int.TryParse(txtQty.Text.Trim(), out int qty) || qty <= 0) qty = 1;

            using (var db = new ModelCayCanh())
            {
                var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == ProductId && p.TrangThai);
                if (sp == null || sp.SoLuong <= 0)
                {
                    lblCartMsg.CssClass = "small text-danger d-block mt-2";
                    lblCartMsg.Text = "Sản phẩm tạm hết hàng.";
                    return false;
                }

                qty = Math.Min(qty, sp.SoLuong);
                CartHelper.AddOrUpdateCartItem(ProductId, qty);

                if (ddlVariant.SelectedIndex > 0)
                    Session["CartVariantNote"] = $"{sp.TenSanPham}: {ddlVariant.SelectedValue}";

                addedQty = qty;
                lblCartCount.Text = CartHelper.GetCartCount().ToString();
                return true;
            }
        }

        /// <summary>Xử lý nút Thêm vào giỏ hàng.</summary>
        protected void btnAddCart_Click(object sender, EventArgs e)
        {
            if (AddCurrentProductToCart(out int qty))
            {
                lblCartMsg.CssClass = "small text-success d-block mt-2";
                lblCartMsg.Text = $"Đã thêm {qty} sản phẩm ({ddlVariant.SelectedValue}) vào giỏ hàng!";
            }
        }

        /// <summary>Thêm sản phẩm vào giỏ và chuyển thẳng sang trang Giỏ hàng/Thanh toán.</summary>
        protected void btnBuyNow_Click(object sender, EventArgs e)
        {
            if (AddCurrentProductToCart(out _))
                Response.Redirect("GioHang_ThanhToan.aspx");
        }

        /// <summary>Gửi mới hoặc cập nhật đánh giá sản phẩm (yêu cầu đã mua và hoàn thành đơn hàng).</summary>
        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            if (CurrentUserId <= 0)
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

            byte stars = byte.Parse(ddlStars.SelectedValue);

            using (var db = new ModelCayCanh())
            {
                if (int.TryParse(hfEditReviewId.Value, out int editId) && editId > 0)
                {
                    var dg = db.DanhGia.FirstOrDefault(r => r.MaDanhGia == editId && r.MaTaiKhoan == CurrentUserId);
                    if (dg != null)
                    {
                        dg.SoSao = stars;
                        dg.NhanXet = txtComment.Text.Trim();
                        dg.NgayDanhGia = DateTime.Now;
                        db.SaveChanges();
                        lblReviewMsg.CssClass = "small text-success d-block mt-2";
                        lblReviewMsg.Text = "Đã cập nhật đánh giá của bạn!";
                    }
                    hfEditReviewId.Value = string.Empty;
                    btnSubmitReview.Text = "Gửi đánh giá";
                    btnCancelEditReview.Visible = false;
                }
                else
                {
                    bool hasPurchased = db.DonHang.Any(d =>
                        d.MaTaiKhoan == CurrentUserId &&
                        d.TrangThai == "Đã hoàn thành" &&
                        d.ChiTietDonHang.Any(ct => ct.MaSanPham == ProductId));

                    if (!hasPurchased)
                    {
                        lblReviewMsg.CssClass = "small text-danger d-block mt-2";
                        lblReviewMsg.Text = "Chỉ khách hàng đã mua và hoàn thành đơn hàng chứa sản phẩm này mới có thể đánh giá.";
                        return;
                    }

                    db.DanhGia.Add(new DanhGia
                    {
                        MaTaiKhoan = CurrentUserId,
                        MaSanPham = ProductId,
                        SoSao = stars,
                        NhanXet = txtComment.Text.Trim(),
                        NgayDanhGia = DateTime.Now,
                        TrangThaiHienThi = true
                    });
                    db.SaveChanges();
                    lblReviewMsg.CssClass = "small text-success d-block mt-2";
                    lblReviewMsg.Text = "Cảm ơn bạn đã gửi đánh giá!";
                }
            }

            txtComment.Text = string.Empty;
            LoadDetail();
        }

        /// <summary>Hủy chế độ sửa đánh giá đang chọn.</summary>
        protected void btnCancelEditReview_Click(object sender, EventArgs e)
        {
            hfEditReviewId.Value = string.Empty;
            txtComment.Text = string.Empty;
            btnSubmitReview.Text = "Gửi đánh giá";
            btnCancelEditReview.Visible = false;
        }

        /// <summary>Xử lý nút Sửa hoặc Xóa đánh giá của chính khách hàng đang đăng nhập.</summary>
        protected void rptReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (CurrentUserId <= 0 || !int.TryParse(e.CommandArgument.ToString(), out int reviewId)) return;

            using (var db = new ModelCayCanh())
            {
                var dg = db.DanhGia.FirstOrDefault(r => r.MaDanhGia == reviewId && r.MaTaiKhoan == CurrentUserId);
                if (dg == null) return;

                if (e.CommandName == "EditMyReview")
                {
                    hfEditReviewId.Value = dg.MaDanhGia.ToString();
                    ddlStars.SelectedValue = dg.SoSao.ToString();
                    txtComment.Text = dg.NhanXet;
                    btnSubmitReview.Text = "Lưu sửa";
                    btnCancelEditReview.Visible = true;
                    return;
                }
                else if (e.CommandName == "DeleteMyReview")
                {
                    db.DanhGia.Remove(dg);
                    db.SaveChanges();
                    AppDataStore.SaveReviewReply(reviewId, "Admin", string.Empty);
                    lblReviewMsg.CssClass = "small text-success d-block mt-2";
                    lblReviewMsg.Text = "Đã xóa đánh giá của bạn.";
                }
            }
            LoadDetail();
        }
    }
}
