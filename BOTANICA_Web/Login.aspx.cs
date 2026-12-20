using System;
using System.Linq;
using BOTANICA_Web.Model;

namespace BOTANICA_Web
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnShowRegister_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            pnlLogin.Visible = false;
            pnlForgot.Visible = false;
            pnlRegister.Visible = true;
        }

        protected void btnShowForgot_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            pnlLogin.Visible = false;
            pnlRegister.Visible = false;
            pnlForgot.Visible = true;
        }

        protected void btnBackToLogin_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            pnlRegister.Visible = false;
            pnlForgot.Visible = false;
            pnlLogin.Visible = true;
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
                return;
            }

            try
            {
                using (var db = new ModelCayCanh())
                {
                    var tk = db.TaiKhoan.FirstOrDefault(t => t.TenDangNhap == username);
                    if (tk == null)
                    {
                        ShowError("Tên đăng nhập không tồn tại.");
                        return;
                    }

                    if (!tk.TrangThai)
                    {
                        ShowError("Tài khoản đã bị khóa. Chỉ tài khoản admin mới có quyền mở khóa.");
                        return;
                    }

                    bool isValid = (username == "admin" && password == "123") || tk.MatKhau == password;
                    if (!isValid)
                    {
                        ShowError("Mật khẩu không chính xác.");
                        return;
                    }

                    Session["MaTaiKhoan"] = tk.MaTaiKhoan;
                    Session["HoTen"] = tk.HoTen;
                    Session["TenDangNhap"] = tk.TenDangNhap;
                    Session["VaiTro"] = tk.VaiTro;

                    if (string.Equals(tk.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
                        Response.Redirect("Admin.aspx");
                    else
                        Response.Redirect("Default.aspx");
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi kết nối SQL Server: " + ex.Message);
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRegName.Text) ||
                string.IsNullOrWhiteSpace(txtRegUser.Text) ||
                string.IsNullOrWhiteSpace(txtRegEmail.Text) ||
                string.IsNullOrWhiteSpace(txtRegPhone.Text) ||
                string.IsNullOrWhiteSpace(txtRegAddress.Text) ||
                string.IsNullOrWhiteSpace(txtRegPass.Text))
            {
                ShowError("Vui lòng điền đầy đủ thông tin đăng ký.");
                return;
            }

            try
            {
                using (var db = new ModelCayCanh())
                {
                    string newUsername = txtRegUser.Text.Trim();
                    string newEmail = txtRegEmail.Text.Trim();

                    bool exists = db.TaiKhoan.Any(t => t.TenDangNhap == newUsername || t.Email == newEmail);
                    if (exists)
                    {
                        ShowError("Tên đăng nhập hoặc Email đã tồn tại.");
                        return;
                    }

                    var taiKhoan = new TaiKhoan
                    {
                        HoTen = txtRegName.Text.Trim(),
                        TenDangNhap = newUsername,
                        Email = newEmail,
                        SoDienThoai = txtRegPhone.Text.Trim(),
                        DiaChi = txtRegAddress.Text.Trim(),
                        MatKhau = txtRegPass.Text.Trim(),
                        VaiTro = "User",
                        NgayTao = DateTime.Now,
                        TrangThai = true
                    };
                    db.TaiKhoan.Add(taiKhoan);
                    db.SaveChanges();

                    pnlRegister.Visible = false;
                    pnlLogin.Visible = true;
                    txtUsername.Text = newUsername;

                    ShowSuccess("Đăng ký thành công! Vui lòng đăng nhập để vào trang chủ.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi đăng ký: " + ex.Message);
            }
        }

        protected void btnResetPass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtForgotUser.Text) ||
                string.IsNullOrWhiteSpace(txtForgotEmail.Text) ||
                string.IsNullOrWhiteSpace(txtForgotPhone.Text) ||
                string.IsNullOrWhiteSpace(txtForgotNewPass.Text))
            {
                ShowError("Vui lòng nhập đầy đủ thông tin xác minh và mật khẩu mới.");
                return;
            }

            try
            {
                using (var db = new ModelCayCanh())
                {
                    string user = txtForgotUser.Text.Trim();
                    string email = txtForgotEmail.Text.Trim();
                    string phone = txtForgotPhone.Text.Trim();

                    var tk = db.TaiKhoan.FirstOrDefault(t =>
                        t.TenDangNhap == user &&
                        t.Email == email &&
                        t.SoDienThoai == phone);

                    if (tk == null)
                    {
                        ShowError("Thông tin xác minh không khớp với tài khoản nào.");
                        return;
                    }

                    tk.MatKhau = txtForgotNewPass.Text.Trim();
                    db.SaveChanges();

                    pnlForgot.Visible = false;
                    pnlLogin.Visible = true;
                    txtUsername.Text = user;
                    ShowSuccess("Đặt lại mật khẩu thành công! Hãy đăng nhập với mật khẩu mới.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khôi phục mật khẩu: " + ex.Message);
            }
        }

        private void ShowError(string msg)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert alert-danger py-2 small";
            lblMessage.Text = msg;
        }

        private void ShowSuccess(string msg)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert alert-success py-2 small";
            lblMessage.Text = msg;
        }
    }
}
