<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Blog.aspx.cs" Inherits="BOTANICA_Web.Blog" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Cẩm nang chăm sóc cây &amp; Liên hệ • BOTANICA</title>
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/style.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container py-4">
            <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4 pb-2 border-bottom">
                <a href="Default.aspx" class="btn btn-outline-success btn-sm">&laquo; Quay lại cửa hàng</a>
                <h4 class="fw-bold text-success mb-0">CẨM NANG CHĂM SÓC CÂY &amp; LIÊN HỆ</h4>
                <a href="Cart.aspx" class="btn btn-success btn-sm">
                    &#128722; Giỏ hàng <asp:Label ID="lblCartCount" runat="server" CssClass="badge bg-warning text-dark ms-1" Text="0"></asp:Label>
                </a>
            </div>

            <!-- Danh sách bài viết cẩm nang -->
            <h5 class="fw-bold text-success mb-3">&#127793; Bài viết &amp; Mẹo chăm sóc cây cảnh</h5>
            <div class="row g-4 mb-5">
                <asp:Repeater ID="rptBlogPosts" runat="server">
                    <ItemTemplate>
                        <div class="col-md-4">
                            <div class="card border-0 shadow-sm rounded-4 h-100 overflow-hidden">
                                <img src='<%# Eval("HinhAnh") %>' alt='<%# Eval("TieuDe") %>' style="height:190px; object-fit:cover;" class="card-img-top" />
                                <div class="card-body d-flex flex-column">
                                    <span class="badge bg-success align-self-start mb-2"><%# Eval("ChuDe") %></span>
                                    <h6 class="fw-bold"><%# Eval("TieuDe") %></h6>
                                    <p class="small text-muted mb-2"><%# Eval("TomTat") %></p>
                                    <p class="small text-dark mt-auto mb-0"><%# Eval("NoiDung") %></p>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <!-- Form Liên hệ / Hỗ trợ trực tuyến -->
            <div class="card border-0 shadow-sm rounded-4 p-4" id="contact">
                <div class="row g-4">
                    <div class="col-md-5">
                        <h5 class="fw-bold text-success mb-3">&#128222; Thông tin BOTANICA Garden</h5>
                        <p class="small text-muted">Bạn cần tư vấn chọn cây hợp phong thủy, cây văn phòng hay hỗ trợ đơn hàng? Hãy gửi tin nhắn cho chúng tôi.</p>
                        <ul class="list-unstyled small text-muted">
                            <li class="mb-2"><strong>Địa chỉ:</strong> 256 Bình Thành, Q. Bình Tân, TP.HCM</li>
                            <li class="mb-2"><strong>Hotline:</strong> 0838 369 639</li>
                            <li class="mb-2"><strong>Email:</strong> admin@botanica.vn</li>
                            <li><strong>Giờ làm việc:</strong> 08:00 - 21:00 (Thứ 2 - Chủ nhật)</li>
                        </ul>
                    </div>
                    <div class="col-md-7">
                        <h5 class="fw-bold text-success mb-3">Gửi tin nhắn liên hệ / Hỗ trợ</h5>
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
