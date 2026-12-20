<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CustomerProfile.aspx.cs" Inherits="BOTANICA_Web.CustomerProfile" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Tài khoản &amp; Đơn hàng • BOTANICA</title>
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/style.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container py-4">
            <div class="d-flex justify-content-between align-items-center mb-4 pb-2 border-bottom">
                <div>
                    <h3 class="fw-bold text-success mb-0">TÀI KHOẢN CÁ NHÂN &amp; LỊCH SỬ ĐƠN HÀNG</h3>
                    <small class="text-muted">Quản lý thông tin, sổ địa chỉ giao hàng và theo dõi đơn đặt hàng</small>
                </div>
                <div class="d-flex gap-2">
                    <a href="Default.aspx" class="btn btn-outline-success btn-sm">Cửa hàng</a>
                    <asp:Button ID="btnLogout" runat="server" Text="Đăng xuất" OnClick="btnLogout_Click" CssClass="btn btn-danger btn-sm" />
                </div>
            </div>

            <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-success py-2 small">
                <asp:Label ID="lblMsg" runat="server"></asp:Label>
            </asp:Panel>

            <div class="row g-4 mb-4">
                <!-- Thông tin cá nhân -->
                <div class="col-lg-6">
                    <div class="card border-0 shadow-sm rounded-4 p-4 h-100">
                        <h5 class="fw-bold text-success mb-3">Thông tin cá nhân</h5>
                        <div class="mb-2">
                            <label class="form-label small fw-semibold">Họ tên</label>
                            <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="mb-2">
                            <label class="form-label small fw-semibold">Email</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="mb-2">
                            <label class="form-label small fw-semibold">Số điện thoại</label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <label class="form-label small fw-semibold">Địa chỉ mặc định</label>
                            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <asp:Button ID="btnUpdateProfile" runat="server" Text="Lưu thông tin" OnClick="btnUpdateProfile_Click" CssClass="btn btn-success btn-sm" />
                    </div>
                </div>

                <!-- Đổi mật khẩu -->
                <div class="col-lg-6">
                    <div class="card border-0 shadow-sm rounded-4 p-4 h-100">
                        <h5 class="fw-bold text-success mb-3">Đổi mật khẩu</h5>
                        <div class="mb-2">
                            <label class="form-label small fw-semibold">Mật khẩu hiện tại</label>
                            <asp:TextBox ID="txtOldPass" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="mb-2">
                            <label class="form-label small fw-semibold">Mật khẩu mới</label>
                            <asp:TextBox ID="txtNewPass" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <label class="form-label small fw-semibold">Xác nhận mật khẩu mới</label>
                            <asp:TextBox ID="txtConfirmPass" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <asp:Button ID="btnChangePass" runat="server" Text="Cập nhật mật khẩu" OnClick="btnChangePass_Click" CssClass="btn btn-outline-success btn-sm" />
                    </div>
                </div>
            </div>

            <!-- Sổ địa chỉ giao hàng -->
            <div class="card border-0 shadow-sm rounded-4 p-4 mb-4">
                <h5 class="fw-bold text-success mb-3">Sổ địa chỉ giao hàng</h5>
                <div class="row g-2 mb-3">
                    <div class="col-md-3"><asp:TextBox ID="txtAddrName" runat="server" CssClass="form-control form-control-sm" placeholder="Tên người nhận *"></asp:TextBox></div>
                    <div class="col-md-2"><asp:TextBox ID="txtAddrPhone" runat="server" CssClass="form-control form-control-sm" placeholder="SĐT *"></asp:TextBox></div>
                    <div class="col-md-5"><asp:TextBox ID="txtAddrDetail" runat="server" CssClass="form-control form-control-sm" placeholder="Địa chỉ chi tiết *"></asp:TextBox></div>
                    <div class="col-md-2"><asp:Button ID="btnAddAddress" runat="server" Text="+ Thêm địa chỉ" OnClick="btnAddAddress_Click" CssClass="btn btn-success btn-sm w-100" /></div>
                </div>
                <asp:GridView ID="gvAddresses" runat="server" AutoGenerateColumns="false" OnRowCommand="gvAddresses_RowCommand" CssClass="table table-sm align-middle mb-0">
                    <Columns>
                        <asp:BoundField DataField="TenNguoiNhan" HeaderText="Người nhận" />
                        <asp:BoundField DataField="SoDienThoaiNhan" HeaderText="SĐT" />
                        <asp:BoundField DataField="DiaChiChiTiet" HeaderText="Địa chỉ" />
                        <asp:TemplateField HeaderText="Mặc định">
                            <ItemTemplate>
                                <span class='<%# Convert.ToBoolean(Eval("MacDinh")) ? "badge bg-success" : "badge bg-light text-dark" %>'>
                                    <%# Convert.ToBoolean(Eval("MacDinh")) ? "Mặc định" : "-" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Thao tác">
                            <ItemTemplate>
                                <asp:Button runat="server" Text="Đặt mặc định" CommandName="SetDefault" CommandArgument='<%# Eval("MaDiaChi") %>' CssClass="btn btn-sm btn-outline-primary me-1" />
                                <asp:Button runat="server" Text="Xóa" CommandName="DeleteAddr" CommandArgument='<%# Eval("MaDiaChi") %>' CssClass="btn btn-sm btn-outline-danger" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <!-- Lịch sử đơn hàng -->
            <div class="card border-0 shadow-sm rounded-4 p-4">
                <h5 class="fw-bold text-success mb-3">Lịch sử đơn hàng của bạn</h5>
                <asp:GridView ID="gvMyOrders" runat="server" AutoGenerateColumns="false" OnRowCommand="gvMyOrders_RowCommand" CssClass="table table-hover align-middle">
                    <Columns>
                        <asp:BoundField DataField="MaDonHang" HeaderText="Mã ĐH" />
                        <asp:BoundField DataField="NgayDat" HeaderText="Ngày đặt" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="TenNguoiNhan" HeaderText="Người nhận" />
                        <asp:BoundField DataField="TongTien" HeaderText="Tổng tiền" DataFormatString="{0:N0}đ" />
                        <asp:BoundField DataField="TrangThai" HeaderText="Trạng thái" />
                        <asp:TemplateField HeaderText="Thao tác">
                            <ItemTemplate>
                                <asp:Button runat="server" Text="Chi tiết" CommandName="ViewDetail" CommandArgument='<%# Eval("MaDonHang") %>' CssClass="btn btn-sm btn-outline-info me-1" />
                                <asp:Button runat="server" Text="Hủy đơn" CommandName="CancelMyOrder" CommandArgument='<%# Eval("MaDonHang") %>'
                                    Visible='<%# Eval("TrangThai").ToString() == "Chờ xác nhận" %>'
                                    OnClientClick="return confirm('Bạn chắc chắn muốn hủy đơn hàng này?');"
                                    CssClass="btn btn-sm btn-outline-danger" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

                <asp:Panel ID="pnlMyOrderDetail" runat="server" Visible="false" CssClass="mt-3 pt-3 border-top">
                    <h6 class="fw-bold text-success">Chi tiết đơn hàng #<asp:Label ID="lblMyOrderId" runat="server"></asp:Label></h6>
                    <asp:GridView ID="gvMyOrderItems" runat="server" AutoGenerateColumns="false" CssClass="table table-sm align-middle mb-0">
                        <Columns>
                            <asp:BoundField DataField="TenSanPham" HeaderText="Sản phẩm" />
                            <asp:BoundField DataField="SoLuong" HeaderText="SL" />
                            <asp:BoundField DataField="DonGia" HeaderText="Đơn giá" DataFormatString="{0:N0}đ" />
                            <asp:BoundField DataField="ThanhTien" HeaderText="Thành tiền" DataFormatString="{0:N0}đ" />
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
        </div>
    </form>
</body>
</html>
