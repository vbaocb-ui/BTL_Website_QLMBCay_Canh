<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="BOTANICA_Web.Admin" %>

<!DOCTYPE html>
<html lang="vi">

<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>BOTANICA Admin • Quản Trị Hệ Thống</title>
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/style.css?v=4" rel="stylesheet" />
    <style>
        .admin-thumb {
            width: 48px;
            height: 48px;
            object-fit: cover;
            border-radius: 8px;
            border: 1px solid #dee2e6;
        }

        .preview-img {
            max-width: 120px;
            max-height: 120px;
            object-fit: cover;
            border-radius: 10px;
            border: 1px solid #ced4da;
        }

        .chart-bar-wrap {
            display: flex;
            align-items: flex-end;
            gap: 16px;
            height: 220px;
            padding: 16px 12px 0;
            border-bottom: 2px solid #dee2e6;
            overflow-x: auto;
        }

        .chart-col {
            flex: 1;
            min-width: 64px;
            display: flex;
            flex-direction: column;
            align-items: center;
            height: 100%;
            justify-content: flex-end;
        }

        .chart-bar {
            width: 38px;
            background: linear-gradient(180deg, var(--botanica-green), var(--botanica-sage));
            border-radius: 6px 6px 0 0;
            transition: height .3s;
            min-height: 6px;
        }

        .chart-val {
            font-size: 0.72rem;
            font-weight: 600;
            color: var(--botanica-green);
            margin-bottom: 4px;
            white-space: nowrap;
        }

        .chart-lbl {
            font-size: 0.78rem;
            color: var(--botanica-muted);
            margin-top: 6px;
            font-weight: 500;
        }

        @media print {
            .no-print {
                display: none !important;
            }
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="container py-4">
            <!-- Header -->
            <div class="page-header-bar d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4 no-print">
                <div>
                    <h2 class="h4 fw-bold text-botanica mb-0">BOTANICA Admin &bull; Quản trị hệ thống</h2>
                    <small class="text-muted-botanica">Xin chào, <strong>
                            <asp:Label ID="lblAdminName" runat="server"></asp:Label>
                        </strong></small>
                </div>
                <div class="d-flex gap-2">
                    <a href="Trangchu_Cua hang.aspx" class="btn btn-outline-botanica btn-sm">Xem trang bán hàng</a>
                    <asp:Button ID="btnLogout" runat="server" Text="Đăng xuất" OnClick="btnLogout_Click"
                        CssClass="btn btn-danger btn-sm" CausesValidation="false" />
                </div>
            </div>

            <!-- Alert -->
            <asp:Panel ID="pnlAdminAlert" runat="server" Visible="false"
                CssClass="alert alert-success alert-dismissible fade show py-2 small no-print">
                <asp:Label ID="lblAdminAlert" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Nav Tabs -->
            <ul class="nav nav-pills flex-wrap gap-2 mb-4 no-print">
                <li class="nav-item">
                    <asp:LinkButton ID="tabOverview" runat="server" CommandArgument="Overview"
                        OnClick="SwitchTab_Click" CssClass="nav-link active" CausesValidation="false">Tổng quan &amp; Biểu đồ</asp:LinkButton>
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="tabProducts" runat="server" CommandArgument="Products"
                        OnClick="SwitchTab_Click" CssClass="nav-link" CausesValidation="false">Sản phẩm</asp:LinkButton>
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="tabOrders" runat="server" CommandArgument="Orders"
                        OnClick="SwitchTab_Click" CssClass="nav-link" CausesValidation="false">Đơn hàng</asp:LinkButton>
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="tabPromos" runat="server" CommandArgument="Promos"
                        OnClick="SwitchTab_Click" CssClass="nav-link" CausesValidation="false">Khuyến mãi</asp:LinkButton>
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="tabReviews" runat="server" CommandArgument="Reviews"
                        OnClick="SwitchTab_Click" CssClass="nav-link" CausesValidation="false">Đánh giá</asp:LinkButton>
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="tabAccounts" runat="server" CommandArgument="Accounts"
                        OnClick="SwitchTab_Click" CssClass="nav-link" CausesValidation="false">Tài khoản</asp:LinkButton>
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="tabSystem" runat="server" CommandArgument="System"
                        OnClick="SwitchTab_Click" CssClass="nav-link" CausesValidation="false">Hồ sơ, Liên hệ &amp; Nhật ký</asp:LinkButton>
                </li>
            </ul>

            <!-- TAB 1: TỔNG QUAN & BIỂU ĐỒ -->
            <asp:Panel ID="pnlTabOverview" runat="server" Visible="true">
                <div class="row g-3 mb-4">
                    <div class="col-6 col-md-3">
                        <div class="admin-kpi-card">
                            <div class="kpi-label">Doanh thu hoàn thành</div>
                            <div class="kpi-value text-botanica">
                                <asp:Label ID="lblRevenue" runat="server" Text="0đ"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="col-6 col-md-3">
                        <div class="admin-kpi-card">
                            <div class="kpi-label">Tổng đơn hàng</div>
                            <div class="kpi-value">
                                <asp:Label ID="lblOrderCount" runat="server" Text="0"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="col-6 col-md-3">
                        <div class="admin-kpi-card">
                            <div class="kpi-label">Sản phẩm (Sắp hết: <asp:Label ID="lblLowStockCount" runat="server" Text="0"></asp:Label>)</div>
                            <div class="kpi-value">
                                <asp:Label ID="lblProductCount" runat="server" Text="0"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="col-6 col-md-3">
                        <div class="admin-kpi-card">
                            <div class="kpi-label">Tài khoản</div>
                            <div class="kpi-value">
                                <asp:Label ID="lblAccountCount" runat="server" Text="0"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row g-4 mb-4">
                    <div class="col-lg-7">
                        <div class="surface-card p-4 h-100">
                            <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                                <h5 class="fw-bold text-botanica mb-0">Biểu đồ doanh thu theo tháng</h5>
                                <div class="d-flex flex-wrap align-items-center gap-2">
                                    <asp:DropDownList ID="ddlChartYear" runat="server"
                                        CssClass="form-select form-select-sm" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlChartYear_SelectedIndexChanged" Width="120px">
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtRevFrom" runat="server" TextMode="Date" CssClass="form-control form-control-sm" Width="130px" ToolTip="Từ ngày"></asp:TextBox>
                                    <asp:TextBox ID="txtRevTo" runat="server" TextMode="Date" CssClass="form-control form-control-sm" Width="130px" ToolTip="Đến ngày"></asp:TextBox>
                                    <asp:Button ID="btnFilterRevenue" runat="server" Text="Lọc" OnClick="btnFilterRevenue_Click" CssClass="btn btn-outline-botanica btn-sm" CausesValidation="false" />
                                    <asp:Button ID="btnExportRevenue" runat="server" Text="Xuất CSV" OnClick="btnExportRevenue_Click" CssClass="btn btn-botanica btn-sm" CausesValidation="false" />
                                </div>
                            </div>
                            <div class="chart-bar-wrap">
                                <asp:Repeater ID="rptRevenueChart" runat="server">
                                    <ItemTemplate>
                                        <div class="chart-col">
                                            <div class="chart-val"><%# Eval("LabelMoney") %></div>
                                            <asp:Panel runat="server" CssClass="chart-bar"
                                                Height='<%# System.Web.UI.WebControls.Unit.Percentage(Convert.ToDouble(Eval("Percent"))) %>' />
                                            <div class="chart-lbl"><%# Eval("MonthLabel") %></div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <asp:Label ID="lblNoChartData" runat="server" Visible="false"
                                CssClass="text-muted small mt-2" Text="Chưa có dữ liệu doanh thu hoàn thành."></asp:Label>
                        </div>
                    </div>
                    <div class="col-lg-5">
                        <div class="surface-card p-4 h-100">
                            <h5 class="fw-bold text-botanica mb-3">Top 5 sản phẩm bán chạy</h5>
                            <div class="table-responsive">
                            <asp:GridView ID="gvTopProducts" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-sm align-middle mb-0">
                                <Columns>
                                    <asp:BoundField DataField="TenSanPham" HeaderText="Sản phẩm" />
                                    <asp:BoundField DataField="LuotBan" HeaderText="Đã bán" />
                                    <asp:BoundField DataField="SoLuong" HeaderText="Tồn" />
                                </Columns>
                            </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Thống kê theo Danh mục & Phương thức thanh toán -->
                <div class="row g-4">
                    <div class="col-lg-6">
                        <div class="surface-card p-4 h-100">
                            <h5 class="fw-bold text-botanica mb-3">Doanh thu theo Danh mục</h5>
                            <div class="table-responsive">
                            <asp:GridView ID="gvRevByCategory" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-sm align-middle mb-0" EmptyDataText="Chưa có dữ liệu.">
                                <Columns>
                                    <asp:BoundField DataField="TenDanhMuc" HeaderText="Danh mục" />
                                    <asp:BoundField DataField="SoLuongBan" HeaderText="SL bán" />
                                    <asp:BoundField DataField="DoanhThu" HeaderText="Doanh thu" DataFormatString="{0:N0}đ" />
                                </Columns>
                            </asp:GridView>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-6">
                        <div class="surface-card p-4 h-100">
                            <h5 class="fw-bold text-botanica mb-3">Doanh thu theo Phương thức thanh toán</h5>
                            <div class="table-responsive">
                            <asp:GridView ID="gvRevByPayment" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-sm align-middle mb-0" EmptyDataText="Chưa có dữ liệu.">
                                <Columns>
                                    <asp:BoundField DataField="PhuongThuc" HeaderText="Phương thức" />
                                    <asp:BoundField DataField="SoDon" HeaderText="Số đơn" />
                                    <asp:BoundField DataField="DoanhThu" HeaderText="Doanh thu" DataFormatString="{0:N0}đ" />
                                </Columns>
                            </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- TAB 2: QUẢN LÝ SẢN PHẨM -->
            <asp:Panel ID="pnlTabProducts" runat="server" Visible="false">
                <!-- Cảnh báo tồn kho -->
                <asp:Panel ID="pnlStockWarning" runat="server" Visible="false" CssClass="alert alert-warning py-2 small mb-3">
                    <strong>Cảnh báo tồn kho:</strong>
                    <asp:Label ID="lblStockWarningText" runat="server"></asp:Label>
                </asp:Panel>

                <div class="surface-card p-4 mb-4">
                    <h5 class="fw-bold text-botanica mb-3">
                        <asp:Label ID="lblProductFormTitle" runat="server" Text="Thêm sản phẩm cây cảnh mới"></asp:Label>
                    </h5>
                    <asp:HiddenField ID="hfProductId" runat="server" />
                    <asp:HiddenField ID="hfOldImage" runat="server" />
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label small fw-semibold">Tên sản phẩm *</label>
                            <asp:TextBox ID="txtTenSP" runat="server" CssClass="form-control form-control-sm" placeholder="VD: Cây Kim Ngân"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label small fw-semibold">Danh mục *</label>
                            <asp:DropDownList ID="ddlDanhMuc" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">Giá bán *</label>
                            <asp:TextBox ID="txtGiaBan" runat="server" CssClass="form-control form-control-sm" placeholder="250000"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">Giá gốc</label>
                            <asp:TextBox ID="txtGiaGoc" runat="server" CssClass="form-control form-control-sm" placeholder="300000"></asp:TextBox>
                        </div>
                        <div class="col-md-1">
                            <label class="form-label small fw-semibold">SL *</label>
                            <asp:TextBox ID="txtSoLuong" runat="server" CssClass="form-control form-control-sm" Text="20"></asp:TextBox>
                        </div>

                        <div class="col-md-3">
                            <label class="form-label small fw-semibold">Kích thước</label>
                            <asp:TextBox ID="txtKichThuoc" runat="server" CssClass="form-control form-control-sm" placeholder="VD: Cao 40-50cm"></asp:TextBox>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label small fw-semibold">Mô tả sản phẩm</label>
                            <asp:TextBox ID="txtMoTaSP" runat="server" CssClass="form-control form-control-sm" placeholder="Mô tả chi tiết..."></asp:TextBox>
                        </div>
                        <div class="col-md-5">
                            <label class="form-label small fw-semibold">Hướng dẫn chăm sóc</label>
                            <asp:TextBox ID="txtHuongDanSP" runat="server" CssClass="form-control form-control-sm" placeholder="Ánh sáng, tưới nước..."></asp:TextBox>
                        </div>

                        <div class="col-md-5">
                            <label class="form-label small fw-semibold">Upload ảnh sản phẩm (lưu vào images/)</label>
                            <asp:FileUpload ID="fuAnhSP" runat="server" CssClass="form-control form-control-sm" accept="image/*" onchange="xemTruocAnh(this);" />
                        </div>
                        <div class="col-md-3 d-flex align-items-end gap-3">
                            <div class="form-check">
                                <asp:CheckBox ID="chkSPTrangThai" runat="server" Checked="true" CssClass="form-check-input" />
                                <label class="form-check-label small">Hiển thị</label>
                            </div>
                            <div class="form-check">
                                <asp:CheckBox ID="chkLaSanPhamMoi" runat="server" Checked="true" CssClass="form-check-input" />
                                <label class="form-check-label small">SP Mới</label>
                            </div>
                        </div>
                        <div class="col-md-4 d-flex align-items-end gap-2">
                            <asp:Button ID="btnSaveProduct" runat="server" Text="Lưu sản phẩm" OnClick="btnSaveProduct_Click" CssClass="btn btn-botanica btn-sm px-3" />
                            <asp:Button ID="btnResetProduct" runat="server" Text="Làm mới" OnClick="btnResetProduct_Click" CssClass="btn btn-outline-secondary btn-sm" CausesValidation="false" />
                        </div>
                        <div class="col-12" id="previewBox" runat="server" style="display:none;">
                            <span class="small text-muted me-2">Xem trước ảnh:</span>
                            <asp:Image ID="imgPreview" runat="server" CssClass="preview-img" />
                        </div>
                    </div>
                </div>

                <!-- Thư viện nhiều ảnh chi tiết (HinhAnh) -->
                <asp:Panel ID="pnlProductGallery" runat="server" Visible="false" CssClass="surface-card p-4 mb-4">
                    <h6 class="fw-bold text-botanica mb-3">Thư viện ảnh chi tiết sản phẩm #<asp:Label ID="lblGalleryProdId" runat="server"></asp:Label></h6>
                    <div class="row g-2 align-items-end mb-3">
                        <div class="col-md-4">
                            <label class="form-label small fw-semibold">Chọn ảnh phụ</label>
                            <asp:FileUpload ID="fuGalleryImg" runat="server" CssClass="form-control form-control-sm" accept="image/*" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label small fw-semibold">Mô tả ảnh</label>
                            <asp:TextBox ID="txtGalleryDesc" runat="server" CssClass="form-control form-control-sm" placeholder="VD: Góc nghiêng, cận lá..."></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <div class="form-check mb-1">
                                <asp:CheckBox ID="chkGalleryMain" runat="server" CssClass="form-check-input" />
                                <label class="form-check-label small">Ảnh chính</label>
                            </div>
                        </div>
                        <div class="col-md-2">
                            <asp:Button ID="btnAddGalleryImg" runat="server" Text="+ Thêm ảnh" OnClick="btnAddGalleryImg_Click" CssClass="btn btn-botanica btn-sm w-100" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="table-responsive">
                    <asp:GridView ID="gvProductGallery" runat="server" AutoGenerateColumns="false"
                        OnRowCommand="gvProductGallery_RowCommand" CssClass="table table-sm align-middle mb-0"
                        EmptyDataText="Chưa có ảnh phụ nào.">
                        <Columns>
                            <asp:TemplateField HeaderText="Ảnh">
                                <ItemTemplate>
                                    <asp:Image runat="server" ImageUrl='<%# GetImageUrl(Eval("DuongDan")) %>' CssClass="admin-thumb" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="MoTaAnh" HeaderText="Mô tả" />
                            <asp:TemplateField HeaderText="Vai trò">
                                <ItemTemplate>
                                    <span class='<%# Convert.ToBoolean(Eval("LaAnhChinh")) ? "badge-status-active" : "badge-status-muted" %>'>
                                        <%# Convert.ToBoolean(Eval("LaAnhChinh")) ? "Ảnh chính" : "Ảnh phụ" %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao tác">
                                <ItemTemplate>
                                    <div class="d-flex flex-nowrap gap-1">
                                        <asp:Button runat="server" Text="Đặt ảnh chính" CommandName="SetMainImg" CommandArgument='<%# Eval("MaHinhAnh") %>' CssClass="btn-action btn-action-primary" CausesValidation="false" />
                                        <asp:Button runat="server" Text="Xóa" CommandName="DeleteImg" CommandArgument='<%# Eval("MaHinhAnh") %>' CssClass="btn-action btn-action-danger" OnClientClick="return confirm('Xóa ảnh này?');" CausesValidation="false" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    </div>
                </asp:Panel>

                <div class="surface-card p-4">
                    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                        <h5 class="fw-bold mb-0">Danh sách sản phẩm</h5>
                        <div class="d-flex flex-wrap gap-2">
                            <asp:TextBox ID="txtSearchSP" runat="server" CssClass="form-control form-control-sm" placeholder="Tìm tên cây..." Width="160px"></asp:TextBox>
                            <asp:DropDownList ID="ddlFilterDM" runat="server" CssClass="form-select form-select-sm" Width="195px"></asp:DropDownList>
                            <asp:DropDownList ID="ddlFilterStock" runat="server" CssClass="form-select form-select-sm" Width="150px">
                                <asp:ListItem Value="">-- Tồn kho --</asp:ListItem>
                                <asp:ListItem Value="low">Sắp hết (&le; 10)</asp:ListItem>
                                <asp:ListItem Value="out">Hết hàng (0)</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btnFilterSP" runat="server" Text="Lọc" OnClick="btnFilterSP_Click" CssClass="btn btn-outline-botanica btn-sm" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="false" AllowPaging="true"
                            PageSize="6" OnPageIndexChanging="gvProducts_PageIndexChanging"
                            OnRowCommand="gvProducts_RowCommand" CssClass="table table-hover align-middle">
                            <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                            <Columns>
                                <asp:BoundField DataField="MaSanPham" HeaderText="Mã" />
                                <asp:TemplateField HeaderText="Ảnh">
                                    <ItemTemplate>
                                        <asp:Image runat="server" ImageUrl='<%# GetImageUrl(Eval("AnhDaiDien")) %>'
                                            CssClass="admin-thumb" AlternateText='<%# Eval("TenSanPham") %>'
                                            onerror="this.onerror=null;this.src='images/kim-ngan.jpg';" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="TenSanPham" HeaderText="Tên sản phẩm" />
                                <asp:BoundField DataField="TenDanhMuc" HeaderText="Danh mục" />
                                <asp:BoundField DataField="GiaBan" HeaderText="Giá bán" DataFormatString="{0:N0}đ" />
                                <asp:TemplateField HeaderText="Tồn kho">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToInt32(Eval("SoLuong")) == 0 ? "badge-status-danger" : (Convert.ToInt32(Eval("SoLuong")) <= 10 ? "badge-status-warn" : "fw-semibold") %>'>
                                            <%# Eval("SoLuong") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Trạng thái">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToBoolean(Eval("TrangThai")) ? "badge-status-active" : "badge-status-muted" %>'>
                                            <%# Convert.ToBoolean(Eval("TrangThai")) ? "Hiển thị" : "Đang ẩn" %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Thao tác" HeaderStyle-CssClass="text-nowrap" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <div class="d-flex flex-nowrap gap-1">
                                            <asp:Button runat="server" Text="Sửa" CommandName="EditSP" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn-action btn-action-primary" CausesValidation="false" />
                                            <asp:Button runat="server" Text='<%# Convert.ToBoolean(Eval("TrangThai")) ? "Ẩn" : "Hiện" %>' CommandName="ToggleSP" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn-action btn-action-amber" CausesValidation="false" />
                                            <asp:Button runat="server" Text="Xóa" CommandName="DeleteSP" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn-action btn-action-danger" OnClientClick="return confirm('Xóa sản phẩm này?');" CausesValidation="false" />
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>

            <!-- TAB 3: QUẢN LÝ ĐƠN HÀNG -->
            <asp:Panel ID="pnlTabOrders" runat="server" Visible="false">
                <div class="surface-card p-4 mb-4 no-print">
                    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                        <h5 class="fw-bold mb-0">Danh sách đơn hàng</h5>
                        <div class="d-flex flex-wrap gap-2">
                            <asp:TextBox ID="txtSearchOrder" runat="server" CssClass="form-control form-control-sm" placeholder="Mã ĐH hoặc tên khách..." Width="190px"></asp:TextBox>
                            <asp:DropDownList ID="ddlFilterOrderStatus" runat="server" CssClass="form-select form-select-sm" Width="180px">
                                <asp:ListItem Value="">-- Tất cả trạng thái --</asp:ListItem>
                                <asp:ListItem Value="Chờ xác nhận">Chờ xác nhận</asp:ListItem>
                                <asp:ListItem Value="Đã xác nhận">Đã xác nhận</asp:ListItem>
                                <asp:ListItem Value="Đang chuẩn bị hàng">Đang chuẩn bị hàng</asp:ListItem>
                                <asp:ListItem Value="Đang giao hàng">Đang giao hàng</asp:ListItem>
                                <asp:ListItem Value="Đã hoàn thành">Đã hoàn thành</asp:ListItem>
                                <asp:ListItem Value="Đã hủy">Đã hủy</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btnFilterOrder" runat="server" Text="Lọc" OnClick="btnFilterOrder_Click" CssClass="btn btn-outline-botanica btn-sm" CausesValidation="false" />
                            <asp:Button ID="btnExportOrders" runat="server" Text="Xuất CSV" OnClick="btnExportOrders_Click" CssClass="btn btn-botanica btn-sm" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="false" AllowPaging="true"
                            PageSize="6" OnPageIndexChanging="gvOrders_PageIndexChanging"
                            OnRowCommand="gvOrders_RowCommand" CssClass="table table-hover align-middle">
                            <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                            <Columns>
                                <asp:BoundField DataField="MaDonHang" HeaderText="Mã ĐH" />
                                <asp:BoundField DataField="TenNguoiNhan" HeaderText="Khách hàng" />
                                <asp:BoundField DataField="SoDienThoaiGiao" HeaderText="SĐT" />
                                <asp:BoundField DataField="TongTien" HeaderText="Tổng tiền" DataFormatString="{0:N0}đ" />
                                <asp:BoundField DataField="TrangThai" HeaderText="Trạng thái" />
                                <asp:BoundField DataField="NgayDat" HeaderText="Ngày đặt" DataFormatString="{0:dd/MM/yyyy}" />
                                <asp:TemplateField HeaderText="Thao tác" HeaderStyle-CssClass="text-nowrap" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <div class="d-flex flex-nowrap gap-1">
                                            <asp:Button runat="server" Text="Chi tiết" CommandName="ViewOrder" CommandArgument='<%# Eval("MaDonHang") %>' CssClass="btn-action btn-action-neutral" CausesValidation="false" />
                                            <asp:Button runat="server" Text="Xác nhận" CommandName="ConfirmOrder" CommandArgument='<%# Eval("MaDonHang") %>' CssClass="btn-action btn-action-primary" CausesValidation="false" />
                                            <asp:Button runat="server" Text="Chuẩn bị" CommandName="PrepareOrder" CommandArgument='<%# Eval("MaDonHang") %>' CssClass="btn-action btn-action-neutral" CausesValidation="false" />
                                            <asp:Button runat="server" Text="Đang giao" CommandName="ShipOrder" CommandArgument='<%# Eval("MaDonHang") %>' CssClass="btn-action btn-action-amber" CausesValidation="false" />
                                            <asp:Button runat="server" Text="Hoàn thành" CommandName="CompleteOrder" CommandArgument='<%# Eval("MaDonHang") %>' CssClass="btn-action btn-action-primary" CausesValidation="false" />
                                            <asp:Button runat="server" Text="Hủy" CommandName="CancelOrder" CommandArgument='<%# Eval("MaDonHang") %>' CssClass="btn-action btn-action-danger" OnClientClick="return confirm('Hủy đơn hàng và hoàn tồn kho?');" CausesValidation="false" />
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Chi tiết đơn hàng -->
                <asp:Panel ID="pnlOrderDetail" runat="server" Visible="false" CssClass="surface-card p-4">
                    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3 pb-2 border-bottom">
                        <div>
                            <h6 class="fw-bold text-botanica mb-0">Chi tiết đơn hàng #<asp:Label ID="lblDetailOrderId" runat="server"></asp:Label></h6>
                            <small class="text-muted">Người nhận: <strong><asp:Label ID="lblDetailReceiver" runat="server"></asp:Label></strong> &bull; Địa chỉ: <asp:Label ID="lblDetailAddress" runat="server"></asp:Label></small>
                            <div class="small text-muted">Ghi chú: <asp:Label ID="lblDetailNote" runat="server"></asp:Label></div>
                        </div>
                        <button type="button" onclick="window.print();" class="btn btn-outline-secondary btn-sm no-print">In hóa đơn</button>
                    </div>
                    <div class="table-responsive mb-3">
                    <asp:GridView ID="gvOrderDetails" runat="server" AutoGenerateColumns="false" CssClass="table table-sm align-middle mb-0">
                        <Columns>
                            <asp:BoundField DataField="TenSanPham" HeaderText="Sản phẩm" />
                            <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
                            <asp:BoundField DataField="DonGia" HeaderText="Đơn giá" DataFormatString="{0:N0}đ" />
                            <asp:BoundField DataField="ThanhTien" HeaderText="Thành tiền" DataFormatString="{0:N0}đ" />
                        </Columns>
                    </asp:GridView>
                    </div>

                    <div class="row g-3 border-top pt-3">
                        <div class="col-md-6">
                            <div class="small">Tạm tính: <strong><asp:Label ID="lblDetailSubTotal" runat="server"></asp:Label></strong></div>
                            <div class="small text-danger">Giảm giá (<asp:Label ID="lblDetailPromoCode" runat="server" Text="Không"></asp:Label>): <strong><asp:Label ID="lblDetailDiscount" runat="server"></asp:Label></strong></div>
                            <div class="small">Phí vận chuyển: <strong><asp:Label ID="lblDetailShipFee" runat="server"></asp:Label></strong></div>
                            <div class="fs-6 fw-bold text-botanica mt-1">Tổng cộng: <asp:Label ID="lblDetailTotal" runat="server"></asp:Label></div>

                            <!-- Chỉnh sửa phí ship & thông tin nhận hàng -->
                            <div class="mt-3 p-3 bg-light rounded-3 no-print">
                                <div class="small fw-bold text-botanica mb-2">Chỉnh sửa giao nhận &amp; Phí vận chuyển</div>
                                <div class="row g-2">
                                    <div class="col-md-6">
                                        <label class="form-label small mb-0">Người nhận</label>
                                        <asp:TextBox ID="txtEditOrderName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label small mb-0">SĐT giao</label>
                                        <asp:TextBox ID="txtEditOrderPhone" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-md-8">
                                        <label class="form-label small mb-0">Địa chỉ giao</label>
                                        <asp:TextBox ID="txtEditOrderAddr" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label class="form-label small mb-0">Phí ship (đ)</label>
                                        <asp:TextBox ID="txtEditOrderShipFee" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-md-9">
                                        <asp:TextBox ID="txtEditOrderNote" runat="server" CssClass="form-control form-control-sm" placeholder="Ghi chú đơn hàng"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Button ID="btnUpdateOrderShipping" runat="server" Text="Lưu" OnClick="btnUpdateOrderShipping_Click" CssClass="btn btn-primary btn-sm w-100" CausesValidation="false" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="p-3 bg-light rounded-3">
                                <div class="small fw-bold text-botanica mb-1">Thông tin Thanh toán</div>
                                <div class="small mb-1">Phương thức: <strong><asp:Label ID="lblDetailPayMethod" runat="server"></asp:Label></strong></div>
                                <div class="small mb-2">Trạng thái: <strong><asp:Label ID="lblDetailPayStatus" runat="server"></asp:Label></strong> &bull; Ngày TT: <asp:Label ID="lblDetailPayDate" runat="server"></asp:Label></div>
                                <div class="row g-2 align-items-center no-print">
                                    <div class="col-5">
                                        <asp:DropDownList ID="ddlPayStatusUpdate" runat="server" CssClass="form-select form-select-sm">
                                            <asp:ListItem Value="Chưa thanh toán">Chưa thanh toán</asp:ListItem>
                                            <asp:ListItem Value="Đã thanh toán">Đã thanh toán</asp:ListItem>
                                            <asp:ListItem Value="Đã hoàn tiền">Đã hoàn tiền</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtPayTransCode" runat="server" CssClass="form-control form-control-sm" placeholder="Mã giao dịch"></asp:TextBox>
                                    </div>
                                    <div class="col-3">
                                        <asp:Button ID="btnUpdatePayment" runat="server" Text="Cập nhật" OnClick="btnUpdatePayment_Click" CssClass="btn btn-botanica btn-sm w-100" CausesValidation="false" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </asp:Panel>

            <!-- TAB 5: QUẢN LÝ KHUYẾN MÃI -->
            <asp:Panel ID="pnlTabPromos" runat="server" Visible="false">
                <div class="surface-card p-4 mb-4">
                    <h5 class="fw-bold text-botanica mb-3">Thêm / Sửa mã khuyến mãi</h5>
                    <asp:HiddenField ID="hfPromoId" runat="server" />
                    <div class="row g-2 align-items-end">
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">Mã Code *</label>
                            <asp:TextBox ID="txtMaCode" runat="server" CssClass="form-control form-control-sm" placeholder="BOTANICA10"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label small fw-semibold">Tên chương trình *</label>
                            <asp:TextBox ID="txtTenKM" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">Loại giảm</label>
                            <asp:DropDownList ID="ddlLoaiGiam" runat="server" CssClass="form-select form-select-sm">
                                <asp:ListItem Value="PhanTram">Phần trăm (%)</asp:ListItem>
                                <asp:ListItem Value="SoTien">Số tiền (VNĐ)</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">Giá trị giảm *</label>
                            <asp:TextBox ID="txtGiaTriGiam" runat="server" CssClass="form-control form-control-sm" Text="10"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">Đơn tối thiểu</label>
                            <asp:TextBox ID="txtDonToiThieu" runat="server" CssClass="form-control form-control-sm" Text="0"></asp:TextBox>
                        </div>
                        <div class="col-md-1">
                            <label class="form-label small fw-semibold">SL Mã</label>
                            <asp:TextBox ID="txtSoLuongMa" runat="server" CssClass="form-control form-control-sm" Text="100"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">Ngày bắt đầu</label>
                            <asp:TextBox ID="txtNgayBD" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">Ngày kết thúc</label>
                            <asp:TextBox ID="txtNgayKT" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <div class="form-check mb-1">
                                <asp:CheckBox ID="chkKMTrangThai" runat="server" Checked="true" CssClass="form-check-input" />
                                <label class="form-check-label small">Kích hoạt</label>
                            </div>
                        </div>
                        <div class="col-md-3 d-flex gap-2">
                            <asp:Button ID="btnSavePromo" runat="server" Text="Lưu mã KM" OnClick="btnSavePromo_Click" CssClass="btn btn-botanica btn-sm" />
                            <asp:Button ID="btnResetPromo" runat="server" Text="Làm mới" OnClick="btnResetPromo_Click" CssClass="btn btn-outline-secondary btn-sm" CausesValidation="false" />
                        </div>
                    </div>
                </div>
                <div class="surface-card p-4">
                    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                        <h5 class="fw-bold mb-0">Danh sách mã khuyến mãi</h5>
                        <div class="d-flex gap-2">
                            <asp:TextBox ID="txtSearchPromo" runat="server" CssClass="form-control form-control-sm" placeholder="Tìm mã hoặc tên..." Width="180px"></asp:TextBox>
                            <asp:DropDownList ID="ddlFilterPromo" runat="server" CssClass="form-select form-select-sm" Width="170px">
                                <asp:ListItem Value="">-- Tất cả --</asp:ListItem>
                                <asp:ListItem Value="active">Đang hoạt động &amp; còn hạn</asp:ListItem>
                                <asp:ListItem Value="inactive">Đã tắt hoặc hết hạn</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btnFilterPromo" runat="server" Text="Lọc" OnClick="btnFilterPromo_Click" CssClass="btn btn-outline-botanica btn-sm" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="table-responsive">
                    <asp:GridView ID="gvPromos" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="6"
                        OnPageIndexChanging="gvPromos_PageIndexChanging"
                        OnRowCommand="gvPromos_RowCommand" CssClass="table table-hover align-middle">
                        <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                        <Columns>
                            <asp:BoundField DataField="MaCode" HeaderText="Code" />
                            <asp:BoundField DataField="TenChuongTrinh" HeaderText="Chương trình" />
                            <asp:BoundField DataField="LoaiGiam" HeaderText="Loại" />
                            <asp:BoundField DataField="GiaTriGiam" HeaderText="Giá trị" DataFormatString="{0:N0}" />
                            <asp:BoundField DataField="DonToiThieu" HeaderText="Đơn tối thiểu" DataFormatString="{0:N0}đ" />
                            <asp:BoundField DataField="DaSuDung" HeaderText="Đã dùng" />
                            <asp:BoundField DataField="SoLuongMa" HeaderText="Tổng mã" />
                            <asp:TemplateField HeaderText="Trạng thái">
                                <ItemTemplate>
                                    <span class='<%# Convert.ToBoolean(Eval("TrangThai")) ? "badge-status-active" : "badge-status-muted" %>'>
                                        <%# Convert.ToBoolean(Eval("TrangThai")) ? "Hoạt động" : "Tắt" %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao tác" HeaderStyle-CssClass="text-nowrap" ItemStyle-CssClass="text-nowrap">
                                <ItemTemplate>
                                    <div class="d-flex flex-nowrap gap-1">
                                        <asp:Button runat="server" Text="Sửa" CommandName="EditKM" CommandArgument='<%# Eval("MaKhuyenMai") %>' CssClass="btn-action btn-action-primary" CausesValidation="false" />
                                        <asp:Button runat="server" Text='<%# Convert.ToBoolean(Eval("TrangThai")) ? "Tắt" : "Bật" %>' CommandName="ToggleKM" CommandArgument='<%# Eval("MaKhuyenMai") %>' CssClass="btn-action btn-action-amber" CausesValidation="false" />
                                        <asp:Button runat="server" Text="Xóa" CommandName="DeleteKM" CommandArgument='<%# Eval("MaKhuyenMai") %>' CssClass="btn-action btn-action-danger" OnClientClick="return confirm('Xóa mã khuyến mãi này?');" CausesValidation="false" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    </div>
                </div>
            </asp:Panel>

            <!-- TAB 6: QUẢN LÝ ĐÁNH GIÁ -->
            <asp:Panel ID="pnlTabReviews" runat="server" Visible="false">
                <div class="surface-card p-4 mb-4">
                    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                        <h5 class="fw-bold text-botanica mb-0">Quản lý đánh giá sản phẩm</h5>
                        <div class="d-flex flex-wrap gap-2">
                            <asp:TextBox ID="txtSearchReview" runat="server" CssClass="form-control form-control-sm" placeholder="Tìm tên SP / nhận xét..." Width="180px"></asp:TextBox>
                            <asp:DropDownList ID="ddlFilterStars" runat="server" CssClass="form-select form-select-sm" Width="130px">
                                <asp:ListItem Value="0">-- Tất cả sao --</asp:ListItem>
                                <asp:ListItem Value="5">5 sao</asp:ListItem>
                                <asp:ListItem Value="4">4 sao</asp:ListItem>
                                <asp:ListItem Value="3">3 sao</asp:ListItem>
                                <asp:ListItem Value="2">2 sao</asp:ListItem>
                                <asp:ListItem Value="1">1 sao</asp:ListItem>
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlFilterReviewStatus" runat="server" CssClass="form-select form-select-sm" Width="140px">
                                <asp:ListItem Value="">-- Trạng thái --</asp:ListItem>
                                <asp:ListItem Value="1">Đang hiển thị</asp:ListItem>
                                <asp:ListItem Value="0">Đang ẩn</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btnFilterReview" runat="server" Text="Lọc" OnClick="btnFilterReview_Click" CssClass="btn btn-outline-botanica btn-sm" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="table-responsive">
                    <asp:GridView ID="gvReviews" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="8"
                        OnPageIndexChanging="gvReviews_PageIndexChanging"
                        OnRowCommand="gvReviews_RowCommand" CssClass="table table-hover align-middle">
                        <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                        <Columns>
                            <asp:BoundField DataField="MaDanhGia" HeaderText="Mã" />
                            <asp:BoundField DataField="TenSanPham" HeaderText="Sản phẩm" />
                            <asp:BoundField DataField="HoTen" HeaderText="Khách hàng" />
                            <asp:BoundField DataField="SoSao" HeaderText="Sao" />
                            <asp:TemplateField HeaderText="Nhận xét &amp; Phản hồi">
                                <ItemTemplate>
                                    <div><%# Eval("NhanXet") %></div>
                                    <div class="small text-botanica mt-1" runat="server" visible='<%# !string.IsNullOrEmpty(Eval("AdminReply") as string) %>'>
                                        <strong>Admin phản hồi:</strong> <%# Eval("AdminReply") %>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="NgayDanhGia" HeaderText="Ngày" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:TemplateField HeaderText="Hiển thị">
                                <ItemTemplate>
                                    <span class='<%# Convert.ToBoolean(Eval("TrangThaiHienThi")) ? "badge-status-active" : "badge-status-muted" %>'>
                                        <%# Convert.ToBoolean(Eval("TrangThaiHienThi")) ? "Hiển thị" : "Đang ẩn" %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao tác" HeaderStyle-CssClass="text-nowrap" ItemStyle-CssClass="text-nowrap">
                                <ItemTemplate>
                                    <div class="d-flex flex-nowrap gap-1">
                                        <asp:Button runat="server" Text="Trả lời" CommandName="ReplyReview" CommandArgument='<%# Eval("MaDanhGia") %>' CssClass="btn-action btn-action-primary" CausesValidation="false" />
                                        <asp:Button runat="server" Text='<%# Convert.ToBoolean(Eval("TrangThaiHienThi")) ? "Ẩn" : "Hiện" %>' CommandName="ToggleReview" CommandArgument='<%# Eval("MaDanhGia") %>' CssClass="btn-action btn-action-amber" CausesValidation="false" />
                                        <asp:Button runat="server" Text="Xóa" CommandName="DeleteReview" CommandArgument='<%# Eval("MaDanhGia") %>' CssClass="btn-action btn-action-danger" OnClientClick="return confirm('Xóa vĩnh viễn đánh giá này?');" CausesValidation="false" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    </div>

                    <!-- Form phản hồi đánh giá -->
                    <asp:Panel ID="pnlReplyReview" runat="server" Visible="false" CssClass="mt-3 p-3 bg-light rounded-3 border">
                        <asp:HiddenField ID="hfReplyReviewId" runat="server" />
                        <div class="small fw-bold text-botanica mb-2">Phản hồi đánh giá #<asp:Label ID="lblReplyReviewId" runat="server"></asp:Label></div>
                        <div class="row g-2">
                            <div class="col-md-9">
                                <asp:TextBox ID="txtReplyReviewContent" runat="server" CssClass="form-control form-control-sm" placeholder="Nhập nội dung phản hồi của cửa hàng..."></asp:TextBox>
                            </div>
                            <div class="col-md-3 d-flex gap-2">
                                <asp:Button ID="btnSaveReviewReply" runat="server" Text="Lưu phản hồi" OnClick="btnSaveReviewReply_Click" CssClass="btn btn-botanica btn-sm" CausesValidation="false" />
                                <asp:Button ID="btnCancelReviewReply" runat="server" Text="Hủy" OnClick="btnCancelReviewReply_Click" CssClass="btn btn-outline-secondary btn-sm" CausesValidation="false" />
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </asp:Panel>

            <!-- TAB 7: QUẢN LÝ TÀI KHOẢN -->
            <asp:Panel ID="pnlTabAccounts" runat="server" Visible="false">
                <div class="surface-card p-4 mb-4">
                    <h5 class="fw-bold text-botanica mb-3">
                        <asp:Label ID="lblAccFormTitle" runat="server" Text="Tạo tài khoản mới"></asp:Label>
                    </h5>
                    <asp:HiddenField ID="hfEditAccId" runat="server" />
                    <div class="row g-2 align-items-end">
                        <div class="col-md-3">
                            <label class="form-label small fw-semibold">Họ tên *</label>
                            <asp:TextBox ID="txtNewAccName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">Tên ĐN *</label>
                            <asp:TextBox ID="txtNewAccUser" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label small fw-semibold">Email *</label>
                            <asp:TextBox ID="txtNewAccEmail" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">SĐT *</label>
                            <asp:TextBox ID="txtNewAccPhone" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label small fw-semibold">Vai trò</label>
                            <asp:DropDownList ID="ddlNewAccRole" runat="server" CssClass="form-select form-select-sm">
                                <asp:ListItem Value="User">User</asp:ListItem>
                                <asp:ListItem Value="Admin">Admin</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-5">
                            <label class="form-label small fw-semibold">Địa chỉ *</label>
                            <asp:TextBox ID="txtNewAccAddress" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label small fw-semibold">Mật khẩu (bỏ trống nếu giữ nguyên khi sửa)</label>
                            <asp:TextBox ID="txtNewAccPass" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-md-4 d-flex gap-2">
                            <asp:Button ID="btnCreateAccount" runat="server" Text="+ Lưu tài khoản" OnClick="btnCreateAccount_Click" CssClass="btn btn-botanica btn-sm" CausesValidation="false" />
                            <asp:Button ID="btnResetAccForm" runat="server" Text="Làm mới" OnClick="btnResetAccForm_Click" CssClass="btn btn-outline-secondary btn-sm" CausesValidation="false" />
                        </div>
                    </div>
                </div>

                <div class="surface-card p-4 mb-4">
                    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                        <h5 class="fw-bold mb-0">Danh sách tài khoản</h5>
                        <div class="d-flex flex-wrap gap-2">
                            <asp:TextBox ID="txtSearchAcc" runat="server" CssClass="form-control form-control-sm" placeholder="Tìm tên / username..." Width="180px"></asp:TextBox>
                            <asp:DropDownList ID="ddlFilterAccRole" runat="server" CssClass="form-select form-select-sm" Width="130px">
                                <asp:ListItem Value="">-- Vai trò --</asp:ListItem>
                                <asp:ListItem Value="User">User</asp:ListItem>
                                <asp:ListItem Value="Admin">Admin</asp:ListItem>
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlFilterAccStatus" runat="server" CssClass="form-select form-select-sm" Width="140px">
                                <asp:ListItem Value="">-- Trạng thái --</asp:ListItem>
                                <asp:ListItem Value="1">Hoạt động</asp:ListItem>
                                <asp:ListItem Value="0">Đã khóa</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btnFilterAcc" runat="server" Text="Lọc" OnClick="btnFilterAcc_Click" CssClass="btn btn-outline-botanica btn-sm" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvAccounts" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="8"
                            OnPageIndexChanging="gvAccounts_PageIndexChanging"
                            OnRowCommand="gvAccounts_RowCommand" CssClass="table table-hover align-middle">
                            <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                            <Columns>
                                <asp:BoundField DataField="MaTaiKhoan" HeaderText="Mã" />
                                <asp:BoundField DataField="HoTen" HeaderText="Họ tên" />
                                <asp:BoundField DataField="TenDangNhap" HeaderText="Tên ĐN" />
                                <asp:BoundField DataField="Email" HeaderText="Email" />
                                <asp:BoundField DataField="SoDienThoai" HeaderText="SĐT" />
                                <asp:BoundField DataField="VaiTro" HeaderText="Vai trò" />
                                <asp:TemplateField HeaderText="Trạng thái">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToBoolean(Eval("TrangThai")) ? "badge-status-active" : "badge-status-danger" %>'>
                                            <%# Convert.ToBoolean(Eval("TrangThai")) ? "Hoạt động" : "Đã khóa" %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Thao tác" HeaderStyle-CssClass="text-nowrap" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <div class="d-flex flex-nowrap gap-1 align-items-center">
                                            <asp:Button runat="server" Text="Chi tiết" CommandName="ViewAccDetail" CommandArgument='<%# Eval("MaTaiKhoan") %>' CssClass="btn-action btn-action-neutral" CausesValidation="false" />
                                            <asp:Button runat="server" Text="Sửa" CommandName="EditAcc" CommandArgument='<%# Eval("MaTaiKhoan") %>'
                                                Visible='<%# !string.Equals(Eval("TenDangNhap").ToString(), "admin", StringComparison.OrdinalIgnoreCase) %>'
                                                CssClass="btn-action btn-action-primary" CausesValidation="false" />
                                            <asp:Button runat="server" Text="Đổi quyền" CommandName="ToggleRole" CommandArgument='<%# Eval("MaTaiKhoan") %>'
                                                Visible='<%# !string.Equals(Eval("TenDangNhap").ToString(), "admin", StringComparison.OrdinalIgnoreCase) %>'
                                                CssClass="btn-action btn-action-neutral" CausesValidation="false" />
                                            <asp:Button runat="server" Text='<%# Convert.ToBoolean(Eval("TrangThai")) ? "Khóa" : "Mở khóa" %>' CommandName="ToggleLock" CommandArgument='<%# Eval("MaTaiKhoan") %>'
                                                Visible='<%# !string.Equals(Eval("TenDangNhap").ToString(), "admin", StringComparison.OrdinalIgnoreCase) %>'
                                                CssClass='<%# Convert.ToBoolean(Eval("TrangThai")) ? "btn-action btn-action-amber" : "btn-action btn-action-primary" %>' CausesValidation="false" />
                                            <asp:Button runat="server" Text="Xóa" CommandName="DeleteAcc" CommandArgument='<%# Eval("MaTaiKhoan") %>'
                                                Visible='<%# !string.Equals(Eval("TenDangNhap").ToString(), "admin", StringComparison.OrdinalIgnoreCase) %>'
                                                CssClass="btn-action btn-action-danger" OnClientClick="return confirm('Xóa tài khoản này?');" CausesValidation="false" />
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Chi tiết Sổ địa chỉ & Lịch sử đơn hàng của khách hàng -->
                <asp:Panel ID="pnlAccountDetail" runat="server" Visible="false" CssClass="surface-card p-4">
                    <h6 class="fw-bold text-botanica mb-3">Hồ sơ khách hàng: <asp:Label ID="lblAccDetailName" runat="server"></asp:Label></h6>
                    <div class="row g-4">
                        <div class="col-md-5">
                            <div class="small fw-bold mb-2">Sổ địa chỉ giao hàng</div>
                            <div class="table-responsive">
                            <asp:GridView ID="gvAccAddresses" runat="server" AutoGenerateColumns="false" CssClass="table table-sm align-middle" EmptyDataText="Chưa có địa chỉ.">
                                <Columns>
                                    <asp:BoundField DataField="TenNguoiNhan" HeaderText="Người nhận" />
                                    <asp:BoundField DataField="SoDienThoaiNhan" HeaderText="SĐT" />
                                    <asp:BoundField DataField="DiaChiChiTiet" HeaderText="Địa chỉ" />
                                </Columns>
                            </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-7">
                            <div class="small fw-bold mb-2">Lịch sử đơn hàng</div>
                            <div class="table-responsive">
                            <asp:GridView ID="gvAccOrders" runat="server" AutoGenerateColumns="false" CssClass="table table-sm align-middle" EmptyDataText="Chưa có đơn hàng.">
                                <Columns>
                                    <asp:BoundField DataField="MaDonHang" HeaderText="Mã ĐH" />
                                    <asp:BoundField DataField="NgayDat" HeaderText="Ngày đặt" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="TongTien" HeaderText="Tổng tiền" DataFormatString="{0:N0}đ" />
                                    <asp:BoundField DataField="TrangThai" HeaderText="Trạng thái" />
                                </Columns>
                            </asp:GridView>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </asp:Panel>

            <!-- TAB 8: HỒ SƠ ADMIN, LIÊN HỆ & NHẬT KÝ HOẠT ĐỘNG -->
            <asp:Panel ID="pnlTabSystem" runat="server" Visible="false">
                <div class="row g-4 mb-4">
                    <div class="col-lg-6">
                        <div class="surface-card p-4 h-100">
                            <h5 class="fw-bold text-botanica mb-3">Hồ sơ Admin</h5>
                            <div class="mb-2">
                                <label class="form-label small fw-semibold">Họ tên</label>
                                <asp:TextBox ID="txtAdminHoTen" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="mb-2">
                                <label class="form-label small fw-semibold">Email</label>
                                <asp:TextBox ID="txtAdminEmail" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="mb-2">
                                <label class="form-label small fw-semibold">Số điện thoại</label>
                                <asp:TextBox ID="txtAdminPhone" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="mb-3">
                                <label class="form-label small fw-semibold">Địa chỉ</label>
                                <asp:TextBox ID="txtAdminAddress" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnSaveAdminProfile" runat="server" Text="Cập nhật hồ sơ" OnClick="btnSaveAdminProfile_Click" CssClass="btn btn-botanica btn-sm" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="col-lg-6">
                        <div class="surface-card p-4 h-100">
                            <h5 class="fw-bold text-botanica mb-3">Đổi mật khẩu Admin</h5>
                            <div class="mb-2">
                                <label class="form-label small fw-semibold">Mật khẩu hiện tại</label>
                                <asp:TextBox ID="txtAdminOldPass" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="mb-2">
                                <label class="form-label small fw-semibold">Mật khẩu mới</label>
                                <asp:TextBox ID="txtAdminNewPass" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="mb-3">
                                <label class="form-label small fw-semibold">Xác nhận mật khẩu mới</label>
                                <asp:TextBox ID="txtAdminConfirmPass" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnChangeAdminPass" runat="server" Text="Đổi mật khẩu" OnClick="btnChangeAdminPass_Click" CssClass="btn btn-outline-botanica btn-sm" CausesValidation="false" />
                        </div>
                    </div>
                </div>

                <!-- Tin nhắn Liên hệ & Tư vấn từ khách hàng -->
                <div class="surface-card p-4 mb-4">
                    <h5 class="fw-bold text-botanica mb-3">Hộp thư Liên hệ &amp; Câu hỏi tư vấn</h5>
                    <div class="table-responsive">
                    <asp:GridView ID="gvContacts" runat="server" AutoGenerateColumns="false" OnRowCommand="gvContacts_RowCommand" CssClass="table table-sm align-middle" EmptyDataText="Chưa có tin nhắn liên hệ nào.">
                        <Columns>
                            <asp:BoundField DataField="NgayGui" HeaderText="Ngày gửi" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:BoundField DataField="HoTen" HeaderText="Khách hàng" />
                            <asp:BoundField DataField="SoDienThoai" HeaderText="SĐT" />
                            <asp:BoundField DataField="TieuDe" HeaderText="Chủ đề / SP" />
                            <asp:BoundField DataField="NoiDung" HeaderText="Nội dung" />
                            <asp:BoundField DataField="PhanHoiAdmin" HeaderText="Phản hồi" />
                            <asp:TemplateField HeaderText="Thao tác">
                                <ItemTemplate>
                                    <asp:Button runat="server" Text="Trả lời" CommandName="ReplyContact" CommandArgument='<%# Eval("Id") %>' CssClass="btn-action btn-action-primary" CausesValidation="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    </div>

                    <asp:Panel ID="pnlReplyContact" runat="server" Visible="false" CssClass="mt-3 p-3 bg-light rounded-3 border">
                        <asp:HiddenField ID="hfContactId" runat="server" />
                        <div class="small fw-bold text-botanica mb-2">Trả lời liên hệ #<asp:Label ID="lblContactReplyId" runat="server"></asp:Label></div>
                        <div class="row g-2">
                            <div class="col-md-9">
                                <asp:TextBox ID="txtContactReplyText" runat="server" CssClass="form-control form-control-sm" placeholder="Nhập nội dung trả lời khách hàng..."></asp:TextBox>
                            </div>
                            <div class="col-md-3 d-flex gap-2">
                                <asp:Button ID="btnSaveContactReply" runat="server" Text="Gửi trả lời" OnClick="btnSaveContactReply_Click" CssClass="btn btn-botanica btn-sm" CausesValidation="false" />
                                <asp:Button ID="btnCancelContactReply" runat="server" Text="Hủy" OnClick="btnCancelContactReply_Click" CssClass="btn btn-outline-secondary btn-sm" CausesValidation="false" />
                            </div>
                        </div>
                    </asp:Panel>
                </div>

                <!-- Nhật ký hoạt động (Audit Log) -->
                <div class="surface-card p-4">
                    <h5 class="fw-bold text-botanica mb-3">Nhật ký hoạt động hệ thống (Audit Log)</h5>
                    <div class="table-responsive">
                    <asp:GridView ID="gvAuditLogs" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="10"
                        OnPageIndexChanging="gvAuditLogs_PageIndexChanging"
                        CssClass="table table-sm align-middle mb-0" EmptyDataText="Chưa có nhật ký nào.">
                        <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                        <Columns>
                            <asp:BoundField DataField="Time" HeaderText="Thời gian" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" />
                            <asp:BoundField DataField="AdminUser" HeaderText="Quản trị viên" />
                            <asp:BoundField DataField="Action" HeaderText="Hành động" />
                            <asp:BoundField DataField="Target" HeaderText="Đối tượng" />
                            <asp:BoundField DataField="Detail" HeaderText="Chi tiết" />
                        </Columns>
                    </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </form>

    <script type="text/javascript">
        // Đọc file ảnh vừa chọn từ máy và hiển thị xem trước ngay trên form sản phẩm
        function xemTruocAnh(input) {
            var box = document.getElementById('<%= previewBox.ClientID %>');
            var img = document.getElementById('<%= imgPreview.ClientID %>');
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    img.src = e.target.result;
                    box.style.display = 'block';
                };
                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>
</body>

</html>
