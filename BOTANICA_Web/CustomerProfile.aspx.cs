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
            }

            txtAddrName.Text = txtAddrPhone.Text = txtAddrDetail.Text = string.Empty;
            ShowMsg("Đã thêm địa chỉ mới!", true);
            LoadAddresses();
        }

        protected void gvAddresses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int addrId)) return;

            using (var db = new ModelCayCanh())
            {
                var addr = db.DiaChiGiaoHang.FirstOrDefault(a => a.MaDiaChi == addrId && a.MaTaiKhoan == CurrentUserId);
                if (addr == null) return;

                if (e.CommandName == "SetDefault")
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
                gvMyOrders.DataSource = db.DonHang
                    .Where(d => d.MaTaiKhoan == CurrentUserId)
                    .OrderByDescending(d => d.NgayDat)
                    .Select(d => new { d.MaDonHang, d.NgayDat, d.TenNguoiNhan, d.TongTien, d.TrangThai })
                    .ToList();
                gvMyOrders.DataBind();
            }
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
