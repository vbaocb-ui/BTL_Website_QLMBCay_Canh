<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChiTietSanPham.aspx.cs" Inherits="BOTANICA_Web.ProductDetail" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Chi tiết sản phẩm • BOTANICA</title>
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/style.css?v=4" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container py-4">
            <div class="page-header-bar d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
                <a href="Trangchu_Cua hang.aspx" class="btn btn-outline-botanica btn-sm">&laquo; Quay lại cửa hàng</a>
                <a href="Trangchu_Cua hang.aspx" class="brand-name text-decoration-none fs-5">botanica</a>
                <div class="d-flex gap-2">
                    <a href="GioHang_ThanhToan.aspx" class="btn btn-botanica btn-sm d-inline-flex align-items-center gap-1">
                        <svg class="icon-svg-sm" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <path d="M6 2 3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4Z" />
                            <path d="M3 6h18" />
                            <path d="M16 10a4 4 0 0 1-8 0" />
                        </svg>
                        Giỏ hàng <asp:Label ID="lblCartCount" runat="server" CssClass="badge rounded-pill text-bg-warning ms-1" Text="0"></asp:Label>
                    </a>
                    <a href="TaiKhoanCaNhan_LichSuDonHang.aspx" class="btn btn-outline-botanica btn-sm">Tài khoản</a>
                </div>
            </div>

            <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="alert alert-warning">
                Không tìm thấy sản phẩm hoặc sản phẩm đã ngừng kinh doanh.
            </asp:Panel>

            <asp:Panel ID="pnlDetail" runat="server" Visible="true">
                <div class="surface-card p-4 mb-4">
                    <div class="row g-4">
                        <div class="col-md-5">
                            <asp:Image ID="imgMain" runat="server" CssClass="img-fluid rounded-4 w-100 detail-main-img" />
                            <div class="d-flex flex-wrap gap-2 mt-2">
                                <asp:Repeater ID="rptGallery" runat="server">
                                    <ItemTemplate>
                                        <button type="button" class="thumb-btn" onclick="doiAnhChinh(this.querySelector('img').src);" aria-label='<%# "Xem ảnh: " + Eval("MoTaAnh") %>'>
                                            <img src='<%# Eval("DuongDan") %>' alt='<%# Eval("MoTaAnh") %>' loading="lazy" />
                                        </button>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                        <div class="col-md-7">
                            <span class="category-pill mb-2"><asp:Label ID="lblCategory" runat="server"></asp:Label></span>
                            <h2 class="fw-bold mb-1"><asp:Label ID="lblName" runat="server"></asp:Label></h2>
                            <div class="small rating-text mb-2">
                                <asp:Label ID="lblAvgRating" runat="server"></asp:Label>
                            </div>
                            <div class="mb-3">
                                <span class="fs-3 fw-bold text-botanica" style="font-variant-numeric: tabular-nums;"><asp:Label ID="lblPrice" runat="server"></asp:Label></span>
                                <span class="text-muted-botanica text-decoration-line-through ms-2"><asp:Label ID="lblOriginalPrice" runat="server"></asp:Label></span>
                            </div>
                            <p class="mb-2"><strong>Kích thước:</strong> <asp:Label ID="lblSize" runat="server"></asp:Label></p>
                            <p class="mb-2"><strong>Tồn kho:</strong> <asp:Label ID="lblStock" runat="server"></asp:Label> sản phẩm &bull; <strong>Đã bán:</strong> <asp:Label ID="lblSold" runat="server"></asp:Label></p>
                            <div class="mb-3">
                                <h6 class="fw-bold text-botanica">Mô tả sản phẩm</h6>
                                <p class="text-muted-botanica small mb-0"><asp:Label ID="lblDesc" runat="server"></asp:Label></p>
                            </div>
                            <div class="mb-3">
                                <h6 class="fw-bold text-botanica">Hướng dẫn chăm sóc</h6>
                                <p class="text-muted-botanica small mb-0"><asp:Label ID="lblCare" runat="server"></asp:Label></p>
                            </div>
                            <div class="mb-3">
                                <label class="form-label small fw-bold text-botanica">Tùy chọn chậu / gói chăm sóc đi kèm</label>
                                <asp:DropDownList ID="ddlVariant" runat="server" CssClass="form-select form-select-sm" style="max-width:340px;">
                                    <asp:ListItem Value="Chậu tiêu chuẩn">Chậu tiêu chuẩn (Mặc định)</asp:ListItem>
                                    <asp:ListItem Value="Chậu gốm sứ trắng cao cấp">Chậu gốm sứ trắng cao cấp (Ghi chú đơn)</asp:ListItem>
                                    <asp:ListItem Value="Chậu đất nung kèm đĩa lót">Chậu đất nung kèm đĩa lót (Ghi chú đơn)</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="d-flex flex-wrap align-items-center gap-2">
                                <asp:TextBox ID="txtQty" runat="server" Text="1" TextMode="Number" CssClass="form-control" style="width:90px;"></asp:TextBox>
                                <asp:Button ID="btnAddCart" runat="server" Text="+ Thêm vào giỏ" OnClick="btnAddCart_Click" CssClass="btn btn-botanica px-4" />
                                <asp:Button ID="btnBuyNow" runat="server" Text="Mua ngay" OnClick="btnBuyNow_Click" CssClass="btn btn-outline-botanica px-4" />
                            </div>
                            <asp:Label ID="lblCartMsg" runat="server" CssClass="small d-block mt-2"></asp:Label>
                        </div>
                    </div>
                </div>

                <!-- Đánh giá sản phẩm -->
                <div class="surface-card p-4 mb-4">
                    <h5 class="fw-bold text-botanica mb-3">Đánh giá từ khách hàng đã mua</h5>
                    <asp:Panel ID="pnlReviewForm" runat="server" CssClass="mb-4 pb-3 border-bottom">
                        <asp:HiddenField ID="hfEditReviewId" runat="server" />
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
                            <div class="col-md-7">
                                <label class="form-label small fw-semibold">Nhận xét của bạn</label>
                                <asp:TextBox ID="txtComment" runat="server" CssClass="form-control form-control-sm" placeholder="Chia sẻ cảm nhận về cây cảnh (chỉ áp dụng sau khi đơn đã hoàn thành)..."></asp:TextBox>
                            </div>
                            <div class="col-md-3 d-flex gap-1">
                                <asp:Button ID="btnSubmitReview" runat="server" Text="Gửi đánh giá" OnClick="btnSubmitReview_Click" CssClass="btn btn-botanica btn-sm flex-grow-1" />
                                <asp:Button ID="btnCancelEditReview" runat="server" Text="Hủy" Visible="false" OnClick="btnCancelEditReview_Click" CssClass="btn btn-outline-secondary btn-sm" CausesValidation="false" />
                            </div>
                        </div>
                        <asp:Label ID="lblReviewMsg" runat="server" CssClass="small d-block mt-2"></asp:Label>
                    </asp:Panel>

                    <asp:Repeater ID="rptReviews" runat="server" OnItemCommand="rptReviews_ItemCommand">
                        <ItemTemplate>
                            <div class="border-bottom py-2">
                                <div class="d-flex justify-content-between align-items-center">
                                    <strong><%# Eval("HoTen") %></strong>
                                    <div class="d-flex align-items-center gap-2">
                                        <small class="text-muted"><%# Eval("NgayDanhGia", "{0:dd/MM/yyyy}") %></small>
                                        <asp:LinkButton runat="server" CommandName="EditMyReview" CommandArgument='<%# Eval("MaDanhGia") %>'
                                            Visible='<%# Convert.ToBoolean(Eval("IsMine")) %>'
                                            CssClass="btn btn-link btn-sm p-0 text-primary text-decoration-none" CausesValidation="false">Sửa</asp:LinkButton>
                                        <asp:LinkButton runat="server" CommandName="DeleteMyReview" CommandArgument='<%# Eval("MaDanhGia") %>'
                                            Visible='<%# Convert.ToBoolean(Eval("IsMine")) %>'
                                            OnClientClick="return confirm('Xóa đánh giá của bạn?');"
                                            CssClass="btn btn-link btn-sm p-0 text-danger text-decoration-none" CausesValidation="false">Xóa</asp:LinkButton>
                                    </div>
                                </div>
                                <div class="rating-text small mb-1"><%# Eval("SoSao") %> / 5 sao</div>
                                <p class="mb-1 small"><%# Eval("NhanXet") %></p>
                                <div class="p-2 bg-botanica-soft rounded-3 small text-botanica" runat="server" visible='<%# !string.IsNullOrEmpty(Eval("AdminReply") as string) %>'>
                                    <strong>Phản hồi từ BOTANICA:</strong> <%# Eval("AdminReply") %>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Label ID="lblNoReviews" runat="server" Visible="false" CssClass="text-muted small" Text="Chưa có đánh giá nào cho sản phẩm này."></asp:Label>
                </div>

                <!-- Sản phẩm liên quan -->
                <asp:Panel ID="pnlRelated" runat="server" Visible="false" CssClass="surface-card p-4">
                    <h5 class="fw-bold text-botanica mb-3">Sản phẩm liên quan</h5>
                    <div class="row g-3">
                        <asp:Repeater ID="rptRelated" runat="server">
                            <ItemTemplate>
                                <div class="col-6 col-md-3">
                                    <a href='<%# "ChiTietSanPham.aspx?id=" + Eval("MaSanPham") %>' class="text-decoration-none">
                                        <div class="product-card h-100">
                                            <div class="product-img-wrap" style="height:155px;">
                                                <img src='<%# Eval("AnhDaiDien") %>' alt='<%# Eval("TenSanPham") %>' loading="lazy" />
                                            </div>
                                            <div class="card-body p-2">
                                                <div class="small fw-bold text-truncate" style="color: var(--botanica-text);"><%# Eval("TenSanPham") %></div>
                                                <div class="price-current" style="font-size: 0.95rem;"><%# string.Format("{0:N0}đ", Eval("GiaBan")) %></div>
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
        // Đổi ảnh hiển thị chính khi người dùng bấm vào ảnh thu nhỏ trong thư viện ảnh
        function doiAnhChinh(src) {
            var mainImg = document.getElementById('<%= imgMain.ClientID %>');
            if (mainImg) mainImg.src = src;
        }
    </script>
</body>
</html>
