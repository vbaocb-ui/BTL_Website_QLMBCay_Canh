using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using BOTANICA_Web.Model;

namespace BOTANICA_Web
{
    [Serializable]
    public class CartItem
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien => GiaBan * SoLuong;
    }

    public partial class Default : System.Web.UI.Page
    {
        private const int PageSize = 6;

        private int CurrentPage
        {
            get => ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            set => ViewState["CurrentPage"] = value;
        }

        private int? AppliedPromoId
        {
            get => ViewState["AppliedPromoId"] as int?;
            set => ViewState["AppliedPromoId"] = value;
        }

        private List<CartItem> SessionCart
        {
            get
            {
                if (Session["Cart"] == null)
                    Session["Cart"] = new List<CartItem>();
                return (List<CartItem>)Session["Cart"];
            }
            set => Session["Cart"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UpdateAuthUI();
                if (CheckSqlConnection())
                {
                    LoadCategories();
                    LoadSavedAddresses();
                    LoadAvailablePromos();
                    LoadProducts();
                    BindCart();
                }
            }
        }

        private bool CheckSqlConnection()
        {
            try
            {
                using (var db = new ModelCayCanh())
                {
                    db.Database.Connection.Open();
                    pnlError.Visible = false;
                    return true;
                }
            }
            catch (Exception ex)
            {
                pnlError.Visible = true;
                lblError.Text = ex.Message + " — Hãy kiểm tra chuỗi kết nối trong Web.config.";
                return false;
            }
        }

        protected void btnToggleCart_Click(object sender, EventArgs e)
        {
            bool show = !pnlCartSection.Visible;
            pnlCartSection.Visible = show;
            productGridCol.Attributes["class"] = show ? "col-lg-8" : "col-12";
        }

        protected void btnCloseCart_Click(object sender, EventArgs e)
        {
            pnlCartSection.Visible = false;
            productGridCol.Attributes["class"] = "col-12";
        }

        private void UpdateAuthUI()
        {
            if (Session["TenDangNhap"] != null)
            {
                lblUser.Text = "Xin chào, <strong>" + Server.HtmlEncode(Session["HoTen"]?.ToString()) + "</strong>";
                lnkLogin.Visible = false;
                lnkProfile.Visible = true;
                btnLogout.Visible = true;
                lnkAdmin.Visible = string.Equals(Session["VaiTro"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase);

                if (string.IsNullOrWhiteSpace(txtReceiverName.Text))
                    txtReceiverName.Text = Session["HoTen"]?.ToString();
            }
            else
            {
                lblUser.Text = string.Empty;
                lnkLogin.Visible = true;
                lnkProfile.Visible = false;
                btnLogout.Visible = false;
                lnkAdmin.Visible = false;
            }
        }

        private void LoadCategories()
        {
            using (var db = new ModelCayCanh())
            {
                ddlCategory.DataSource = db.DanhMuc
                    .Where(dm => dm.TrangThai)
                    .OrderBy(dm => dm.MaDanhMuc)
                    .Select(dm => new { dm.MaDanhMuc, dm.TenDanhMuc })
                    .ToList();
                ddlCategory.DataTextField = "TenDanhMuc";
                ddlCategory.DataValueField = "MaDanhMuc";
                ddlCategory.DataBind();
                ddlCategory.Items.Insert(0, new ListItem("Tất cả danh mục", "0"));
            }
        }

        private void LoadSavedAddresses()
        {
            if (Session["MaTaiKhoan"] == null) return;
            int maTk = Convert.ToInt32(Session["MaTaiKhoan"]);

            using (var db = new ModelCayCanh())
            {
                var addrs = db.DiaChiGiaoHang
                    .Where(d => d.MaTaiKhoan == maTk)
                    .OrderByDescending(d => d.MacDinh)
                    .ToList();

                if (addrs.Any())
                {
                    ddlSavedAddress.Visible = true;
                    ddlSavedAddress.DataSource = addrs.Select(a => new
                    {
                        a.MaDiaChi,
                        Display = $"{a.TenNguoiNhan} - {a.SoDienThoaiNhan} ({a.DiaChiChiTiet})"
                    }).ToList();
                    ddlSavedAddress.DataTextField = "Display";
                    ddlSavedAddress.DataValueField = "MaDiaChi";
                    ddlSavedAddress.DataBind();
                    ddlSavedAddress.Items.Insert(0, new ListItem("-- Chọn từ sổ địa chỉ --", "0"));

                    var def = addrs.FirstOrDefault(a => a.MacDinh) ?? addrs.First();
                    txtReceiverName.Text = def.TenNguoiNhan;
                    txtReceiverPhone.Text = def.SoDienThoaiNhan;
                    txtReceiverAddress.Text = def.DiaChiChiTiet;
                }
            }
        }

        protected void ddlSavedAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(ddlSavedAddress.SelectedValue, out int addrId) && addrId > 0)
            {
                using (var db = new ModelCayCanh())
                {
                    var addr = db.DiaChiGiaoHang.FirstOrDefault(a => a.MaDiaChi == addrId);
                    if (addr != null)
                    {
                        txtReceiverName.Text = addr.TenNguoiNhan;
                        txtReceiverPhone.Text = addr.SoDienThoaiNhan;
                        txtReceiverAddress.Text = addr.DiaChiChiTiet;
                    }
                }
            }
        }

        private void LoadProducts()
        {
            using (var db = new ModelCayCanh())
            {
                var query = db.SanPham.Where(sp => sp.TrangThai);

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    string keyword = txtSearch.Text.Trim();
                    query = query.Where(sp => sp.TenSanPham.Contains(keyword));
                }

                if (int.TryParse(ddlCategory.SelectedValue, out int catId) && catId > 0)
                    query = query.Where(sp => sp.MaDanhMuc == catId);

                if (decimal.TryParse(txtMinPrice.Text.Trim(), out decimal minP))
                    query = query.Where(sp => sp.GiaBan >= minP);

                if (decimal.TryParse(txtMaxPrice.Text.Trim(), out decimal maxP))
                    query = query.Where(sp => sp.GiaBan <= maxP);

                switch (ddlSort.SelectedValue)
                {
                    case "newest":
                        query = query.OrderByDescending(sp => sp.NgayTao).ThenByDescending(sp => sp.MaSanPham);
                        break;
                    case "price_asc":
                        query = query.OrderBy(sp => sp.GiaBan);
                        break;
                    case "price_desc":
                        query = query.OrderByDescending(sp => sp.GiaBan);
                        break;
                    default:
                        query = query.OrderByDescending(sp => sp.LuotBan).ThenByDescending(sp => sp.MaSanPham);
                        break;
                }

                int totalItems = query.Count();
                int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
                if (CurrentPage > totalPages) CurrentPage = totalPages;
                if (CurrentPage < 1) CurrentPage = 1;

                rptProducts.DataSource = query
                    .Skip((CurrentPage - 1) * PageSize)
                    .Take(PageSize)
                    .Select(sp => new
                    {
                        sp.MaSanPham,
                        sp.TenSanPham,
                        sp.GiaBan,
                        sp.GiaGoc,
                        sp.SoLuong,
                        sp.AnhDaiDien,
                        sp.LaSanPhamMoi,
                        sp.DanhMuc.TenDanhMuc,
                        ReviewCount = sp.DanhGia.Count(dg => dg.TrangThaiHienThi),
                        AvgStars = sp.DanhGia.Any(dg => dg.TrangThaiHienThi)
                            ? sp.DanhGia.Where(dg => dg.TrangThaiHienThi).Average(dg => (double)dg.SoSao)
                            : 0.0
                    })
                    .ToList();
                rptProducts.DataBind();

                lblTotalItems.Text = $"Tìm thấy {totalItems} sản phẩm";
                lblPageInfo.Text = $"Trang {CurrentPage} / {totalPages}";
                btnPrevPage.Enabled = CurrentPage > 1;
                btnNextPage.Enabled = CurrentPage < totalPages;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            CurrentPage = 1;
            LoadProducts();
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            LoadProducts();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            CurrentPage--;
            LoadProducts();
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            CurrentPage++;
            LoadProducts();
        }

        // ==================== GIỎ HÀNG (ĐỒNG BỘ SQL KHI ĐĂNG NHẬP) ====================
        private List<CartItem> GetCurrentCart()
        {
            if (Session["MaTaiKhoan"] == null)
                return SessionCart;

            int maTk = Convert.ToInt32(Session["MaTaiKhoan"]);
            using (var db = new ModelCayCanh())
            {
                var gh = db.GioHang.FirstOrDefault(g => g.MaTaiKhoan == maTk);
                if (gh == null) return new List<CartItem>();

                return db.ChiTietGioHang
                    .Where(ct => ct.MaGioHang == gh.MaGioHang)
                    .Select(ct => new CartItem
                    {
                        MaSanPham = ct.MaSanPham,
                        TenSanPham = ct.SanPham.TenSanPham,
                        GiaBan = ct.SanPham.GiaBan,
                        SoLuong = ct.SoLuong
                    })
                    .ToList();
            }
        }

        private void AddOrUpdateCartItem(int productId, int delta)
        {
            using (var db = new ModelCayCanh())
            {
                var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == productId && p.TrangThai);
                if (sp == null) return;

                if (Session["MaTaiKhoan"] == null)
                {
                    var cart = SessionCart;
                    var existing = cart.FirstOrDefault(x => x.MaSanPham == productId);
                    if (existing != null)
                    {
                        int nextQty = existing.SoLuong + delta;
                        if (nextQty <= 0)
                            cart.Remove(existing);
                        else if (nextQty <= sp.SoLuong)
                            existing.SoLuong = nextQty;
                    }
                    else if (delta > 0 && sp.SoLuong > 0)
                    {
                        cart.Add(new CartItem
                        {
                            MaSanPham = sp.MaSanPham,
                            TenSanPham = sp.TenSanPham,
                            GiaBan = sp.GiaBan,
                            SoLuong = 1
                        });
                    }
                    SessionCart = cart;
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

                    var ct = db.ChiTietGioHang.FirstOrDefault(c => c.MaGioHang == gh.MaGioHang && c.MaSanPham == productId);
                    if (ct != null)
                    {
                        int nextQty = ct.SoLuong + delta;
                        if (nextQty <= 0)
                            db.ChiTietGioHang.Remove(ct);
                        else if (nextQty <= sp.SoLuong)
                            ct.SoLuong = nextQty;
                    }
                    else if (delta > 0 && sp.SoLuong > 0)
                    {
                        db.ChiTietGioHang.Add(new ChiTietGioHang
                        {
                            MaGioHang = gh.MaGioHang,
                            MaSanPham = productId,
                            SoLuong = 1,
                            NgayThem = DateTime.Now
                        });
                    }
                    gh.NgayCapNhat = DateTime.Now;
                    db.SaveChanges();
                }
            }
        }

        private void RemoveCartItem(int productId)
        {
            if (Session["MaTaiKhoan"] == null)
            {
                var cart = SessionCart;
                cart.RemoveAll(x => x.MaSanPham == productId);
                SessionCart = cart;
            }
            else
            {
                int maTk = Convert.ToInt32(Session["MaTaiKhoan"]);
                using (var db = new ModelCayCanh())
                {
                    var gh = db.GioHang.FirstOrDefault(g => g.MaTaiKhoan == maTk);
                    if (gh != null)
                    {
                        var ct = db.ChiTietGioHang.FirstOrDefault(c => c.MaGioHang == gh.MaGioHang && c.MaSanPham == productId);
                        if (ct != null)
                        {
                            db.ChiTietGioHang.Remove(ct);
                            db.SaveChanges();
                        }
                    }
                }
            }
        }

        protected void rptProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart" && int.TryParse(e.CommandArgument.ToString(), out int productId))
            {
                AddOrUpdateCartItem(productId, 1);
                BindCart();
            }
        }

        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int productId)) return;

            if (e.CommandName == "IncQty")
                AddOrUpdateCartItem(productId, 1);
            else if (e.CommandName == "DecQty")
                AddOrUpdateCartItem(productId, -1);
            else if (e.CommandName == "RemoveItem")
                RemoveCartItem(productId);

            BindCart();
        }

        private decimal CalculateDiscount(decimal subTotal)
        {
            if (!AppliedPromoId.HasValue) return 0;

            using (var db = new ModelCayCanh())
            {
                var km = db.KhuyenMai.FirstOrDefault(k => k.MaKhuyenMai == AppliedPromoId.Value);
                if (km == null || !km.TrangThai || DateTime.Now < km.NgayBatDau || DateTime.Now > km.NgayKetThuc || km.DaSuDung >= km.SoLuongMa || subTotal < km.DonToiThieu)
                {
                    AppliedPromoId = null;
                    return 0;
                }

                decimal discount = km.LoaiGiam == "PhanTram"
                    ? Math.Round(subTotal * km.GiaTriGiam / 100m, 0)
                    : km.GiaTriGiam;

                return Math.Min(subTotal, discount);
            }
        }

        private void BindCart()
        {
            var cart = GetCurrentCart();
            gvCart.DataSource = cart;
            gvCart.DataBind();

            decimal subTotal = cart.Sum(x => x.ThanhTien);
            decimal discount = CalculateDiscount(subTotal);
            decimal total = Math.Max(0, subTotal - discount);

            lblSubTotal.Text = string.Format("{0:N0}đ", subTotal);
            lblDiscount.Text = string.Format("-{0:N0}đ", discount);
            lblCartTotal.Text = string.Format("{0:N0}đ", total);
            lblCartCountBadge.Text = cart.Sum(x => x.SoLuong).ToString();
        }

        private void LoadAvailablePromos()
        {
            using (var db = new ModelCayCanh())
            {
                var now = DateTime.Now;
                var promos = db.KhuyenMai
                    .Where(k => k.TrangThai && k.NgayBatDau <= now && k.NgayKetThuc >= now && k.DaSuDung < k.SoLuongMa)
                    .OrderByDescending(k => k.GiaTriGiam)
                    .ToList()
                    .Select(k => new
                    {
                        k.MaCode,
                        MoTaNgan = k.LoaiGiam == "PhanTram"
                            ? $"Giảm {k.GiaTriGiam:0}% (đơn từ {k.DonToiThieu:N0}đ)"
                            : $"Giảm {k.GiaTriGiam:N0}đ (đơn từ {k.DonToiThieu:N0}đ)"
                    })
                    .ToList();

                pnlAvailablePromos.Visible = promos.Any();
                rptAvailablePromos.DataSource = promos;
                rptAvailablePromos.DataBind();
            }
        }

        protected void rptAvailablePromos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "UsePromo")
            {
                txtPromoCode.Text = e.CommandArgument.ToString();
                btnApplyPromo_Click(btnApplyPromo, EventArgs.Empty);
            }
        }

        protected void btnApplyPromo_Click(object sender, EventArgs e)
        {
            string code = txtPromoCode.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(code))
            {
                AppliedPromoId = null;
                lblPromoMsg.Text = string.Empty;
                BindCart();
                return;
            }

            var cart = GetCurrentCart();
            decimal subTotal = cart.Sum(x => x.ThanhTien);

            using (var db = new ModelCayCanh())
            {
                var km = db.KhuyenMai.FirstOrDefault(k => k.MaCode == code && k.TrangThai);
                if (km == null || DateTime.Now < km.NgayBatDau || DateTime.Now > km.NgayKetThuc || km.DaSuDung >= km.SoLuongMa)
                {
                    AppliedPromoId = null;
                    lblPromoMsg.CssClass = "small text-danger d-block mb-2";
                    lblPromoMsg.Text = "Mã giảm giá không hợp lệ hoặc đã hết hạn.";
                }
                else if (subTotal < km.DonToiThieu)
                {
                    AppliedPromoId = null;
                    lblPromoMsg.CssClass = "small text-danger d-block mb-2";
                    lblPromoMsg.Text = $"Đơn hàng tối thiểu {km.DonToiThieu:N0}đ để áp dụng mã này.";
                }
                else
                {
                    AppliedPromoId = km.MaKhuyenMai;
                    lblPromoMsg.CssClass = "small text-success d-block mb-2";
                    lblPromoMsg.Text = $"Đã áp dụng mã {km.MaCode}: {km.TenChuongTrinh}";
                }
            }
            BindCart();
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            var cart = GetCurrentCart();
            if (cart.Count == 0)
            {
                pnlError.Visible = true;
                lblError.Text = "Giỏ hàng đang trống. Vui lòng chọn sản phẩm trước khi đặt hàng.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtReceiverName.Text) ||
                string.IsNullOrWhiteSpace(txtReceiverPhone.Text) ||
                string.IsNullOrWhiteSpace(txtReceiverAddress.Text))
            {
                pnlError.Visible = true;
                lblError.Text = "Vui lòng nhập đầy đủ tên, số điện thoại và địa chỉ người nhận.";
                return;
            }

            int maTaiKhoan = Session["MaTaiKhoan"] != null ? Convert.ToInt32(Session["MaTaiKhoan"]) : 2;
            decimal subTotal = cart.Sum(x => x.ThanhTien);
            decimal discount = CalculateDiscount(subTotal);
            decimal total = Math.Max(0, subTotal - discount);

            using (var db = new ModelCayCanh())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var donHang = new DonHang
                    {
                        MaTaiKhoan = maTaiKhoan,
                        MaKhuyenMai = AppliedPromoId,
                        TenNguoiNhan = txtReceiverName.Text.Trim(),
                        SoDienThoaiGiao = txtReceiverPhone.Text.Trim(),
                        DiaChiGiao = txtReceiverAddress.Text.Trim(),
                        GhiChu = txtOrderNote.Text.Trim(),
                        TamTinh = subTotal,
                        TienGiam = discount,
                        PhiVanChuyen = 0,
                        TongTien = total,
                        TrangThai = "Chờ xác nhận",
                        NgayDat = DateTime.Now
                    };
                    db.DonHang.Add(donHang);
                    db.SaveChanges();

                    foreach (var item in cart)
                    {
                        db.ChiTietDonHang.Add(new ChiTietDonHang
                        {
                            MaDonHang = donHang.MaDonHang,
                            MaSanPham = item.MaSanPham,
                            SoLuong = item.SoLuong,
                            DonGia = item.GiaBan
                        });

                        var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == item.MaSanPham && p.SoLuong >= item.SoLuong);
                        if (sp == null)
                            throw new Exception($"Sản phẩm '{item.TenSanPham}' không đủ số lượng tồn kho.");

                        sp.SoLuong -= item.SoLuong;
                        sp.LuotBan += item.SoLuong;
                    }

                    if (AppliedPromoId.HasValue)
                    {
                        var km = db.KhuyenMai.FirstOrDefault(k => k.MaKhuyenMai == AppliedPromoId.Value);
                        if (km != null) km.DaSuDung += 1;
                    }

                    db.ThanhToan.Add(new ThanhToan
                    {
                        MaDonHang = donHang.MaDonHang,
                        PhuongThuc = ddlPayment.SelectedValue,
                        SoTien = total,
                        TrangThaiThanhToan = "Chưa thanh toán"
                    });

                    if (Session["MaTaiKhoan"] != null)
                    {
                        var gh = db.GioHang.FirstOrDefault(g => g.MaTaiKhoan == maTaiKhoan);
                        if (gh != null)
                        {
                            var details = db.ChiTietGioHang.Where(c => c.MaGioHang == gh.MaGioHang).ToList();
                            db.ChiTietGioHang.RemoveRange(details);
                        }
                    }

                    db.SaveChanges();
                    tran.Commit();

                    SessionCart = new List<CartItem>();
                    AppliedPromoId = null;
                    txtPromoCode.Text = string.Empty;
                    txtOrderNote.Text = string.Empty;
                    lblPromoMsg.Text = string.Empty;
                    BindCart();
                    LoadAvailablePromos();
                    LoadProducts();
                    pnlError.Visible = false;
                    pnlSuccess.Visible = true;
                    lblSuccess.Text = $"Đặt hàng thành công! Mã đơn hàng #{donHang.MaDonHang} đã được lưu vào SQL Server.";

                    if (ddlPayment.SelectedValue != "Thanh toán khi nhận hàng (COD)")
                    {
                        pnlPaymentGuide.Visible = true;
                        lblPayMethodTitle.Text = ddlPayment.SelectedValue;
                        lblPayAmount.Text = string.Format("{0:N0}đ", total);
                        lblPayOrderCode.Text = donHang.MaDonHang.ToString();
                    }
                    else
                    {
                        pnlPaymentGuide.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    pnlError.Visible = true;
                    lblError.Text = "Lỗi khi lưu đơn hàng: " + ex.Message;
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Default.aspx");
        }
    }
}
