<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Trangchu_Cua hang.aspx.cs" Inherits="BOTANICA_Web.Default" %>

<!DOCTYPE html>
<html lang="vi">

<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>BOTANICA • Cửa Hàng Cây Cảnh Online</title>
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/style.css?v=4" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">
        <!-- Top Bar -->
        <div class="top-bar py-2">
            <div class="container d-flex flex-wrap justify-content-between align-items-center gap-2">
                <div class="d-flex flex-wrap align-items-center gap-3">
                    <span class="d-inline-flex align-items-center gap-1 fw-semibold">
                        <svg class="icon-svg-sm" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <path d="M11 20A7 7 0 0 1 9.8 6.1C15.5 5 17 4.48 19 2c1 2 2 4.18 2 8 0 5.5-4.78 10-10 10Z" />
                            <path d="M2 21c0-3 1.85-5.36 5.08-6C9.5 14.52 12 13 13 12" />
                        </svg>
                        BOTANICA Garden
                    </span>
                    <a href="CamNangChamSocCay_LienHe.aspx" class="top-link">Cẩm nang &amp; Liên hệ</a>
                    <a href="GioHang_ThanhToan.aspx" class="top-link">Giỏ hàng &amp; Thanh toán</a>
                </div>
                <div class="d-flex flex-wrap align-items-center gap-2">
                    <asp:Label ID="lblUser" runat="server" CssClass="small"></asp:Label>
                    <asp:HyperLink ID="lnkProfile" runat="server" NavigateUrl="TaiKhoanCaNhan_LichSuDonHang.aspx" Visible="false"
                        CssClass="btn btn-sm btn-outline-light py-0 px-2">Tài khoản &amp; Đơn hàng</asp:HyperLink>
                    <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="Login.aspx"
                        CssClass="btn btn-sm btn-outline-light py-0 px-2">Đăng nhập / Đăng ký</asp:HyperLink>
                    <asp:HyperLink ID="lnkAdmin" runat="server" NavigateUrl="Admin.aspx" Visible="false"
                        CssClass="btn btn-sm btn-warning py-0 px-2">Trang Admin</asp:HyperLink>
                    <asp:Button ID="btnLogout" runat="server" Text="Thoát" Visible="false" OnClick="btnLogout_Click"
                        CssClass="btn btn-sm btn-outline-light py-0 px-2" />
                </div>
            </div>
        </div>

        <!-- Navbar -->
        <nav class="navbar navbar-expand-lg navbar-botanica sticky-top">
            <div class="container d-flex flex-wrap justify-content-between align-items-center gap-3">
                <a class="brand-logo" href="Trangchu_Cua hang.aspx">
                    <div class="brand-circle" aria-hidden="true">
                        <svg class="icon-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
                            <path d="M7 20h10" />
                            <path d="M10 20c5.5-2.5.8-6.4 3-10" />
                            <path d="M9.5 9.4c1.1.8 1.8 2.2 2.3 3.7-2 .4-3.5.4-4.8-.3-1.2-.6-2.3-1.9-3-4.2 2.8-.5 4.4 0 5.5.8z" />
                            <path d="M14.1 6a7 7 0 0 0-1.1 4c1.9-.1 3.3-.6 4.3-1.4 1-1 1.6-2.3 1.7-4.6-2.7.1-4 1-4.9 2z" />
                        </svg>
                    </div>
                    <div>
                        <div class="brand-name">botanica</div>
                        <div class="brand-slogan">enhance your space with plants</div>
                    </div>
                </a>

                <div class="d-flex flex-wrap align-items-center gap-3">
                    <a href="#products" class="text-decoration-none fw-semibold small text-botanica d-none d-md-inline">Sản phẩm</a>
                    <a href="CamNangChamSocCay_LienHe.aspx" class="text-decoration-none fw-semibold small text-muted-botanica d-none d-md-inline">Cẩm nang</a>
                    <a href="CamNangChamSocCay_LienHe.aspx#contact" class="text-decoration-none fw-semibold small text-muted-botanica d-none d-md-inline">Liên hệ</a>
                    <asp:LinkButton ID="btnToggleCart" runat="server" OnClick="btnToggleCart_Click"
                        CssClass="btn btn-cream btn-sm d-inline-flex align-items-center gap-2 px-3 py-2" CausesValidation="false">
                        <svg class="icon-svg-sm" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <path d="M6 2 3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4Z" />
                            <path d="M3 6h18" />
                            <path d="M16 10a4 4 0 0 1-8 0" />
                        </svg>
                        <span>Giỏ nhanh</span>
                        <asp:Label ID="lblCartCountBadge" runat="server"
                            CssClass="badge rounded-pill text-bg-warning" Text="0"></asp:Label>
                    </asp:LinkButton>
                </div>
            </div>
        </nav>

        <!-- Hero Banner -->
        <section class="container my-4">
            <div class="hero-banner">
                <img src="images/banner.jpg" alt="Không gian xanh BOTANICA" />
                <div class="hero-overlay">
                    <div class="text-white">
                        <h1 class="hero-title mb-2">Mang Thiên Nhiên Vào Không Gian Sống</h1>
                        <p class="hero-subtitle mb-4">Cây cảnh nội thất, cây phong thủy để bàn và chậu gốm tuyển chọn kèm hướng dẫn chăm sóc chi tiết.</p>
                        <div class="d-flex flex-wrap align-items-center gap-2">
                            <a href="#products" class="btn btn-botanica px-4 py-2">Khám phá cây cảnh</a>
                            <a href="GioHang_ThanhToan.aspx" class="btn btn-cream px-4 py-2">Mở giỏ hàng &rarr;</a>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <!-- Error / Alert Box -->
        <div class="container">
            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger rounded-3">
                <asp:Label ID="lblError" runat="server"></asp:Label>
            </asp:Panel>
            <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success rounded-3">
                <asp:Label ID="lblSuccess" runat="server"></asp:Label>
            </asp:Panel>
        </div>

        <!-- Filter Toolbar -->
        <section class="container mb-4">
            <div class="filter-bar-card">
                <div class="row g-2 align-items-center">
                    <div class="col-12 col-md-4 col-lg-3">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control form-control-sm"
                            placeholder="Tìm tên cây cảnh..." aria-label="Tìm tên cây cảnh"></asp:TextBox>
                    </div>
                    <div class="col-6 col-md-4 col-lg-2">
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select form-select-sm"
                            AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" aria-label="Danh mục cây cảnh"></asp:DropDownList>
                    </div>
                    <div class="col-6 col-md-4 col-lg-2">
                        <div class="input-group input-group-sm">
                            <asp:TextBox ID="txtMinPrice" runat="server" CssClass="form-control" placeholder="Giá từ" aria-label="Giá tối thiểu"></asp:TextBox>
                            <asp:TextBox ID="txtMaxPrice" runat="server" CssClass="form-control" placeholder="Đến" aria-label="Giá tối đa"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-6 col-md-3 col-lg-2">
                        <asp:DropDownList ID="ddlMinStars" runat="server" CssClass="form-select form-select-sm"
                            AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" aria-label="Lọc theo đánh giá">
                            <asp:ListItem Value="0">Mọi đánh giá</asp:ListItem>
                            <asp:ListItem Value="4">Từ 4 sao</asp:ListItem>
                            <asp:ListItem Value="3">Từ 3 sao</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-6 col-md-3 col-lg-2">
                        <asp:DropDownList ID="ddlSort" runat="server" CssClass="form-select form-select-sm"
                            AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" aria-label="Sắp xếp sản phẩm">
                            <asp:ListItem Value="popular">Bán chạy nhất</asp:ListItem>
                            <asp:ListItem Value="newest">Mới nhất</asp:ListItem>
                            <asp:ListItem Value="price_asc">Giá tăng dần</asp:ListItem>
                            <asp:ListItem Value="price_desc">Giá giảm dần</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-12 col-md-6 col-lg-1 d-grid">
                        <asp:Button ID="btnSearch" runat="server" Text="Lọc" OnClick="btnSearch_Click"
                            CssClass="btn btn-botanica btn-sm" />
                    </div>
                    <div class="col-12 d-flex flex-wrap align-items-center gap-3 pt-1">
                        <div class="form-check form-check-inline mb-0 small">
                            <asp:CheckBox ID="chkNewOnly" runat="server" AutoPostBack="true" OnCheckedChanged="FilterChanged" CssClass="form-check-input" />
                            <label class="form-check-label text-muted-botanica" for="<%= chkNewOnly.ClientID %>">Chỉ cây mới</label>
                        </div>
                        <div class="form-check form-check-inline mb-0 small">
                            <asp:CheckBox ID="chkDiscountOnly" runat="server" AutoPostBack="true" OnCheckedChanged="FilterChanged" CssClass="form-check-input" />
                            <label class="form-check-label text-muted-botanica" for="<%= chkDiscountOnly.ClientID %>">Đang giảm giá</label>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <!-- Product Grid & Cart -->
        <section class="container my-4" id="products">
            <div class="row g-4">
                <!-- Danh sách sản phẩm -->
                <div id="productGridCol" runat="server" class="col-12">
                    <div class="d-flex flex-wrap justify-content-between align-items-baseline gap-2 mb-3">
                        <h2 class="h3 fw-bold text-botanica mb-0">Bộ sưu tập cây cảnh</h2>
                        <span class="small text-muted-botanica">
                            <asp:Label ID="lblTotalItems" runat="server"></asp:Label>
                        </span>
                    </div>
                    <div class="row g-3 g-lg-4">
                        <asp:Repeater ID="rptProducts" runat="server" OnItemCommand="rptProducts_ItemCommand">
                            <ItemTemplate>
                                <div class="col-12 col-sm-6 col-md-4">
                                    <article class="card product-card h-100 position-relative">
                                        <span class="badge-botanica-new position-absolute top-0 start-0 m-3"
                                            style="z-index:2;" runat="server"
                                            visible='<%# Convert.ToBoolean(Eval("LaSanPhamMoi")) %>'>Mới</span>
                                        <a href='<%# "ChiTietSanPham.aspx?id=" + Eval("MaSanPham") %>'
                                            class="product-img-wrap d-block">
                                            <img src='<%# Eval("AnhDaiDien") %>' alt='<%# Eval("TenSanPham") %>' loading="lazy" />
                                        </a>
                                        <div class="card-body p-3 d-flex flex-column">
                                            <div class="d-flex justify-content-between align-items-center gap-2 mb-2">
                                                <span class="category-pill"><%# Eval("TenDanhMuc") %></span>
                                                <small class="rating-text" runat="server"
                                                    visible='<%# Convert.ToInt32(Eval("ReviewCount")) > 0 %>'>
                                                    &#9733; <%# string.Format("{0:0.0}", Eval("AvgStars")) %> (<%# Eval("ReviewCount") %>)
                                                </small>
                                            </div>
                                            <a href='<%# "ChiTietSanPham.aspx?id=" + Eval("MaSanPham") %>'
                                                class="text-decoration-none">
                                                <h3 class="product-title mb-2"><%# Eval("TenSanPham") %></h3>
                                            </a>
                                            <div class="d-flex align-items-baseline gap-2 mb-1">
                                                <span class="price-current"><%# string.Format("{0:N0}đ", Eval("GiaBan")) %></span>
                                                <small class="price-original text-decoration-line-through"
                                                    runat="server" visible='<%# Eval("GiaGoc") != null %>'>
                                                    <%# Eval("GiaGoc") != null ? string.Format("{0:N0}đ", Eval("GiaGoc")) : "" %>
                                                </small>
                                            </div>
                                            <div class="small text-muted-botanica mb-3">Còn lại: <strong><%# Eval("SoLuong") %></strong> chậu</div>
                                            <div class="mt-auto d-flex gap-2">
                                                <asp:Button ID="btnAddCart" runat="server" Text="+ Thêm giỏ"
                                                    CommandName="AddToCart" CommandArgument='<%# Eval("MaSanPham") %>'
                                                    CssClass="btn btn-botanica btn-sm flex-grow-1 py-2" />
                                                <asp:Button runat="server" Text="Mua ngay"
                                                    CommandName="BuyNow" CommandArgument='<%# Eval("MaSanPham") %>'
                                                    CssClass="btn btn-outline-botanica btn-sm py-2 px-3" />
                                            </div>
                                        </div>
                                    </article>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <!-- Phân trang -->
                    <nav class="store-pager" aria-label="Phân trang sản phẩm">
                        <asp:Button ID="btnPrevPage" runat="server" Text="&laquo; Trước" OnClick="btnPrevPage_Click"
                            CssClass="btn btn-outline-botanica btn-sm px-3" />
                        <asp:Label ID="lblPageInfo" runat="server" CssClass="store-pager-info"></asp:Label>
                        <asp:Button ID="btnNextPage" runat="server" Text="Sau &raquo;" OnClick="btnNextPage_Click"
                            CssClass="btn btn-outline-botanica btn-sm px-3" />
                    </nav>
                </div>

                <!-- Giỏ hàng & Đặt hàng nhanh -->
                <asp:Panel ID="pnlCartSection" runat="server" Visible="false" CssClass="col-lg-4">
                    <div class="surface-card p-3 p-md-4 sticky-top" style="top: 84px;">
                        <div class="d-flex justify-content-between align-items-center border-bottom pb-2 mb-3">
                            <h5 class="fw-bold text-botanica mb-0 d-inline-flex align-items-center gap-2">
                                <svg class="icon-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                    <path d="M6 2 3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4Z" />
                                    <path d="M3 6h18" />
                                    <path d="M16 10a4 4 0 0 1-8 0" />
                                </svg>
                                Giỏ hàng nhanh
                            </h5>
                            <asp:LinkButton ID="btnCloseCart" runat="server" OnClick="btnCloseCart_Click"
                                CssClass="btn-close" aria-label="Đóng" CausesValidation="false"></asp:LinkButton>
                        </div>
                        <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="false"
                            CssClass="table table-sm align-middle" OnRowCommand="gvCart_RowCommand"
                            EmptyDataText="Giỏ hàng đang trống.">
                            <Columns>
                                <asp:BoundField DataField="TenSanPham" HeaderText="Sản phẩm" />
                                <asp:TemplateField HeaderText="SL">
                                    <ItemTemplate>
                                        <div class="d-flex align-items-center gap-1">
                                            <asp:LinkButton runat="server" CommandName="DecQty"
                                                CommandArgument='<%# Eval("MaSanPham") %>'
                                                CssClass="btn btn-outline-secondary btn-sm qty-btn" aria-label="Giảm số lượng">-</asp:LinkButton>
                                            <span class="px-1 fw-semibold"><%# Eval("SoLuong") %></span>
                                            <asp:LinkButton runat="server" CommandName="IncQty"
                                                CommandArgument='<%# Eval("MaSanPham") %>'
                                                CssClass="btn btn-outline-secondary btn-sm qty-btn" aria-label="Tăng số lượng">+</asp:LinkButton>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ThanhTien" HeaderText="Tiền" DataFormatString="{0:N0}đ" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" CommandName="RemoveItem"
                                            CommandArgument='<%# Eval("MaSanPham") %>'
                                            CssClass="btn btn-sm btn-outline-danger qty-btn text-decoration-none fw-bold" aria-label="Xóa sản phẩm">&times;</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                        <!-- Mã khuyến mãi -->
                        <div class="input-group input-group-sm mb-2">
                            <asp:TextBox ID="txtPromoCode" runat="server" CssClass="form-control"
                                placeholder="Mã giảm giá (VD: BOTANICA10)"></asp:TextBox>
                            <asp:Button ID="btnApplyPromo" runat="server" Text="Áp dụng"
                                OnClick="btnApplyPromo_Click" CssClass="btn btn-outline-botanica" />
                        </div>
                        <asp:Label ID="lblPromoMsg" runat="server" CssClass="small d-block mb-2"></asp:Label>

                        <!-- Danh sách mã khuyến mãi khả dụng -->
                        <asp:Panel ID="pnlAvailablePromos" runat="server" Visible="false"
                            CssClass="mb-3 p-2 rounded-3" style="background-color: var(--botanica-cream);">
                            <div class="small fw-semibold text-botanica mb-1">Mã giảm giá hiện có:</div>
                            <asp:Repeater ID="rptAvailablePromos" runat="server" OnItemCommand="rptAvailablePromos_ItemCommand">
                                <ItemTemplate>
                                    <div class="d-flex justify-content-between align-items-center small py-1 border-bottom">
                                        <div>
                                            <span class="badge-botanica-promo"><%# Eval("MaCode") %></span>
                                            <span class="text-muted-botanica ms-1"><%# Eval("MoTaNgan") %></span>
                                        </div>
                                        <asp:LinkButton runat="server" CommandName="UsePromo" CommandArgument='<%# Eval("MaCode") %>'
                                            CssClass="btn btn-link btn-sm p-0 text-botanica fw-semibold text-decoration-none">Dùng mã</asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>

                        <div class="small text-muted-botanica d-flex justify-content-between">
                            <span>Tạm tính:</span>
                            <asp:Label ID="lblSubTotal" runat="server" Text="0đ"></asp:Label>
                        </div>
                        <div class="small text-danger d-flex justify-content-between">
                            <span>Giảm giá:</span>
                            <asp:Label ID="lblDiscount" runat="server" Text="0đ"></asp:Label>
                        </div>
                        <div class="small text-muted-botanica d-flex justify-content-between">
                            <span>Phí vận chuyển (Miễn phí &ge; 500k):</span>
                            <asp:Label ID="lblShipFee" runat="server" Text="0đ"></asp:Label>
                        </div>
                        <div class="d-flex justify-content-between fw-bold fs-5 text-botanica my-2">
                            <span>Tổng tiền:</span>
                            <asp:Label ID="lblCartTotal" runat="server" Text="0đ"></asp:Label>
                        </div>

                        <hr />
                        <h6 class="fw-bold mb-2">Thông tin đặt hàng</h6>
                        <asp:DropDownList ID="ddlSavedAddress" runat="server" Visible="false" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlSavedAddress_SelectedIndexChanged"
                            CssClass="form-select form-select-sm mb-2"></asp:DropDownList>
                        <asp:TextBox ID="txtReceiverName" runat="server" CssClass="form-control form-control-sm mb-2" placeholder="Tên người nhận"></asp:TextBox>
                        <asp:TextBox ID="txtReceiverPhone" runat="server" CssClass="form-control form-control-sm mb-2" placeholder="Số điện thoại"></asp:TextBox>
                        <asp:TextBox ID="txtReceiverAddress" runat="server" CssClass="form-control form-control-sm mb-2" placeholder="Địa chỉ giao hàng"></asp:TextBox>
                        <asp:TextBox ID="txtOrderNote" runat="server" CssClass="form-control form-control-sm mb-2" placeholder="Ghi chú đơn hàng"></asp:TextBox>
                        <asp:DropDownList ID="ddlPayment" runat="server" CssClass="form-select form-select-sm mb-3">
                            <asp:ListItem Value="Thanh toán khi nhận hàng (COD)">Thanh toán khi nhận hàng (COD)</asp:ListItem>
                            <asp:ListItem Value="Chuyển khoản ngân hàng">Chuyển khoản ngân hàng</asp:ListItem>
                            <asp:ListItem Value="Thanh toán trực tuyến">Thanh toán trực tuyến</asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnCheckout" runat="server" Text="Đặt hàng ngay" OnClick="btnCheckout_Click" CssClass="btn btn-botanica w-100 mb-2 py-2" />
                        <a href="GioHang_ThanhToan.aspx" class="btn btn-outline-botanica btn-sm w-100">Mở trang Giỏ hàng đầy đủ</a>

                        <!-- Hướng dẫn thanh toán chuyển khoản / trực tuyến -->
                        <asp:Panel ID="pnlPaymentGuide" runat="server" Visible="false"
                            CssClass="mt-3 p-3 rounded-3 small" style="background-color: var(--botanica-sage-soft); border: 1px solid var(--botanica-sage);">
                            <div class="fw-bold text-botanica mb-1 d-inline-flex align-items-center gap-1">
                                <svg class="icon-svg-sm" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                    <rect width="20" height="14" x="2" y="5" rx="2" />
                                    <line x1="2" x2="22" y1="10" y2="10" />
                                </svg>
                                Hướng dẫn <asp:Label ID="lblPayMethodTitle" runat="server"></asp:Label>
                            </div>
                            <div>Ngân hàng: <strong>Vietcombank - CN TP.HCM</strong></div>
                            <div>Số tài khoản: <strong>1029384756</strong> (BOTANICA GARDEN)</div>
                            <div>Số tiền: <strong class="text-danger"><asp:Label ID="lblPayAmount" runat="server"></asp:Label></strong></div>
                            <div>Nội dung CK: <strong class="text-primary">BOTANICA #<asp:Label ID="lblPayOrderCode" runat="server"></asp:Label></strong></div>
                        </asp:Panel>
                    </div>
                </asp:Panel>
            </div>
        </section>

        <!-- Cẩm nang & Hỗ trợ khách hàng -->
        <section class="container my-5">
            <div class="row g-4">
                <div class="col-md-4">
                    <div class="editorial-card d-flex flex-column">
                        <div class="editorial-icon-badge" aria-hidden="true">
                            <svg class="icon-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round">
                                <path d="M7 20h10" />
                                <path d="M10 20c5.5-2.5.8-6.4 3-10" />
                                <path d="M9.5 9.4c1.1.8 1.8 2.2 2.3 3.7-2 .4-3.5.4-4.8-.3-1.2-.6-2.3-1.9-3-4.2 2.8-.5 4.4 0 5.5.8z" />
                                <path d="M14.1 6a7 7 0 0 0-1.1 4c1.9-.1 3.3-.6 4.3-1.4 1-1 1.6-2.3 1.7-4.6-2.7.1-4 1-4.9 2z" />
                            </svg>
                        </div>
                        <h3 class="h5 fw-bold text-botanica mb-2">Về BOTANICA Garden</h3>
                        <p class="small text-muted-botanica mb-3">Chuyên cung cấp cây cảnh văn phòng, cây phong thủy, chậu gốm sứ và giá thể trồng cây chất lượng cao với chính sách bảo hành cây khỏe 7 ngày.</p>
                        <a href="CamNangChamSocCay_LienHe.aspx" class="small text-botanica fw-semibold text-decoration-none mt-auto">Xem chi tiết &rarr;</a>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="editorial-card d-flex flex-column">
                        <div class="editorial-icon-badge" aria-hidden="true">
                            <svg class="icon-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round">
                                <path d="M12 22a7 7 0 0 0 7-7c0-2-1-3.9-3-5.5s-3.5-4-4-6.5c-.5 2.5-2 4.9-4 6.5C6 11.1 5 13 5 15a7 7 0 0 0 7 7z" />
                            </svg>
                        </div>
                        <h3 class="h5 fw-bold text-botanica mb-2">Cẩm nang chăm sóc</h3>
                        <p class="small text-muted-botanica mb-3">Kiểm tra độ ẩm đất trước khi tưới, ưu tiên ánh sáng tán xạ cho cây nội thất và bón phân hữu cơ tan chậm định kỳ mỗi tháng.</p>
                        <a href="CamNangChamSocCay_LienHe.aspx" class="small text-botanica fw-semibold text-decoration-none mt-auto">Đọc các bài viết &rarr;</a>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="editorial-card d-flex flex-column">
                        <div class="editorial-icon-badge" aria-hidden="true">
                            <svg class="icon-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round">
                                <path d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.84 12.84 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.84 12.84 0 0 0 2.81.7A2 2 0 0 1 22 16.92z" />
                            </svg>
                        </div>
                        <h3 class="h5 fw-bold text-botanica mb-2">Liên hệ &amp; Hỗ trợ</h3>
                        <p class="small text-muted-botanica mb-1">Địa chỉ: 256 Bình Thành, Q. Bình Tân, TP.HCM</p>
                        <p class="small text-muted-botanica mb-3">Hotline: <strong>0838 369 639</strong> &bull; Email: <strong>admin@botanica.vn</strong></p>
                        <a href="CamNangChamSocCay_LienHe.aspx#contact" class="small text-botanica fw-semibold text-decoration-none mt-auto">Gửi câu hỏi / Liên hệ &rarr;</a>
                    </div>
                </div>
            </div>
        </section>

        <footer class="footer-botanica py-4 mt-5 text-center small">
            <div class="container">
                &copy; 2026 BOTANICA Garden &bull; Không gian xanh cho ngôi nhà của bạn
            </div>
        </footer>
    </form>
    <script src="Bootstrap/js/bootstrap.bundle.min.js"></script>
</body>

</html>
