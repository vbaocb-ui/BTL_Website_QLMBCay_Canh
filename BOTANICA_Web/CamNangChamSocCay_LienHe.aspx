<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CamNangChamSocCay_LienHe.aspx.cs" Inherits="BOTANICA_Web.Blog" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Cẩm nang chăm sóc cây &amp; Liên hệ • BOTANICA</title>
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/style.css?v=4" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container py-4">
            <div class="page-header-bar d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
                <a href="Trangchu_Cua hang.aspx" class="btn btn-outline-botanica btn-sm">&laquo; Quay lại cửa hàng</a>
                <h4 class="fw-bold text-botanica mb-0">Cẩm nang chăm sóc cây &amp; Liên hệ</h4>
                <a href="GioHang_ThanhToan.aspx" class="btn btn-botanica btn-sm d-inline-flex align-items-center gap-1">
                    <svg class="icon-svg-sm" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                        <path d="M6 2 3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4Z" />
                        <path d="M3 6h18" />
                        <path d="M16 10a4 4 0 0 1-8 0" />
                    </svg>
                    Giỏ hàng <asp:Label ID="lblCartCount" runat="server" CssClass="badge rounded-pill text-bg-warning ms-1" Text="0"></asp:Label>
                </a>
            </div>

            <!-- Danh sách bài viết cẩm nang -->
            <h5 class="fw-bold text-botanica mb-3 d-inline-flex align-items-center gap-2">
                <svg class="icon-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                    <path d="M7 20h10" />
                    <path d="M10 20c5.5-2.5.8-6.4 3-10" />
                    <path d="M9.5 9.4c1.1.8 1.8 2.2 2.3 3.7-2 .4-3.5.4-4.8-.3-1.2-.6-2.3-1.9-3-4.2 2.8-.5 4.4 0 5.5.8z" />
                    <path d="M14.1 6a7 7 0 0 0-1.1 4c1.9-.1 3.3-.6 4.3-1.4 1-1 1.6-2.3 1.7-4.6-2.7.1-4 1-4.9 2z" />
                </svg>
                Bài viết &amp; Mẹo chăm sóc cây cảnh
            </h5>
            <div class="row g-4 mb-5">
                <asp:Repeater ID="rptBlogPosts" runat="server">
                    <ItemTemplate>
                        <div class="col-md-4">
                            <div class="product-card d-flex flex-column">
                                <img src='<%# Eval("HinhAnh") %>' alt='<%# Eval("TieuDe") %>' class="card-img-top blog-card-img" loading="lazy" />
                                <div class="card-body d-flex flex-column">
                                    <span class="category-pill align-self-start mb-2"><%# Eval("ChuDe") %></span>
                                    <h6 class="fw-bold"><%# Eval("TieuDe") %></h6>
                                    <p class="small text-muted-botanica mb-2"><%# Eval("TomTat") %></p>
                                    <p class="small text-dark mt-auto mb-0"><%# Eval("NoiDung") %></p>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <!-- Form Liên hệ / Hỗ trợ trực tuyến -->
            <div class="surface-card p-4" id="contact">
                <div class="row g-4">
                    <div class="col-md-5">
                        <h5 class="fw-bold text-botanica mb-3 d-inline-flex align-items-center gap-2">
                            <svg class="icon-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                <path d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.84 12.84 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.84 12.84 0 0 0 2.81.7A2 2 0 0 1 22 16.92z" />
                            </svg>
                            Thông tin BOTANICA Garden
                        </h5>
                        <p class="small text-muted-botanica">Bạn cần tư vấn chọn cây hợp phong thủy, cây văn phòng hay hỗ trợ đơn hàng? Hãy gửi tin nhắn cho chúng tôi.</p>
                        <ul class="list-unstyled small text-muted-botanica">
                            <li class="mb-2"><strong>Địa chỉ:</strong> 256 Bình Thành, Q. Bình Tân, TP.HCM</li>
                            <li class="mb-2"><strong>Hotline:</strong> 0838 369 639</li>
                            <li class="mb-2"><strong>Email:</strong> admin@botanica.vn</li>
                            <li><strong>Giờ làm việc:</strong> 08:00 - 21:00 (Thứ 2 - Chủ nhật)</li>
                        </ul>
                    </div>
                    <div class="col-md-7">
                        <h5 class="fw-bold text-botanica mb-3">Gửi tin nhắn liên hệ / Hỗ trợ</h5>
                        <asp:Panel ID="pnlContactMsg" runat="server" Visible="false" CssClass="alert alert-success py-2 small">
                            <asp:Label ID="lblContactMsg" runat="server"></asp:Label>
                        </asp:Panel>
                        <div class="row g-2">
                            <div class="col-md-6">
                                <label class="form-label small fw-semibold">Họ tên *</label>
                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label small fw-semibold">Số điện thoại *</label>
                                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label small fw-semibold">Email</label>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label small fw-semibold">Chủ đề *</label>
                                <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control form-control-sm" placeholder="VD: Tư vấn cây để bàn"></asp:TextBox>
                            </div>
                            <div class="col-12">
                                <label class="form-label small fw-semibold">Nội dung *</label>
                                <asp:TextBox ID="txtContent" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-12 mt-2">
                                <asp:Button ID="btnSendContact" runat="server" Text="Gửi liên hệ" OnClick="btnSendContact_Click" CssClass="btn btn-botanica btn-sm px-4" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
