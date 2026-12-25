using System;
using System.Linq;
using System.Web.UI.WebControls;
using BOTANICA_Web.Helpers;
using BOTANICA_Web.Model;

namespace BOTANICA_Web
{
    public partial class CustomerProfile : System.Web.UI.Page
    {
        private int CurrentUserId => Session["MaTaiKhoan"] != null ? Convert.ToInt32(Session["MaTaiKhoan"]) : 0;

        /// <summary>Kiểm tra đăng nhập và tải hồ sơ cá nhân, sổ địa chỉ, lịch sử đơn hàng.</summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentUserId <= 0)
            {
                Response.Redirect("Login.aspx?returnUrl=TaiKhoanCaNhan_LichSuDonHang.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
                LoadAddresses();
                LoadMyOrders();
            }
            lblCartCount.Text = CartHelper.GetCartCount().ToString();
        }

        /// <summary>Hiển thị thông báo kết quả thao tác trên trang tài khoản.</summary>
        private void ShowMsg(string msg, bool ok)
        {
            pnlMsg.Visible = true;
            pnlMsg.CssClass = ok ? "alert alert-success py-2 small" : "alert alert-danger py-2 small";
            lblMsg.Text = msg;
        }

        /// <summary>Tải thông tin cá nhân của tài khoản đang đăng nhập.</summary>
        private void LoadProfile()
        {
            using (var db = new ModelCayCanh())
            {
                var tk = db.TaiKhoan.FirstOrDefault(t => t.MaTaiKhoan == CurrentUserId);
                if (tk != null)
                {
                    txtHoTen.Text = tk.HoTen;
                    txtEmail.Text = tk.Email;
                    txtPhone.Text = tk.SoDienThoai;
                    txtAddress.Text = tk.DiaChi;
                }
            }
        }

        /// <summary>Lưu cập nhật họ tên, email, SĐT và địa chỉ mặc định.</summary>
        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            if (!ValidationHelper.IsValidPhone(txtPhone.Text))
            {
                ShowMsg(ValidationHelper.PhoneErrorMessage, false);
                return;
            }

            using (var db = new ModelCayCanh())
            {
                var tk = db.TaiKhoan.FirstOrDefault(t => t.MaTaiKhoan == CurrentUserId);
                if (tk != null)
                {
                    tk.HoTen = txtHoTen.Text.Trim();
                    tk.Email = txtEmail.Text.Trim();
                    tk.SoDienThoai = txtPhone.Text.Trim();
                    tk.DiaChi = txtAddress.Text.Trim();
                    db.SaveChanges();
                    Session["HoTen"] = tk.HoTen;
                    ShowMsg("Cập nhật thông tin cá nhân thành công!", true);
                }
            }
        }

