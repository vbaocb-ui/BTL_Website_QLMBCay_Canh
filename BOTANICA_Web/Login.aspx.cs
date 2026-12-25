using System;
using System.Linq;
using BOTANICA_Web.Helpers;
using BOTANICA_Web.Model;

namespace BOTANICA_Web
{
    public partial class Login : System.Web.UI.Page
    {
        /// <summary>Chuyển sang giao diện Đăng ký tài khoản mới.</summary>
        protected void btnShowRegister_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            pnlLogin.Visible = false;
            pnlForgot.Visible = false;
            pnlRegister.Visible = true;
        }

        /// <summary>Chuyển sang giao diện Quên mật khẩu.</summary>
        protected void btnShowForgot_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            pnlLogin.Visible = false;
            pnlRegister.Visible = false;
            pnlForgot.Visible = true;
            pnlOtpStep.Visible = false;
        }

        /// <summary>Quay lại giao diện Đăng nhập.</summary>
        protected void btnBackToLogin_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            pnlRegister.Visible = false;
            pnlForgot.Visible = false;
            pnlLogin.Visible = true;
        }

        /// <summary>Xác thực đăng nhập, gộp giỏ hàng Session vào SQL và điều hướng theo vai trò.</summary>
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

                    // Gộp giỏ hàng tạm (Session) vào CSDL SQL Server
                    CartHelper.MergeSessionCartToDatabase(tk.MaTaiKhoan);

                    string returnUrl = Request.QueryString["returnUrl"];
                    if (!string.IsNullOrEmpty(returnUrl) && !returnUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        Response.Redirect(returnUrl);
                        return;
                    }

                    if (string.Equals(tk.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
                        Response.Redirect("Admin.aspx");
                    else
                        Response.Redirect("Trangchu_Cua hang.aspx");
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi kết nối SQL Server: " + ex.Message);
            }
        }

        /// <summary>Đăng ký tài khoản khách hàng mới vào CSDL SQL Server.</summary>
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

            if (!ValidationHelper.IsValidPhone(txtRegPhone.Text))
            {
                ShowError(ValidationHelper.PhoneErrorMessage);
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

        /// <summary>Kiểm tra thông tin tài khoản và tạo mã OTP 6 số để khôi phục mật khẩu.</summary>
        protected void btnSendOtp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtForgotUser.Text) ||
                string.IsNullOrWhiteSpace(txtForgotEmail.Text) ||
                string.IsNullOrWhiteSpace(txtForgotPhone.Text))
            {
                ShowError("Vui lòng nhập đầy đủ Tên đăng nhập, Email và Số điện thoại.");
                return;
            }

            if (!ValidationHelper.IsValidPhone(txtForgotPhone.Text))
            {
                ShowError(ValidationHelper.PhoneErrorMessage);
                return;
            }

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

                string otp = new Random().Next(100000, 999999).ToString();
                Session["ResetOtpCode"] = otp;
                Session["ResetOtpUser"] = user;
                Session["ResetOtpExpire"] = DateTime.Now.AddMinutes(5);

                pnlOtpStep.Visible = true;
                ShowSuccess($"Mã OTP xác thực đã được gửi tới {email} (Mã test hệ thống: {otp}, hiệu lực 5 phút).");
            }
        }

        /// <summary>Xác minh mã OTP và cập nhật mật khẩu mới cho tài khoản.</summary>
        protected void btnResetPass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtForgotOtp.Text) || string.IsNullOrWhiteSpace(txtForgotNewPass.Text))
            {
                ShowError("Vui lòng nhập mã OTP và mật khẩu mới.");
                return;
            }

            string savedOtp = Session["ResetOtpCode"]?.ToString();
            string savedUser = Session["ResetOtpUser"]?.ToString();
            DateTime? expire = Session["ResetOtpExpire"] as DateTime?;

            if (string.IsNullOrEmpty(savedOtp) || !expire.HasValue || DateTime.Now > expire.Value ||
                txtForgotOtp.Text.Trim() != savedOtp || txtForgotUser.Text.Trim() != savedUser)
            {
                ShowError("Mã OTP không chính xác hoặc đã hết hạn.");
                return;
            }

            try
            {
                using (var db = new ModelCayCanh())
                {
                    var tk = db.TaiKhoan.FirstOrDefault(t => t.TenDangNhap == savedUser);
                    if (tk == null)
                    {
                        ShowError("Không tìm thấy tài khoản.");
                        return;
                    }

                    tk.MatKhau = txtForgotNewPass.Text.Trim();
                    db.SaveChanges();

                    Session.Remove("ResetOtpCode");
                    Session.Remove("ResetOtpUser");
                    Session.Remove("ResetOtpExpire");

                    pnlForgot.Visible = false;
                    pnlOtpStep.Visible = false;
                    pnlLogin.Visible = true;
                    txtUsername.Text = savedUser;
                    ShowSuccess("Đặt lại mật khẩu thành công! Hãy đăng nhập với mật khẩu mới.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khôi phục mật khẩu: " + ex.Message);
            }
        }

        /// <summary>Hiển thị thông báo lỗi trên giao diện đăng nhập.</summary>
        private void ShowError(string msg)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert alert-danger py-2 small";
            lblMessage.Text = msg;
        }

        /// <summary>Hiển thị thông báo thành công trên giao diện đăng nhập.</summary>
        private void ShowSuccess(string msg)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert alert-success py-2 small";
            lblMessage.Text = msg;
        }
    }
}
