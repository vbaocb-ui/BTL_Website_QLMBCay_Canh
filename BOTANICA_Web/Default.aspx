<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BOTANICA_Web.Default" %>

    <!DOCTYPE html>
    <html lang="vi">

    <head runat="server">
        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1.0" />
        <title>BOTANICA • Cửa Hàng Cây Cảnh Online</title>
        <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
        <link href="css/style.css?v=3" rel="stylesheet" />
    </head>

    <body>
        <form id="form1" runat="server">
            <!-- Top Bar -->
            <div class="top-bar py-1">
                <div class="container d-flex flex-wrap justify-content-between align-items-center">
                    <div>
                        <span>&#127807; BOTANICA</span>
                    </div>
                    <div class="d-flex align-items-center gap-2">
                        <asp:Label ID="lblUser" runat="server" CssClass="small"></asp:Label>
                        <asp:HyperLink ID="lnkProfile" runat="server" NavigateUrl="CustomerProfile.aspx" Visible="false"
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
            <nav class="navbar navbar-expand-lg navbar-botanica sticky-top shadow-sm">
                <div class="container flex-wrap gap-2">
                    <a class="brand-logo" href="Default.aspx">
                        <div class="brand-circle">&#127793;</div>
                        <div>
                            <div class="brand-name">botanica</div>
                            <div class="brand-slogan">enhance your space with plants</div>
                        </div>
                    </a>

                    <div class="d-flex flex-wrap align-items-center gap-2 ms-auto">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control form-control-sm"
                            placeholder="Tìm tên cây cảnh..." Width="160px"></asp:TextBox>
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select form-select-sm"
                            AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" Width="150px"></asp:DropDownList>
                        <asp:TextBox ID="txtMinPrice" runat="server" CssClass="form-control form-control-sm"
                            placeholder="Giá từ" Width="90px"></asp:TextBox>
                        <asp:TextBox ID="txtMaxPrice" runat="server" CssClass="form-control form-control-sm"
                            placeholder="Đến" Width="90px"></asp:TextBox>
                        <asp:DropDownList ID="ddlSort" runat="server" CssClass="form-select form-select-sm"
                            AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" Width="135px">
                            <asp:ListItem Value="popular">Bán chạy nhất</asp:ListItem>
                            <asp:ListItem Value="newest">Mới nhất</asp:ListItem>
                            <asp:ListItem Value="price_asc">Giá tăng dần</asp:ListItem>
                            <asp:ListItem Value="price_desc">Giá giảm dần</asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnSearch" runat="server" Text="Lọc" OnClick="btnSearch_Click"
                            CssClass="btn btn-botanica btn-sm" />
                    </div>
                </div>
            </nav>

            <!-- Hero Banner -->
            <section class="container my-3">
                <div class="hero-banner shadow-sm">
                    <img src="images/banner.jpg" alt="BOTANICA Banner" />
                    <div class="hero-overlay">
                        <div class="col-12 text-white">
                            <h1 class="fw-bold mb-3"
                                style="font-size: clamp(1.35rem, 2.8vw, 2.25rem); white-space: nowrap;">Mang Thiên Nhiên
                                Vào Không Gian Sống</h1>
                            <div class="d-flex flex-wrap align-items-center gap-2">
                                <a href="#products" class="btn btn-botanica px-4 py-2">Xem danh sách cây</a>
                                <asp:LinkButton ID="btnToggleCart" runat="server" OnClick="btnToggleCart_Click"
                                    CssClass="btn btn-light px-4 py-2" CausesValidation="false">
                                    &#128722; Giỏ hàng <asp:Label ID="lblCartCountBadge" runat="server"
                                        CssClass="badge bg-warning text-dark ms-1" Text="0"></asp:Label>
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
            </section>

            <!-- Error / Alert Box -->
            <div class="container">
                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger">
                    <asp:Label ID="lblError" runat="server"></asp:Label>
                </asp:Panel>
                <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success">
                    <asp:Label ID="lblSuccess" runat="server"></asp:Label>
                </asp:Panel>
            </div>

            <!-- Product Grid & Cart -->
            <section class="container my-4" id="products">
                <div class="row g-4">
                    <!-- Danh sách sản phẩm -->
                    <div id="productGridCol" runat="server" class="col-12">
                        <div class="d-flex justify-content-between align-items-center mb-3">
                            <h2 class="h4 fw-bold text-success mb-0">Sản phẩm cây cảnh</h2>
                            <small class="text-muted">
                                <asp:Label ID="lblTotalItems" runat="server"></asp:Label>
                            </small>
                        </div>
                        <div class="row g-3">
                            <asp:Repeater ID="rptProducts" runat="server" OnItemCommand="rptProducts_ItemCommand">
                                <ItemTemplate>
                                    <div class="col-12 col-sm-6 col-md-4">
                                        <div class="card product-card h-100 position-relative">
                                            <span class="badge bg-danger position-absolute top-0 start-0 m-2"
                                                style="z-index:2;" runat="server"
                                                visible='<%# Convert.ToBoolean(Eval("LaSanPhamMoi")) %>'>Mới</span>
                                            <a href='<%# "ProductDetail.aspx?id=" + Eval("MaSanPham") %>'
                                                class="product-img-wrap d-block">
                                                <img src='<%# Eval("AnhDaiDien") %>' alt='<%# Eval("TenSanPham") %>' />
                                            </a>
                                            <div class="card-body d-flex flex-column">
                                                <div class="d-flex justify-content-between align-items-center">
                                                    <small class="text-muted">
                                                        <%# Eval("TenDanhMuc") %>
                                                    </small>
                                                    <small class="text-warning fw-semibold" runat="server"
                                                        visible='<%# Convert.ToInt32(Eval("ReviewCount")) > 0 %>'>
                                                        &#9733; <%# string.Format("{0:0.0}", Eval("AvgStars")) %> (<%#
                                                                Eval("ReviewCount") %>)
                                                    </small>
                                                </div>
                                                <a href='<%# "ProductDetail.aspx?id=" + Eval("MaSanPham") %>'
                                                    class="text-decoration-none text-dark">
                                                    <h6 class="fw-bold mt-1 mb-2" style="min-height: 40px;">
                                                        <%# Eval("TenSanPham") %>
                                                    </h6>
                                                </a>
                                                <div class="mb-1">
                                                    <span class="price-current">
                                                        <%# string.Format("{0:N0}đ", Eval("GiaBan")) %>
                                                    </span>
                                                    <small class="text-muted text-decoration-line-through ms-1"
                                                        runat="server" visible='<%# Eval("GiaGoc") != null %>'>
                                                        <%# Eval("GiaGoc") !=null ? string.Format("{0:N0}đ",
                                                            Eval("GiaGoc")) : "" %>
                                                    </small>
                                                </div>
                                                <div class="small text-muted mb-3">Tồn kho: <strong>
                                                        <%# Eval("SoLuong") %>
                                                    </strong></div>
                                                <asp:Button ID="btnAddCart" runat="server" Text="+ Thêm vào giỏ"
                                                    CommandName="AddToCart" CommandArgument='<%# Eval("MaSanPham") %>'
                                                    CssClass="btn btn-botanica btn-sm mt-auto w-100" />
                                            </div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- Phân trang -->
                        <div class="d-flex justify-content-center align-items-center gap-2 mt-4">
                            <asp:Button ID="btnPrevPage" runat="server" Text="&laquo; Trước" OnClick="btnPrevPage_Click"
                                CssClass="btn btn-outline-success btn-sm" />
                            <asp:Label ID="lblPageInfo" runat="server" CssClass="small fw-semibold px-2"></asp:Label>
                            <asp:Button ID="btnNextPage" runat="server" Text="Sau &raquo;" OnClick="btnNextPage_Click"
                                CssClass="btn btn-outline-success btn-sm" />
                        </div>
                    </div>

                    <!-- Giỏ hàng & Đặt hàng nhanh (ẩn mặc định, hiện khi ấn Giỏ hàng) -->
                    <asp:Panel ID="pnlCartSection" runat="server" Visible="false" CssClass="col-lg-4">
                        <div class="card border-0 shadow-sm rounded-4 p-3 sticky-top" style="top: 80px;">
                            <div class="d-flex justify-content-between align-items-center border-bottom pb-2 mb-2">
                                <h5 class="fw-bold text-success mb-0">&#128722; Giỏ hàng của bạn</h5>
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
                                                    CssClass="btn btn-outline-secondary btn-sm py-0 px-1">-
                                                </asp:LinkButton>
                                                <span class="px-1 fw-semibold">
                                                    <%# Eval("SoLuong") %>
                                                </span>
                                                <asp:LinkButton runat="server" CommandName="IncQty"
                                                    CommandArgument='<%# Eval("MaSanPham") %>'
                                                    CssClass="btn btn-outline-secondary btn-sm py-0 px-1">+
                                                </asp:LinkButton>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ThanhTien" HeaderText="Tiền"
                                        DataFormatString="{0:N0}đ" />
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" CommandName="RemoveItem"
                                                CommandArgument='<%# Eval("MaSanPham") %>'
                                                CssClass="text-danger text-decoration-none fw-bold">&times;
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                            <!-- Mã khuyến mãi -->
                            <div class="input-group input-group-sm mb-2">
                                <asp:TextBox ID="txtPromoCode" runat="server" CssClass="form-control"
                                    placeholder="Mã giảm giá (VD: BOTANICA10)"></asp:TextBox>
                                <asp:Button ID="btnApplyPromo" runat="server" Text="Áp dụng"
                                    OnClick="btnApplyPromo_Click" CssClass="btn btn-outline-success" />
                            </div>
                            <asp:Label ID="lblPromoMsg" runat="server" CssClass="small d-block mb-2"></asp:Label>

                            <!-- Danh sách mã khuyến mãi khả dụng -->
                            <asp:Panel ID="pnlAvailablePromos" runat="server" Visible="false"
                                CssClass="mb-2 p-2 bg-light rounded-3">
                                <div class="small fw-semibold text-success mb-1">Mã giảm giá hiện có:</div>
                                <asp:Repeater ID="rptAvailablePromos" runat="server"
                                    OnItemCommand="rptAvailablePromos_ItemCommand">
                                    <ItemTemplate>
                                        <div
                                            class="d-flex justify-content-between align-items-center small py-1 border-bottom">
                                            <div>
                                                <span class="badge bg-success">
                                                    <%# Eval("MaCode") %>
                                                </span>
                                                <span class="text-muted ms-1">
                                                    <%# Eval("MoTaNgan") %>
                                                </span>
                                            </div>
                                            <asp:LinkButton runat="server" CommandName="UsePromo"
                                                CommandArgument='<%# Eval("MaCode") %>'
                                                CssClass="btn btn-link btn-sm p-0 text-success fw-semibold text-decoration-none">
                                                Dùng mã</asp:LinkButton>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </asp:Panel>

                            <div class="small text-muted d-flex justify-content-between">
                                <span>Tạm tính:</span>
                                <asp:Label ID="lblSubTotal" runat="server" Text="0đ"></asp:Label>
                            </div>
                            <div class="small text-danger d-flex justify-content-between">
                                <span>Giảm giá:</span>
                                <asp:Label ID="lblDiscount" runat="server" Text="0đ"></asp:Label>
                            </div>
                            <div class="d-flex justify-content-between fw-bold fs-5 text-success my-2">
                                <span>Tổng tiền:</span>
                                <asp:Label ID="lblCartTotal" runat="server" Text="0đ"></asp:Label>
                            </div>

                            <hr />
                            <h6 class="fw-bold mb-2">Thông tin đặt hàng</h6>
                            <asp:DropDownList ID="ddlSavedAddress" runat="server" Visible="false" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlSavedAddress_SelectedIndexChanged"
                                CssClass="form-select form-select-sm mb-2"></asp:DropDownList>
                            <asp:TextBox ID="txtReceiverName" runat="server"
                                CssClass="form-control form-control-sm mb-2" placeholder="Tên người nhận"></asp:TextBox>
                            <asp:TextBox ID="txtReceiverPhone" runat="server"
                                CssClass="form-control form-control-sm mb-2" placeholder="Số điện thoại"></asp:TextBox>
                            <asp:TextBox ID="txtReceiverAddress" runat="server"
                                CssClass="form-control form-control-sm mb-2" placeholder="Địa chỉ giao hàng">
                            </asp:TextBox>
                            <asp:TextBox ID="txtOrderNote" runat="server" CssClass="form-control form-control-sm mb-2"
                                placeholder="Ghi chú đơn hàng (VD: Giao giờ hành chính)"></asp:TextBox>
                            <asp:DropDownList ID="ddlPayment" runat="server" CssClass="form-select form-select-sm mb-3">
                                <asp:ListItem Value="Thanh toán khi nhận hàng (COD)">Thanh toán khi nhận hàng (COD)
                                </asp:ListItem>
                                <asp:ListItem Value="Chuyển khoản ngân hàng">Chuyển khoản ngân hàng</asp:ListItem>
                                <asp:ListItem Value="Thanh toán trực tuyến">Thanh toán trực tuyến</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btnCheckout" runat="server" Text="Đặt hàng ngay" OnClick="btnCheckout_Click"
                                CssClass="btn btn-botanica w-100" />

                            <!-- Hướng dẫn thanh toán chuyển khoản / trực tuyến -->
                            <asp:Panel ID="pnlPaymentGuide" runat="server" Visible="false"
                                CssClass="mt-3 p-3 bg-light border border-success rounded-3 small">
                                <div class="fw-bold text-success mb-1">&#128179; Hướng dẫn <asp:Label
                                        ID="lblPayMethodTitle" runat="server"></asp:Label>
                                </div>
                                <div>Ngân hàng: <strong>Vietcombank - CN TP.HCM</strong></div>
                                <div>Số tài khoản: <strong>1029384756</strong> (BOTANICA GARDEN)</div>
                                <div>Số tiền: <strong class="text-danger">
                                        <asp:Label ID="lblPayAmount" runat="server"></asp:Label>
                                    </strong></div>
                                <div>Nội dung CK: <strong class="text-primary">BOTANICA #<asp:Label ID="lblPayOrderCode"
                                            runat="server"></asp:Label></strong></div>
                                <div class="text-muted mt-1" style="font-size:0.75rem;">Đơn hàng sẽ được xác nhận ngay
                                    sau khi hệ thống nhận được thanh toán.</div>
                            </asp:Panel>
                        </div>
                    </asp:Panel>
                </div>
            </section>

            <!-- Cẩm nang & Hỗ trợ khách hàng -->
            <section class="container my-5">
                <div class="row g-4">
                    <div class="col-md-4">
                        <div class="p-4 bg-white rounded-4 shadow-sm h-100 border-top border-4 border-success">
                            <h5 class="fw-bold text-success">&#127793; Về BOTANICA Garden</h5>
                            <p class="small text-muted mb-0">Chuyên cung cấp cây cảnh văn phòng, cây phong thủy, chậu
                                gốm sứ và giá thể trồng cây chất lượng cao với chính sách bảo hành cây khỏe 7 ngày.</p>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="p-4 bg-white rounded-4 shadow-sm h-100 border-top border-4 border-success">
                            <h5 class="fw-bold text-success">&#128167; Cẩm nang chăm sóc</h5>
                            <p class="small text-muted mb-0">Kiểm tra độ ẩm đất trước khi tưới, ưu tiên ánh sáng tán xạ
                                cho cây nội thất và bón phân hữu cơ tan chậm định kỳ mỗi tháng.</p>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="p-4 bg-white rounded-4 shadow-sm h-100 border-top border-4 border-success">
                            <h5 class="fw-bold text-success">&#128222; Liên hệ &amp; Hỗ trợ</h5>
                            <p class="small text-muted mb-1">Địa chỉ: 256 Bình Thành, Q. Bình Tân, TP.HCM</p>
                            <p class="small text-muted mb-0">Hotline: <strong>0838 369 639</strong> &bull; Email:
                                <strong>admin@botanica.vn</strong>
                            </p>
                        </div>
                    </div>
                </div>
            </section>

            <footer class="footer-botanica py-4 mt-5 text-center small">
                &copy; 2026 BOTANICA
            </footer>
        </form>
        <script src="Bootstrap/js/bootstrap.bundle.min.js"></script>
    </body>

    </html>