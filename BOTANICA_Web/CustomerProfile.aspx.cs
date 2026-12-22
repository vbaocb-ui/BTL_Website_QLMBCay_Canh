using System;
using System.Linq;
using System.Web.UI.WebControls;
using BOTANICA_Web.Model;

namespace BOTANICA_Web
{
    public partial class CustomerProfile : System.Web.UI.Page
    {
        private int CurrentUserId => Session["MaTaiKhoan"] != null ? Convert.ToInt32(Session["MaTaiKhoan"]) : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentUserId <= 0)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
                LoadAddresses();
                LoadMyOrders();
            }
        }

        private void ShowMsg(string msg, bool ok)
        {
            pnlMsg.Visible = true;
            pnlMsg.CssClass = ok ? "alert alert-success py-2 small" : "alert alert-danger py-2 small";
            lblMsg.Text = msg;
        }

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

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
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

        protected void btnChangePass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOldPass.Text) || string.IsNullOrWhiteSpace(txtNewPass.Text))
            {
                ShowMsg("Vui lòng nhập đầy đủ mật khẩu cũ và mới.", false);
                return;
            }

            if (txtNewPass.Text != txtConfirmPass.Text)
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

                tk.MatKhau = txtNewPass.Text.Trim();
                db.SaveChanges();
                ShowMsg("Đổi mật khẩu thành công!", true);
            }
        }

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

        protected void btnAddAddress_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddrName.Text) ||
                string.IsNullOrWhiteSpace(txtAddrPhone.Text) ||
                string.IsNullOrWhiteSpace(txtAddrDetail.Text))
            {
                ShowMsg("Vui lòng nhập đầy đủ thông tin địa chỉ.", false);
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

        private void ResetAddrForm()
        {
            hfAddrId.Value = string.Empty;
            txtAddrName.Text = txtAddrPhone.Text = txtAddrDetail.Text = string.Empty;
            btnAddAddress.Text = "+ Thêm địa chỉ";
            btnCancelEditAddr.Visible = false;
        }

        protected void btnCancelEditAddr_Click(object sender, EventArgs e) => ResetAddrForm();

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

        protected void ddlFilterMyOrderStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMyOrders();
        }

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
                else if (e.CommandName == "CancelMyOrder" && dh.TrangThai == "Chờ xác nhận")
                {
                    dh.TrangThai = "Đã hủy";
                    var items = db.ChiTietDonHang.Where(ct => ct.MaDonHang == orderId).ToList();
                    foreach (var item in items)
                    {
                        var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == item.MaSanPham);
                        if (sp != null) sp.SoLuong += item.SoLuong;
                    }
                    db.SaveChanges();
                    ShowMsg($"Đã hủy đơn hàng #{orderId}.", true);
                    LoadMyOrders();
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