        /// <summary>Kiểm tra mật khẩu cũ và cập nhật mật khẩu mới cho khách hàng.</summary>
        protected void btnChangePass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOldPass.Text) ||
                string.IsNullOrWhiteSpace(txtNewPass.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPass.Text))
            {
                ShowMsg("Vui lòng nhập đầy đủ mật khẩu hiện tại, mật khẩu mới và xác nhận mật khẩu mới.", false);
                return;
            }

            if (txtNewPass.Text.Trim() != txtConfirmPass.Text.Trim())
            {
                ShowMsg("Mật khẩu xác nhận không khớp.", false);
                return;
            }

            using (var db = new ModelCayCanh())
            {
                var tk = db.TaiKhoan.FirstOrDefault(t => t.MaTaiKhoan == CurrentUserId);
                if (tk == null || tk.MatKhau != txtOldPass.Text.Trim())
                {
                    ShowMsg("Mật khẩu hiện tại không đúng.", false);
                    return;
                }

                string newPass = txtNewPass.Text.Trim();
                string confirmPass = txtConfirmPass.Text.Trim();
                if (newPass == tk.MatKhau || confirmPass == tk.MatKhau)
                {
                    ShowMsg("Mật khẩu mới và xác nhận mật khẩu mới không được trùng với mật khẩu đang dùng.", false);
                    return;
                }

                tk.MatKhau = newPass;
                db.SaveChanges();
                ShowMsg("Đổi mật khẩu thành công!", true);
            }
        }

        /// <summary>Tải danh sách địa chỉ giao hàng trong sổ địa chỉ của khách.</summary>
        private void LoadAddresses()
        {
            using (var db = new ModelCayCanh())
            {
                gvAddresses.DataSource = db.DiaChiGiaoHang
                    .Where(d => d.MaTaiKhoan == CurrentUserId)
                    .OrderByDescending(d => d.MacDinh)
                    .ToList();
                gvAddresses.DataBind();
            }
        }

        /// <summary>Thêm địa chỉ giao hàng mới hoặc lưu địa chỉ đang chỉnh sửa.</summary>
        protected void btnAddAddress_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddrName.Text) ||
                string.IsNullOrWhiteSpace(txtAddrPhone.Text) ||
                string.IsNullOrWhiteSpace(txtAddrDetail.Text))
            {
                ShowMsg("Vui lòng nhập đầy đủ thông tin địa chỉ.", false);
                return;
            }

            if (!ValidationHelper.IsValidPhone(txtAddrPhone.Text))
            {
                ShowMsg(ValidationHelper.PhoneErrorMessage, false);
                return;
            }

            using (var db = new ModelCayCanh())
            {
                if (int.TryParse(hfAddrId.Value, out int editAddrId) && editAddrId > 0)
                {
                    var addr = db.DiaChiGiaoHang.FirstOrDefault(a => a.MaDiaChi == editAddrId && a.MaTaiKhoan == CurrentUserId);
                    if (addr != null)
                    {
                        addr.TenNguoiNhan = txtAddrName.Text.Trim();
                        addr.SoDienThoaiNhan = txtAddrPhone.Text.Trim();
                        addr.DiaChiChiTiet = txtAddrDetail.Text.Trim();
                        db.SaveChanges();
                        ShowMsg("Cập nhật địa chỉ thành công!", true);
                    }
                }
                else
                {
                    bool hasAny = db.DiaChiGiaoHang.Any(d => d.MaTaiKhoan == CurrentUserId);
                    db.DiaChiGiaoHang.Add(new DiaChiGiaoHang
                    {
                        MaTaiKhoan = CurrentUserId,
                        TenNguoiNhan = txtAddrName.Text.Trim(),
                        SoDienThoaiNhan = txtAddrPhone.Text.Trim(),
                        DiaChiChiTiet = txtAddrDetail.Text.Trim(),
                        MacDinh = !hasAny
                    });
                    db.SaveChanges();
                    ShowMsg("Đã thêm địa chỉ mới!", true);
                }
            }

            ResetAddrForm();
            LoadAddresses();
        }

        /// <summary>Đưa form sổ địa chỉ về trạng thái thêm mới.</summary>
        private void ResetAddrForm()
        {
            hfAddrId.Value = string.Empty;
            txtAddrName.Text = txtAddrPhone.Text = txtAddrDetail.Text = string.Empty;
            btnAddAddress.Text = "+ Thêm địa chỉ";
            btnCancelEditAddr.Visible = false;
        }

        /// <summary>Hủy chỉnh sửa địa chỉ giao hàng.</summary>
        protected void btnCancelEditAddr_Click(object sender, EventArgs e) => ResetAddrForm();

        /// <summary>Xử lý Sửa, Đặt mặc định hoặc Xóa một địa chỉ giao hàng.</summary>
        protected void gvAddresses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int addrId)) return;

            using (var db = new ModelCayCanh())
            {
                var addr = db.DiaChiGiaoHang.FirstOrDefault(a => a.MaDiaChi == addrId && a.MaTaiKhoan == CurrentUserId);
                if (addr == null) return;

                if (e.CommandName == "EditAddr")
                {
                    hfAddrId.Value = addr.MaDiaChi.ToString();
                    txtAddrName.Text = addr.TenNguoiNhan;
                    txtAddrPhone.Text = addr.SoDienThoaiNhan;
                    txtAddrDetail.Text = addr.DiaChiChiTiet;
                    btnAddAddress.Text = "Lưu địa chỉ";
                    btnCancelEditAddr.Visible = true;
                    return;
                }
                else if (e.CommandName == "SetDefault")
                {
                    var all = db.DiaChiGiaoHang.Where(a => a.MaTaiKhoan == CurrentUserId).ToList();
                    foreach (var a in all) a.MacDinh = (a.MaDiaChi == addrId);
                    db.SaveChanges();
                }
                else if (e.CommandName == "DeleteAddr")
                {
                    db.DiaChiGiaoHang.Remove(addr);
                    db.SaveChanges();
                }
            }
            LoadAddresses();
        }

        /// <summary>Tải danh sách đơn hàng của khách hàng theo bộ lọc trạng thái.</summary>
        private void LoadMyOrders()
        {
            using (var db = new ModelCayCanh())
            {
                var query = db.DonHang.Where(d => d.MaTaiKhoan == CurrentUserId);
                if (!string.IsNullOrEmpty(ddlFilterMyOrderStatus.SelectedValue))
                {
                    string st = ddlFilterMyOrderStatus.SelectedValue;
                    query = query.Where(d => d.TrangThai == st);
                }

                gvMyOrders.DataSource = query
                    .OrderByDescending(d => d.NgayDat)
                    .Select(d => new { d.MaDonHang, d.NgayDat, d.TenNguoiNhan, d.TongTien, d.TrangThai })
                    .ToList();
                gvMyOrders.DataBind();
            }
        }

        /// <summary>Lọc lại lịch sử đơn hàng khi thay đổi trạng thái.</summary>
        protected void ddlFilterMyOrderStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMyOrders();
        }

        /// <summary>Xử lý Xem chi tiết đơn hàng, Mua lại đơn cũ hoặc Hủy đơn (kèm hoàn tồn kho).</summary>
        protected void gvMyOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int orderId)) return;

            using (var db = new ModelCayCanh())
            {
                var dh = db.DonHang.FirstOrDefault(d => d.MaDonHang == orderId && d.MaTaiKhoan == CurrentUserId);
                if (dh == null) return;

                if (e.CommandName == "ViewDetail")
                {
                    pnlMyOrderDetail.Visible = true;
                    lblMyOrderId.Text = dh.MaDonHang.ToString();
                    lblMyOrderReceiver.Text = $"{dh.TenNguoiNhan} ({dh.SoDienThoaiGiao})";
                    lblMyOrderAddr.Text = dh.DiaChiGiao;
                    lblMyOrderNote.Text = string.IsNullOrWhiteSpace(dh.GhiChu) ? "Không có" : dh.GhiChu;
                    lblMyOrderSubTotal.Text = string.Format("{0:N0}đ", dh.TamTinh);
                    lblMyOrderDiscount.Text = string.Format("-{0:N0}đ", dh.TienGiam);
                    lblMyOrderShip.Text = string.Format("{0:N0}đ", dh.PhiVanChuyen);
                    lblMyOrderTotal.Text = string.Format("{0:N0}đ", dh.TongTien);

                    var tt = db.ThanhToan.FirstOrDefault(t => t.MaDonHang == orderId);
                    lblMyOrderPayMethod.Text = tt != null ? tt.PhuongThuc : "COD";
                    lblMyOrderPayStatus.Text = tt != null ? tt.TrangThaiThanhToan : "Chưa thanh toán";

                    gvMyOrderItems.DataSource = db.ChiTietDonHang
                        .Where(ct => ct.MaDonHang == orderId)
                        .Select(ct => new
                        {
                            ct.SanPham.TenSanPham,
                            ct.SoLuong,
                            ct.DonGia,
                            ThanhTien = ct.SoLuong * ct.DonGia
                        })
                        .ToList();
                    gvMyOrderItems.DataBind();
                }
                else if (e.CommandName == "ReOrder")
                {
                    var items = db.ChiTietDonHang.Where(ct => ct.MaDonHang == orderId).ToList();
                    foreach (var item in items)
                    {
                        CartHelper.AddOrUpdateCartItem(item.MaSanPham, item.SoLuong);
                    }
                    Response.Redirect("GioHang_ThanhToan.aspx");
                }
                else if (e.CommandName == "CancelMyOrder" && dh.TrangThai == "Chờ xác nhận")
                {
                    dh.TrangThai = "Đã hủy";
                    var items = db.ChiTietDonHang.Where(ct => ct.MaDonHang == orderId).ToList();
                    foreach (var item in items)
                    {
                        var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == item.MaSanPham);
                        if (sp != null)
                        {
                            sp.SoLuong += item.SoLuong;
                            if (sp.LuotBan >= item.SoLuong) sp.LuotBan -= item.SoLuong;
                        }
                    }
                    db.SaveChanges();
                    ShowMsg($"Đã hủy đơn hàng #{orderId}.", true);
                    LoadMyOrders();
                }
            }
        }

        /// <summary>Đăng xuất khỏi hệ thống và quay về trang chủ.</summary>
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Trangchu_Cua hang.aspx");
        }
    }
}
