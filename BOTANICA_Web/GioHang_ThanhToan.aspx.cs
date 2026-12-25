using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using BOTANICA_Web.Helpers;
using BOTANICA_Web.Model;

namespace BOTANICA_Web
{
    public partial class Cart : System.Web.UI.Page
    {
        private int? AppliedPromoId
        {
            get => ViewState["AppliedPromoId"] as int?;
            set => ViewState["AppliedPromoId"] = value;
        }

        /// <summary>Khởi tạo trang giỏ hàng: điền tên mặc định, sổ địa chỉ, mã khuyến mãi và danh sách sản phẩm trong giỏ.</summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["HoTen"] != null)
                    txtReceiverName.Text = Session["HoTen"].ToString();
                if (Session["CartVariantNote"] != null)
                {
                    txtOrderNote.Text = Session["CartVariantNote"].ToString();
                    Session.Remove("CartVariantNote");
                }

                LoadSavedAddresses();
                LoadAvailablePromos();
                BindCart();
            }
        }

        /// <summary>Hiển thị thông báo lỗi hoặc thành công trên trang giỏ hàng.</summary>
        private void ShowAlert(string msg, bool ok)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = ok ? "alert alert-success py-2 small" : "alert alert-danger py-2 small";
            lblAlert.Text = msg;
        }

        /// <summary>Tải danh sách địa chỉ giao hàng đã lưu của khách hàng đang đăng nhập.</summary>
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

        /// <summary>Điền thông tin người nhận khi khách chọn một địa chỉ từ sổ địa chỉ và tính lại phí ship.</summary>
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
                        BindCart();
                    }
                }
            }
        }

        /// <summary>Tính lại phí vận chuyển khi khách thay đổi địa chỉ giao hàng.</summary>
        protected void txtReceiverAddress_TextChanged(object sender, EventArgs e)
        {
            BindCart();
        }

        /// <summary>Xử lý tăng, giảm số lượng hoặc xóa sản phẩm trong bảng giỏ hàng.</summary>
        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int productId)) return;

            if (e.CommandName == "IncQty")
                CartHelper.AddOrUpdateCartItem(productId, 1);
            else if (e.CommandName == "DecQty")
                CartHelper.AddOrUpdateCartItem(productId, -1);
            else if (e.CommandName == "RemoveItem")
                CartHelper.RemoveCartItem(productId);

            BindCart();
        }

        /// <summary>Tính số tiền được giảm từ mã khuyến mãi đang áp dụng.</summary>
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

        /// <summary>Hiển thị lại giỏ hàng, tạm tính, tiền giảm, phí ship và tổng thanh toán.</summary>
        private void BindCart()
        {
            var cart = CartHelper.GetCurrentCart();
            gvCart.DataSource = cart;
            gvCart.DataBind();

            decimal subTotal = cart.Sum(x => x.ThanhTien);
            decimal discount = CalculateDiscount(subTotal);
            decimal shipFee = CartHelper.CalculateShippingFee(subTotal, txtReceiverAddress.Text);
            decimal total = Math.Max(0, subTotal - discount + shipFee);

            lblSubTotal.Text = string.Format("{0:N0}đ", subTotal);
            lblDiscount.Text = string.Format("-{0:N0}đ", discount);
            lblShipFee.Text = string.Format("{0:N0}đ", shipFee);
            lblTotal.Text = string.Format("{0:N0}đ", total);
        }

        /// <summary>Tải danh sách mã khuyến mãi đang hoạt động và còn lượt sử dụng.</summary>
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

        /// <summary>Chọn nhanh mã khuyến mãi từ danh sách gợi ý để áp dụng vào giỏ hàng.</summary>
        protected void rptAvailablePromos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "UsePromo")
            {
                txtPromoCode.Text = e.CommandArgument.ToString();
                btnApplyPromo_Click(btnApplyPromo, EventArgs.Empty);
            }
        }

        /// <summary>Kiểm tra và áp dụng mã khuyến mãi do khách hàng nhập.</summary>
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

            var cart = CartHelper.GetCurrentCart();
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

        /// <summary>Tạo đơn hàng, trừ tồn kho, lưu thanh toán và xóa giỏ hàng trong một transaction SQL.</summary>
        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            if (Session["MaTaiKhoan"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=GioHang_ThanhToan.aspx");
                return;
            }

            var cart = CartHelper.GetCurrentCart();
            if (!cart.Any())
            {
                ShowAlert("Giỏ hàng đang trống.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtReceiverName.Text) ||
                string.IsNullOrWhiteSpace(txtReceiverPhone.Text) ||
                string.IsNullOrWhiteSpace(txtReceiverAddress.Text))
            {
                ShowAlert("Vui lòng nhập đầy đủ Tên, Số điện thoại và Địa chỉ nhận hàng.", false);
                return;
            }

            if (!ValidationHelper.IsValidPhone(txtReceiverPhone.Text))
            {
                ShowAlert(ValidationHelper.PhoneErrorMessage, false);
                return;
            }

            int maTk = Convert.ToInt32(Session["MaTaiKhoan"]);
            decimal subTotal = cart.Sum(x => x.ThanhTien);
            decimal discount = CalculateDiscount(subTotal);
            decimal shipFee = CartHelper.CalculateShippingFee(subTotal, txtReceiverAddress.Text);
            decimal total = Math.Max(0, subTotal - discount + shipFee);

            using (var db = new ModelCayCanh())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var dh = new DonHang
                    {
                        MaTaiKhoan = maTk,
                        MaKhuyenMai = AppliedPromoId,
                        TenNguoiNhan = txtReceiverName.Text.Trim(),
                        SoDienThoaiGiao = txtReceiverPhone.Text.Trim(),
                        DiaChiGiao = txtReceiverAddress.Text.Trim(),
                        GhiChu = txtOrderNote.Text.Trim(),
                        TamTinh = subTotal,
                        TienGiam = discount,
                        PhiVanChuyen = shipFee,
                        TongTien = total,
                        TrangThai = "Chờ xác nhận",
                        NgayDat = DateTime.Now
                    };
                    db.DonHang.Add(dh);
                    db.SaveChanges();

                    foreach (var item in cart)
                    {
                        db.ChiTietDonHang.Add(new ChiTietDonHang
                        {
                            MaDonHang = dh.MaDonHang,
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
                        MaDonHang = dh.MaDonHang,
                        PhuongThuc = ddlPayment.SelectedValue,
                        SoTien = total,
                        TrangThaiThanhToan = "Chưa thanh toán"
                    });

                    var gh = db.GioHang.FirstOrDefault(g => g.MaTaiKhoan == maTk);
                    if (gh != null)
                    {
                        var details = db.ChiTietGioHang.Where(c => c.MaGioHang == gh.MaGioHang).ToList();
                        db.ChiTietGioHang.RemoveRange(details);
                    }

                    db.SaveChanges();
                    tran.Commit();

                    CartHelper.SetSessionCart(new List<CartItem>());
                    AppliedPromoId = null;
                    txtPromoCode.Text = string.Empty;
                    txtOrderNote.Text = string.Empty;
                    BindCart();
                    LoadAvailablePromos();

                    ShowAlert($"Đặt hàng thành công! Mã đơn hàng #{dh.MaDonHang}.", true);

                    if (ddlPayment.SelectedValue != "Thanh toán khi nhận hàng (COD)")
                    {
                        pnlOnlineGateway.Visible = true;
                        hfCreatedOrderId.Value = dh.MaDonHang.ToString();
                        lblPayOrderId.Text = dh.MaDonHang.ToString();
                        lblPayCode.Text = dh.MaDonHang.ToString();
                        lblPayAmount.Text = string.Format("{0:N0}đ", total);
                    }
                    else
                    {
                        pnlOnlineGateway.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    ShowAlert("Lỗi đặt hàng: " + ex.Message, false);
                }
            }
        }

        /// <summary>Xác nhận thanh toán trực tuyến và cập nhật trạng thái Đã thanh toán kèm mã giao dịch.</summary>
        protected void btnConfirmOnlinePay_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfCreatedOrderId.Value, out int orderId) || orderId <= 0) return;
            using (var db = new ModelCayCanh())
            {
                var tt = db.ThanhToan.FirstOrDefault(t => t.MaDonHang == orderId);
                if (tt != null)
                {
                    tt.TrangThaiThanhToan = "Đã thanh toán";
                    tt.MaGiaoDich = "VNPAY-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    tt.NgayThanhToan = DateTime.Now;
                    db.SaveChanges();
                    pnlOnlineGateway.Visible = false;
                    ShowAlert($"Thanh toán trực tuyến thành công cho đơn #{orderId} (Mã GD: {tt.MaGiaoDich}).", true);
                }
            }
        }
    }
}
