<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="BOTANICA_Web.Login" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng nhập &amp; Đăng ký • BOTANICA</title>
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/style.css?v=4" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container py-5">
            <div class="row justify-content-center">
                <div class="col-md-5">
                    <div class="text-center mb-4">
                        <a href="Trangchu_Cua hang.aspx" class="text-decoration-none d-inline-flex flex-column align-items-center">
                            <span class="brand-circle mb-2" aria-hidden="true">
                                <svg class="icon-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
                                    <path d="M7 20h10" />
                                    <path d="M10 20c5.5-2.5.8-6.4 3-10" />
                                    <path d="M9.5 9.4c1.1.8 1.8 2.2 2.3 3.7-2 .4-3.5.4-4.8-.3-1.2-.6-2.3-1.9-3-4.2 2.8-.5 4.4 0 5.5.8z" />
                                    <path d="M14.1 6a7 7 0 0 0-1.1 4c1.9-.1 3.3-.6 4.3-1.4 1-1 1.6-2.3 1.7-4.6-2.7.1-4 1-4.9 2z" />
                                </svg>
                            </span>
                            <h2 class="brand-name mb-0">botanica</h2>
                            <small class="brand-slogan">enhance your space with plants</small>
                        </a>
                    </div>

                    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-danger py-2 small">
                        <asp:Label ID="lblMessage" runat="server"></asp:Label>
                    </asp:Panel>

                    <!-- Panel Đăng nhập -->
                    <asp:Panel ID="pnlLogin" runat="server" Visible="true" CssClass="surface-card p-4">
                        <h4 class="fw-bold text-botanica mb-3">Đăng nhập hệ thống</h4>
                        <div class="mb-3">
                            <label class="form-label">Tên đăng nhập</label>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Nhập tên đăng nhập"></asp:TextBox>
                        </div>
                        <div class="mb-2">
                            <label class="form-label">Mật khẩu</label>
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Nhập mật khẩu"></asp:TextBox>
                        </div>
                        <div class="text-end mb-3">
                            <asp:LinkButton ID="lnkShowForgot" runat="server" OnClick="btnShowForgot_Click" CssClass="small text-botanica text-decoration-none" CausesValidation="false">Quên mật khẩu?</asp:LinkButton>
                        </div>
                        <div class="d-grid gap-2">
                            <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" OnClick="btnLogin_Click" CssClass="btn btn-botanica w-100" />
                            <asp:Button ID="btnShowRegister" runat="server" Text="Đăng ký ngay" OnClick="btnShowRegister_Click" CssClass="btn btn-outline-botanica w-100" CausesValidation="false" />
                        </div>
                    </asp:Panel>

                    <!-- Panel Đăng ký -->
                    <asp:Panel ID="pnlRegister" runat="server" Visible="false" CssClass="surface-card p-4">
                        <h4 class="fw-bold text-botanica mb-3">Đăng ký tài khoản khách hàng</h4>
                        <div class="mb-2"><asp:TextBox ID="txtRegName" runat="server" CssClass="form-control" placeholder="Họ và tên" aria-label="Họ và tên"></asp:TextBox></div>
                        <div class="mb-2"><asp:TextBox ID="txtRegUser" runat="server" CssClass="form-control" placeholder="Tên đăng nhập" aria-label="Tên đăng nhập"></asp:TextBox></div>
                        <div class="mb-2"><asp:TextBox ID="txtRegEmail" runat="server" CssClass="form-control" placeholder="Email" aria-label="Email"></asp:TextBox></div>
                        <div class="mb-2"><asp:TextBox ID="txtRegPhone" runat="server" CssClass="form-control" placeholder="Số điện thoại" aria-label="Số điện thoại"></asp:TextBox></div>
                        <div class="mb-2"><asp:TextBox ID="txtRegAddress" runat="server" CssClass="form-control" placeholder="Địa chỉ nhận hàng" aria-label="Địa chỉ nhận hàng"></asp:TextBox></div>
                        <div class="mb-3"><asp:TextBox ID="txtRegPass" runat="server" TextMode="Password" CssClass="form-control" placeholder="Mật khẩu" aria-label="Mật khẩu"></asp:TextBox></div>
                        <div class="d-grid gap-2">
                            <asp:Button ID="btnRegister" runat="server" Text="Xác nhận đăng ký" OnClick="btnRegister_Click" CssClass="btn btn-botanica w-100" />
                            <asp:Button ID="btnBackToLogin" runat="server" Text="Quay lại Đăng nhập" OnClick="btnBackToLogin_Click" CssClass="btn btn-outline-secondary w-100" CausesValidation="false" />
                        </div>
                    </asp:Panel>

                    <!-- Panel Quên mật khẩu (có xác thực OTP) -->
                    <asp:Panel ID="pnlForgot" runat="server" Visible="false" CssClass="surface-card p-4">
                        <h4 class="fw-bold text-botanica mb-2">Khôi phục mật khẩu</h4>
                        <p class="small text-muted-botanica mb-3">Bước 1: Xác minh thông tin để nhận mã OTP. Bước 2: Nhập mã OTP và mật khẩu mới.</p>
                        <div class="mb-2"><asp:TextBox ID="txtForgotUser" runat="server" CssClass="form-control" placeholder="Tên đăng nhập" aria-label="Tên đăng nhập"></asp:TextBox></div>
                        <div class="mb-2"><asp:TextBox ID="txtForgotEmail" runat="server" CssClass="form-control" placeholder="Email đã đăng ký" aria-label="Email đã đăng ký"></asp:TextBox></div>
                        <div class="mb-2"><asp:TextBox ID="txtForgotPhone" runat="server" CssClass="form-control" placeholder="Số điện thoại đã đăng ký" aria-label="Số điện thoại đã đăng ký"></asp:TextBox></div>
                        <div class="mb-3">
                            <asp:Button ID="btnSendOtp" runat="server" Text="Gửi mã OTP xác thực" OnClick="btnSendOtp_Click" CssClass="btn btn-outline-botanica btn-sm w-100" CausesValidation="false" />
                        </div>
                        <asp:Panel ID="pnlOtpStep" runat="server" Visible="false">
                            <div class="mb-2"><asp:TextBox ID="txtForgotOtp" runat="server" CssClass="form-control" placeholder="Nhập mã OTP 6 số" aria-label="Nhập mã OTP 6 số"></asp:TextBox></div>
                            <div class="mb-3"><asp:TextBox ID="txtForgotNewPass" runat="server" TextMode="Password" CssClass="form-control" placeholder="Mật khẩu mới" aria-label="Mật khẩu mới"></asp:TextBox></div>
                            <div class="d-grid gap-2 mb-2">
                                <asp:Button ID="btnResetPass" runat="server" Text="Xác nhận đặt lại mật khẩu" OnClick="btnResetPass_Click" CssClass="btn btn-botanica w-100" />
                            </div>
                        </asp:Panel>
                        <asp:Button ID="btnBackFromForgot" runat="server" Text="Quay lại Đăng nhập" OnClick="btnBackToLogin_Click" CssClass="btn btn-outline-secondary w-100" CausesValidation="false" />
                    </asp:Panel>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
