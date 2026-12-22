<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductDetail.aspx.cs" Inherits="BOTANICA_Web.ProductDetail" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Chi tiết sản phẩm • BOTANICA</title>
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/style.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container py-4">
            <div class="d-flex justify-content-between align-items-center mb-4 pb-2 border-bottom">
                <a href="Default.aspx" class="btn btn-outline-success btn-sm">&laquo; Quay lại cửa hàng</a>
                <h5 class="fw-bold text-success mb-0">BOTANICA GARDEN</h5>
            </div>

            <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="alert alert-warning">
                Không tìm thấy sản phẩm hoặc sản phẩm đã ngừng kinh doanh.
            </asp:Panel>

            <asp:Panel ID="pnlDetail" runat="server" Visible="true">
                <div class="card border-0 shadow-sm rounded-4 p-4 mb-4">
                    <div class="row g-4">
                        <div class="col-md-5">
                            <asp:Image ID="imgMain" runat="server" CssClass="img-fluid rounded-4 border w-100" style="max-height:380px; object-fit:cover;" />
                            <div class="d-flex flex-wrap gap-2 mt-2">
                                <asp:Repeater ID="rptGallery" runat="server">
                                    <ItemTemplate>
                                        <img src='<%# Eval("DuongDan") %>' alt='<%# Eval("MoTaAnh") %>' onclick="doiAnhChinh(this.src);" style="width:68px; height:68px; object-fit:cover; border-radius:8px; border:1px solid #dee2e6; cursor:pointer;" title="Nhấn để xem ảnh này" />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                        <div class="col-md-7">
                            <span class="badge bg-success mb-2"><asp:Label ID="lblCategory" runat="server"></asp:Label></span>
                            <h2 class="fw-bold mb-1"><asp:Label ID="lblName" runat="server"></asp:Label></h2>
                            <div class="small text-warning fw-semibold mb-2">
                                <asp:Label ID="lblAvgRating" runat="server"></asp:Label>
                            </div>
                            <div class="mb-3">
                                <span class="fs-3 fw-bold text-success"><asp:Label ID="lblPrice" runat="server"></asp:Label></span>
                                <span class="text-muted text-decoration-line-through ms-2"><asp:Label ID="lblOriginalPrice" runat="server"></asp:Label></span>
                            </div>
                            <p class="mb-2"><strong>Kích thước:</strong> <asp:Label ID="lblSize" runat="server"></asp:Label></p>
                            <p class="mb-2"><strong>Tồn kho:</strong> <asp:Label ID="lblStock" runat="server"></asp:Label> sản phẩm &bull; <strong>Đã bán:</strong> <asp:Label ID="lblSold" runat="server"></asp:Label></p>
                            <div class="mb-3">
                                <h6 class="fw-bold text-success">Mô tả sản phẩm</h6>
                                <p class="text-muted small mb-0"><asp:Label ID="lblDesc" runat="server"></asp:Label></p>
                            </div>
                            <div class="mb-4">
                                <h6 class="fw-bold text-success">Hướng dẫn chăm sóc</h6>
                                <p class="text-muted small mb-0"><asp:Label ID="lblCare" runat="server"></asp:Label></p>
                            </div>
                            <div class="d-flex align-items-center gap-2">
                                <asp:TextBox ID="txtQty" runat="server" Text="1" TextMode="Number" CssClass="form-control" style="width:90px;"></asp:TextBox>
                                <asp:Button ID="btnAddCart" runat="server" Text="+ Thêm vào giỏ hàng" OnClick="btnAddCart_Click" CssClass="btn btn-botanica px-4" />
                            </div>
                            <asp:Label ID="lblCartMsg" runat="server" CssClass="small d-block mt-2"></asp:Label>
                        </div>
                    </div>
                </div>

                <!-- Đánh giá sản phẩm -->
                <div class="card border-0 shadow-sm rounded-4 p-4">
                    <h5 class="fw-bold text-success mb-3">Đánh giá từ khách hàng</h5>
                    <asp:Panel ID="pnlReviewForm" runat="server" CssClass="mb-4 pb-3 border-bottom">
                        <div class="row g-2 align-items-end">
                            <div class="col-md-2">
                                <label class="form-label small fw-semibold">Số sao</label>
                                <asp:DropDownList ID="ddlStars" runat="server" CssClass="form-select form-select-sm">
                                    <asp:ListItem Value="5">5 sao - Tuyệt vời</asp:ListItem>
                                    <asp:ListItem Value="4">4 sao - Tốt</asp:ListItem>
                                    <asp:ListItem Value="3">3 sao - Bình thường</asp:ListItem>
                                    <asp:ListItem Value="2">2 sao - Kém</asp:ListItem>
                                    <asp:ListItem Value="1">1 sao - Rất tệ</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-8">
                                <label class="form-label small fw-semibold">Nhận xét của bạn</label>
                                <asp:TextBox ID="txtComment" runat="server" CssClass="form-control form-control-sm" placeholder="Chia sẻ cảm nhận về cây cảnh..."></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                <asp:Button ID="btnSubmitReview" runat="server" Text="Gửi đánh giá" OnClick="btnSubmitReview_Click" CssClass="btn btn-success btn-sm w-100" />
                            </div>
                        </div>
                        <asp:Label ID="lblReviewMsg" runat="server" CssClass="small d-block mt-2"></asp:Label>
                    </asp:Panel>

                    <asp:Repeater ID="rptReviews" runat="server">
                        <ItemTemplate>
                            <div class="border-bottom py-2">
                                <div class="d-flex justify-content-between">
                                    <strong><%# Eval("HoTen") %></strong>
                                    <small class="text-muted"><%# Eval("NgayDanhGia", "{0:dd/MM/yyyy}") %></small>
                                </div>
                                <div class="text-warning small fw-bold mb-1"><%# Eval("SoSao") %> / 5 sao</div>
                                <p class="mb-0 small"><%# Eval("NhanXet") %></p>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Label ID="lblNoReviews" runat="server" Visible="false" CssClass="text-muted small" Text="Chưa có đánh giá nào cho sản phẩm này."></asp:Label>
                </div>

                <!-- Sản phẩm liên quan -->
                <asp:Panel ID="pnlRelated" runat="server" Visible="false" CssClass="card border-0 shadow-sm rounded-4 p-4 mt-4">
                    <h5 class="fw-bold text-success mb-3">Sản phẩm liên quan</h5>
                    <div class="row g-3">
                        <asp:Repeater ID="rptRelated" runat="server">
                            <ItemTemplate>
                                <div class="col-6 col-md-3">
                                    <a href='<%# "ProductDetail.aspx?id=" + Eval("MaSanPham") %>' class="text-decoration-none text-dark">
                                        <div class="card h-100 border rounded-3">
                                            <img src='<%# Eval("AnhDaiDien") %>' alt='<%# Eval("TenSanPham") %>' style="height:150px; object-fit:cover;" class="card-img-top" />
                                            <div class="card-body p-2">
                                                <div class="small fw-bold text-truncate"><%# Eval("TenSanPham") %></div>
                                                <div class="small text-success fw-semibold"><%# string.Format("{0:N0}đ", Eval("GiaBan")) %></div>
                                            </div>
                                        </div>
                                    </a>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </asp:Panel>
            </asp:Panel>
        </div>
    </form>
    <script type="text/javascript">
        function doiAnhChinh(src) {
            var mainImg = document.getElementById('<%= imgMain.ClientID %>');
            if (mainImg) mainImg.src = src;
        }
    </script>
</body>
</html>
