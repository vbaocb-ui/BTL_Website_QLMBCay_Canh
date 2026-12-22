<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="BOTANICA_Web.Cart" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Giỏ hàng &amp; Thanh toán • BOTANICA</title>
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/style.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container py-4">
            <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4 pb-2 border-bottom">
                <a href="Default.aspx" class="btn btn-outline-success btn-sm">&laquo; Tiếp tục mua sắm</a>
                <h4 class="fw-bold text-success mb-0">&#128722; GIỎ HÀNG &amp; THANH TOÁN</h4>
                <div class="d-flex gap-2">
                    <a href="Blog.aspx" class="btn btn-outline-secondary btn-sm">Cẩm nang &amp; Liên hệ</a>
                    <a href="CustomerProfile.aspx" class="btn btn-outline-success btn-sm">Tài khoản &amp; Đơn hàng</a>
                </div>
            </div>

            <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-danger py-2 small">
                <asp:Label ID="lblAlert" runat="server"></asp:Label>
            </asp:Panel>

            <div class="row g-4">
                <div class="col-lg-7">
                    <div class="card border-0 shadow-sm rounded-4 p-4">
                        <h5 class="fw-bold text-success mb-3">Sản phẩm trong giỏ</h5>
                        <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="false"
                            OnRowCommand="gvCart_RowCommand" CssClass="table align-middle"
                            EmptyDataText="Giỏ hàng của bạn đang trống.">
                            <Columns>
                                <asp:BoundField DataField="TenSanPham" HeaderText="Sản phẩm" />
                                <asp:BoundField DataField="GiaBan" HeaderText="Đơn giá" DataFormatString="{0:N0}đ" />
                                <asp:TemplateField HeaderText="Số lượng">
                                    <ItemTemplate>
                                        <div class="d-flex align-items-center gap-1">
                                            <asp:LinkButton runat="server" CommandName="DecQty" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn btn-outline-secondary btn-sm py-0 px-2">-</asp:LinkButton>
                                            <span class="px-2 fw-semibold"><%# Eval("SoLuong") %></span>
                                            <asp:LinkButton runat="server" CommandName="IncQty" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn btn-outline-secondary btn-sm py-0 px-2">+</asp:LinkButton>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ThanhTien" HeaderText="Thành tiền" DataFormatString="{0:N0}đ" />
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" CommandName="RemoveItem" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn btn-sm btn-outline-danger">&times;</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                        <div class="input-group input-group-sm mt-3 mb-2" style="max-width:360px;">
                            <asp:TextBox ID="txtPromoCode" runat="server" CssClass="form-control" placeholder="Nhập mã giảm giá"></asp:TextBox>
                            <asp:Button ID="btnApplyPromo" runat="server" Text="Áp dụng" OnClick="btnApplyPromo_Click" CssClass="btn btn-outline-success" />
                        </div>
                        <asp:Label ID="lblPromoMsg" runat="server" CssClass="small d-block mb-2"></asp:Label>

                        <asp:Panel ID="pnlAvailablePromos" runat="server" Visible="false" CssClass="p-2 bg-light rounded-3">
                            <div class="small fw-semibold text-success mb-1">Mã giảm giá khả dụng:</div>
                            <asp:Repeater ID="rptAvailablePromos" runat="server" OnItemCommand="rptAvailablePromos_ItemCommand">
                                <ItemTemplate>
                                    <div class="d-flex justify-content-between align-items-center small py-1 border-bottom">
                                        <div>
                                            <span class="badge bg-success"><%# Eval("MaCode") %></span>
                                            <span class="text-muted ms-1"><%# Eval("MoTaNgan") %></span>
                                        </div>
                                        <asp:LinkButton runat="server" CommandName="UsePromo" CommandArgument='<%# Eval("MaCode") %>' CssClass="btn btn-link btn-sm p-0 text-success fw-semibold text-decoration-none">Dùng mã</asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>
                    </div>
                </div>

                <div class="col-lg-5">
                    <div class="card border-0 shadow-sm rounded-4 p-4">
                        <h5 class="fw-bold text-success mb-3">Thông tin giao hàng &amp; Thanh toán</h5>
                        <asp:DropDownList ID="ddlSavedAddress" runat="server" Visible="false" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlSavedAddress_SelectedIndexChanged" CssClass="form-select form-select-sm mb-2"></asp:DropDownList>
                        <div class="mb-2">
                            <label class="form-label small fw-semibold">Tên người nhận *</label>
                            <asp:TextBox ID="txtReceiverName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="mb-2">
                            <label class="form-label small fw-semibold">Số điện thoại *</label>
                            <asp:TextBox ID="txtReceiverPhone" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="mb-2">
                            <label class="form-label small fw-semibold">Địa chỉ giao hàng *</label>
                            <asp:TextBox ID="txtReceiverAddress" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnTextChanged="txtReceiverAddress_TextChanged"></asp:TextBox>
                        </div>
                        <div class="mb-2">
                            <label class="form-label small fw-semibold">Ghi chú</label>
                            <asp:TextBox ID="txtOrderNote" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <label class="form-label small fw-semibold">Phương thức thanh toán</label>
                            <asp:DropDownList ID="ddlPayment" runat="server" CssClass="form-select form-select-sm">
                                <asp:ListItem Value="Thanh toán khi nhận hàng (COD)">Thanh toán khi nhận hàng (COD)</asp:ListItem>
                                <asp:ListItem Value="Chuyển khoản ngân hàng">Chuyển khoản ngân hàng</asp:ListItem>
                                <asp:ListItem Value="Thanh toán trực tuyến">Thanh toán trực tuyến (Cổng thanh toán)</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="border-top pt-3 mb-3">
                            <div class="d-flex justify-content-between small text-muted">
                                <span>Tạm tính:</span>
                                <asp:Label ID="lblSubTotal" runat="server" Text="0đ"></asp:Label>
                            </div>
                            <div class="d-flex justify-content-between small text-danger">
                                <span>Giảm giá:</span>
                                <asp:Label ID="lblDiscount" runat="server" Text="0đ"></asp:Label>
                            </div>
                            <div class="d-flex justify-content-between small text-muted">
                                <span>Phí vận chuyển (Miễn phí &ge; 500.000đ):</span>
                                <asp:Label ID="lblShipFee" runat="server" Text="0đ"></asp:Label>
                            </div>
                            <div class="d-flex justify-content-between fw-bold fs-5 text-success mt-2">
                                <span>Tổng thanh toán:</span>
                                <asp:Label ID="lblTotal" runat="server" Text="0đ"></asp:Label>
                            </div>
                        </div>

                        <asp:Button ID="btnCheckout" runat="server" Text="Xác nhận đặt hàng" OnClick="btnCheckout_Click" CssClass="btn btn-botanica w-100" />

                        <!-- Cổng thanh toán trực tuyến / Chuyển khoản -->
                        <asp:Panel ID="pnlOnlineGateway" runat="server" Visible="false" CssClass="mt-3 p-3 bg-light border border-success rounded-3 small">
                            <asp:HiddenField ID="hfCreatedOrderId" runat="server" />
                            <div class="fw-bold text-success mb-1">&#128179; Thanh toán cho đơn hàng #<asp:Label ID="lblPayOrderId" runat="server"></asp:Label></div>
                            <div>Số tiền: <strong class="text-danger"><asp:Label ID="lblPayAmount" runat="server"></asp:Label></strong></div>
                            <div>Ngân hàng: <strong>Vietcombank - 1029384756 (BOTANICA GARDEN)</strong></div>
                            <div>Nội dung: <strong>BOTANICA #<asp:Label ID="lblPayCode" runat="server"></asp:Label></strong></div>
                            <asp:Button ID="btnConfirmOnlinePay" runat="server" Text="Xác nhận đã thanh toán trực tuyến" OnClick="btnConfirmOnlinePay_Click" CssClass="btn btn-success btn-sm w-100 mt-2" CausesValidation="false" />
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
