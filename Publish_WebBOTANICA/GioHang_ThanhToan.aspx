<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GioHang_ThanhToan.aspx.cs" Inherits="BOTANICA_Web.Cart" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Giỏ hàng &amp; Thanh toán • BOTANICA</title>
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/style.css?v=4" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container py-4">
            <div class="page-header-bar d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
                <a href="Trangchu_Cua hang.aspx" class="btn btn-outline-botanica btn-sm">&laquo; Tiếp tục mua sắm</a>
                <h4 class="fw-bold text-botanica mb-0 d-inline-flex align-items-center gap-2">
                    <svg class="icon-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                        <path d="M6 2 3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4Z" />
                        <path d="M3 6h18" />
                        <path d="M16 10a4 4 0 0 1-8 0" />
                    </svg>
                    Giỏ hàng &amp; Thanh toán
                </h4>
                <div class="d-flex gap-2">
                    <a href="CamNangChamSocCay_LienHe.aspx" class="btn btn-outline-botanica btn-sm">Cẩm nang &amp; Liên hệ</a>
                    <a href="TaiKhoanCaNhan_LichSuDonHang.aspx" class="btn btn-outline-botanica btn-sm">Tài khoản &amp; Đơn hàng</a>
                </div>
            </div>

            <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-danger py-2 small">
                <asp:Label ID="lblAlert" runat="server"></asp:Label>
            </asp:Panel>

            <div class="row g-4">
                <div class="col-lg-7">
                    <div class="surface-card p-4">
                        <h5 class="fw-bold text-botanica mb-3">Sản phẩm trong giỏ</h5>
                        <div class="table-responsive">
                        <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="false"
                            OnRowCommand="gvCart_RowCommand" CssClass="table align-middle"
                            EmptyDataText="Giỏ hàng của bạn đang trống.">
                            <Columns>
                                <asp:BoundField DataField="TenSanPham" HeaderText="Sản phẩm" />
                                <asp:BoundField DataField="GiaBan" HeaderText="Đơn giá" DataFormatString="{0:N0}đ" />
                                <asp:TemplateField HeaderText="Số lượng">
                                    <ItemTemplate>
                                        <div class="d-flex align-items-center gap-1">
                                            <asp:LinkButton runat="server" CommandName="DecQty" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn btn-outline-secondary btn-sm qty-btn" aria-label="Giảm số lượng">-</asp:LinkButton>
                                            <span class="px-2 fw-semibold"><%# Eval("SoLuong") %></span>
                                            <asp:LinkButton runat="server" CommandName="IncQty" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn btn-outline-secondary btn-sm qty-btn" aria-label="Tăng số lượng">+</asp:LinkButton>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ThanhTien" HeaderText="Thành tiền" DataFormatString="{0:N0}đ" />
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" CommandName="RemoveItem" CommandArgument='<%# Eval("MaSanPham") %>' CssClass="btn btn-sm btn-outline-danger qty-btn" aria-label="Xóa sản phẩm">&times;</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        </div>

                        <div class="input-group input-group-sm mt-3 mb-2" style="max-width:360px;">
                            <asp:TextBox ID="txtPromoCode" runat="server" CssClass="form-control" placeholder="Nhập mã giảm giá"></asp:TextBox>
                            <asp:Button ID="btnApplyPromo" runat="server" Text="Áp dụng" OnClick="btnApplyPromo_Click" CssClass="btn btn-outline-botanica" />
                        </div>
                        <asp:Label ID="lblPromoMsg" runat="server" CssClass="small d-block mb-2"></asp:Label>

                        <asp:Panel ID="pnlAvailablePromos" runat="server" Visible="false" CssClass="p-2 bg-botanica-cream rounded-3">
                            <div class="small fw-semibold text-botanica mb-1">Mã giảm giá khả dụng:</div>
                            <asp:Repeater ID="rptAvailablePromos" runat="server" OnItemCommand="rptAvailablePromos_ItemCommand">
                                <ItemTemplate>
                                    <div class="d-flex justify-content-between align-items-center small py-1 border-bottom">
                                        <div>
                                            <span class="badge-botanica-promo"><%# Eval("MaCode") %></span>
                                            <span class="text-muted ms-1"><%# Eval("MoTaNgan") %></span>
                                        </div>
                                        <asp:LinkButton runat="server" CommandName="UsePromo" CommandArgument='<%# Eval("MaCode") %>' CssClass="btn btn-link btn-sm p-0 text-botanica fw-semibold text-decoration-none">Dùng mã</asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>
                    </div>
                </div>

                <div class="col-lg-5">
                    <div class="surface-card p-4">
                        <h5 class="fw-bold text-botanica mb-3">Thông tin giao hàng &amp; Thanh toán</h5>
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
                            <div class="d-flex justify-content-between fw-bold fs-5 text-botanica mt-2" style="font-variant-numeric: tabular-nums;">
                                <span>Tổng thanh toán:</span>
                                <asp:Label ID="lblTotal" runat="server" Text="0đ"></asp:Label>
                            </div>
                        </div>

                        <asp:Button ID="btnCheckout" runat="server" Text="Xác nhận đặt hàng" OnClick="btnCheckout_Click" CssClass="btn btn-botanica w-100 py-2" />

                        <!-- Cổng thanh toán trực tuyến / Chuyển khoản -->
                        <asp:Panel ID="pnlOnlineGateway" runat="server" Visible="false" CssClass="mt-3 p-3 bg-botanica-soft rounded-3 small" style="border: 1px solid var(--botanica-sage);">
                            <asp:HiddenField ID="hfCreatedOrderId" runat="server" />
                            <div class="fw-bold text-botanica mb-1 d-inline-flex align-items-center gap-1">
                                <svg class="icon-svg-sm" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                    <rect width="20" height="14" x="2" y="5" rx="2" />
                                    <line x1="2" x2="22" y1="10" y2="10" />
                                </svg>
                                Thanh toán cho đơn hàng #<asp:Label ID="lblPayOrderId" runat="server"></asp:Label>
                            </div>
                            <div>Số tiền: <strong class="text-danger"><asp:Label ID="lblPayAmount" runat="server"></asp:Label></strong></div>
                            <div>Ngân hàng: <strong>Vietcombank - 1029384756 (BOTANICA GARDEN)</strong></div>
                            <div>Nội dung: <strong>BOTANICA #<asp:Label ID="lblPayCode" runat="server"></asp:Label></strong></div>
                            <asp:Button ID="btnConfirmOnlinePay" runat="server" Text="Xác nhận đã thanh toán trực tuyến" OnClick="btnConfirmOnlinePay_Click" CssClass="btn btn-botanica btn-sm w-100 mt-2" CausesValidation="false" />
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
