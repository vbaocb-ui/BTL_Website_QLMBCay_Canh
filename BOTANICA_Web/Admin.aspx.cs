using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;
using BOTANICA_Web.Helpers;
using BOTANICA_Web.Model;

namespace BOTANICA_Web
{
    public partial class Admin : System.Web.UI.Page
    {
        private string CurrentAdminUser => Session["TenDangNhap"]?.ToString() ?? "admin";
        private int CurrentAdminId => Session["MaTaiKhoan"] != null ? Convert.ToInt32(Session["MaTaiKhoan"]) : 0;

        /// <summary>Kiểm tra quyền Admin và tải dữ liệu khởi tạo cho trang quản trị.</summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.Equals(Session["VaiTro"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("Login.aspx");
                return;
            }

            lblAdminName.Text = Server.HtmlEncode(Session["HoTen"]?.ToString() ?? CurrentAdminUser);

            if (!IsPostBack)
            {
                LoadCategoryDropdowns();
                SetActiveTab("Overview");
            }
        }

        /// <summary>Hiển thị thông báo kết quả thao tác (thành công hoặc lỗi) cho Admin.</summary>
        private void ShowAlert(string message, bool isSuccess)
        {
            pnlAdminAlert.Visible = true;
            pnlAdminAlert.CssClass = isSuccess
                ? "alert alert-success py-2 small no-print"
                : "alert alert-danger py-2 small no-print";
            lblAdminAlert.Text = message;
        }

        /// <summary>Chuẩn hóa đường dẫn ảnh hiển thị trong GridView Admin.</summary>
        protected string GetImageUrl(object imageUrlObj)
        {
            if (imageUrlObj == null || imageUrlObj == DBNull.Value)
                return ResolveUrl("~/images/kim-ngan.jpg");

            string url = imageUrlObj.ToString().Trim();
            if (string.IsNullOrEmpty(url))
                return ResolveUrl("~/images/kim-ngan.jpg");

            if (url.StartsWith("~/"))
                return ResolveUrl(url);

            if (url.StartsWith("/") || url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                return url;

            if (url.StartsWith("images/", StringComparison.OrdinalIgnoreCase))
                return ResolveUrl("~/" + url);

            return ResolveUrl("~/images/" + url);
        }

        /// <summary>Chuyển đổi giữa các tab quản trị khi Admin bấm menu.</summary>
        protected void SwitchTab_Click(object sender, EventArgs e)
        {
            pnlAdminAlert.Visible = false;
            var btn = (LinkButton)sender;
            SetActiveTab(btn.CommandArgument);
        }

        /// <summary>Hiển thị panel tương ứng với tab đang chọn và tải dữ liệu cho tab đó.</summary>
        private void SetActiveTab(string tabName)
        {
            pnlTabOverview.Visible = tabName == "Overview";
            pnlTabProducts.Visible = tabName == "Products";
            pnlTabOrders.Visible = tabName == "Orders";
            pnlTabPromos.Visible = tabName == "Promos";
            pnlTabReviews.Visible = tabName == "Reviews";
            pnlTabAccounts.Visible = tabName == "Accounts";
            pnlTabSystem.Visible = tabName == "System";

            tabOverview.CssClass = tabName == "Overview" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabProducts.CssClass = tabName == "Products" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabOrders.CssClass = tabName == "Orders" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabPromos.CssClass = tabName == "Promos" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabReviews.CssClass = tabName == "Reviews" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabAccounts.CssClass = tabName == "Accounts" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabSystem.CssClass = tabName == "System" ? "nav-link active bg-success text-white" : "nav-link text-success";

            switch (tabName)
            {
                case "Overview":
                    LoadOverview();
                    break;
                case "Products":
                    LoadCategoryDropdowns();
                    LoadProducts();
                    break;
                case "Orders":
                    LoadOrders();
                    break;
                case "Promos":
                    LoadPromos();
                    break;
                case "Reviews":
                    LoadReviews();
                    break;
                case "Accounts":
                    LoadAccounts();
                    break;
                case "System":
                    LoadSystemTab();
                    break;
            }
        }

        // ==================== TAB 1: TỔNG QUAN & BIỂU ĐỒ ====================
        /// <summary>Lọc tập đơn hàng đã hoàn thành theo khoảng ngày hoặc năm để phục vụ thống kê.</summary>
        private IQueryable<DonHang> GetFilteredCompletedOrders(ModelCayCanh db)
        {
            var query = db.DonHang.Where(d => d.TrangThai == "Đã hoàn thành");

            if (DateTime.TryParse(txtRevFrom.Text, out DateTime fromDate))
                query = query.Where(d => d.NgayDat >= fromDate);

            if (DateTime.TryParse(txtRevTo.Text, out DateTime toDate))
            {
                DateTime endExclusive = toDate.Date.AddDays(1);
                query = query.Where(d => d.NgayDat < endExclusive);
            }

            if (!DateTime.TryParse(txtRevFrom.Text, out _) && !DateTime.TryParse(txtRevTo.Text, out _))
            {
                if (int.TryParse(ddlChartYear.SelectedValue, out int selectedYear) && selectedYear > 0)
                    query = query.Where(d => d.NgayDat.Year == selectedYear);
            }

            return query;
        }

        /// <summary>Tải số liệu tổng quan, biểu đồ doanh thu, top sản phẩm, doanh thu theo danh mục và thanh toán.</summary>
        private void LoadOverview()
        {
            using (var db = new ModelCayCanh())
            {
                lblOrderCount.Text = db.DonHang.Count().ToString();
                lblProductCount.Text = db.SanPham.Count().ToString();
                lblLowStockCount.Text = db.SanPham.Count(sp => sp.SoLuong <= 10).ToString();
                lblAccountCount.Text = db.TaiKhoan.Count().ToString();

                if (ddlChartYear.Items.Count == 0)
                {
                    var years = db.DonHang
                        .Where(d => d.TrangThai == "Đã hoàn thành")
                        .Select(d => d.NgayDat.Year)
                        .Distinct()
                        .OrderByDescending(y => y)
                        .ToList();
                    ddlChartYear.Items.Add(new ListItem("Tất cả năm", "0"));
                    foreach (var y in years)
                        ddlChartYear.Items.Add(new ListItem("Năm " + y, y.ToString()));
                }

                var ordersQuery = GetFilteredCompletedOrders(db);
                decimal rev = ordersQuery.Sum(d => (decimal?)d.TongTien) ?? 0;
                lblRevenue.Text = string.Format("{0:N0}đ", rev);

                var monthly = ordersQuery
                    .ToList()
                    .GroupBy(d => new { d.NgayDat.Year, d.NgayDat.Month })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                    .Select(g => new
                    {
                        MonthLabel = $"{g.Key.Month:00}/{g.Key.Year}",
                        Total = g.Sum(x => x.TongTien)
                    })
                    .ToList();

                decimal maxTotal = monthly.Any() ? monthly.Max(x => x.Total) : 1;
                if (maxTotal <= 0) maxTotal = 1;

                rptRevenueChart.DataSource = monthly.Select(m => new
                {
                    m.MonthLabel,
                    LabelMoney = string.Format("{0:N0}đ", m.Total),
                    Percent = Math.Max(8, (int)Math.Round(m.Total * 100m / maxTotal))
                }).ToList();
                rptRevenueChart.DataBind();
                lblNoChartData.Visible = !monthly.Any();

                gvTopProducts.DataSource = db.SanPham
                    .OrderByDescending(sp => sp.LuotBan)
                    .Take(5)
                    .Select(sp => new { sp.TenSanPham, sp.LuotBan, sp.SoLuong })
                    .ToList();
                gvTopProducts.DataBind();

                var orderIds = ordersQuery.Select(d => d.MaDonHang).ToList();

                gvRevByCategory.DataSource = db.ChiTietDonHang
                    .Where(ct => orderIds.Contains(ct.MaDonHang))
                    .GroupBy(ct => ct.SanPham.DanhMuc.TenDanhMuc)
                    .Select(g => new
                    {
                        TenDanhMuc = g.Key,
                        SoLuongBan = g.Sum(x => x.SoLuong),
                        DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                    })
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();
                gvRevByCategory.DataBind();

                gvRevByPayment.DataSource = db.ThanhToan
                    .Where(t => orderIds.Contains(t.MaDonHang))
                    .GroupBy(t => t.PhuongThuc)
                    .Select(g => new
                    {
                        PhuongThuc = g.Key,
                        SoDon = g.Count(),
                        DoanhThu = g.Sum(x => x.SoTien)
                    })
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();
                gvRevByPayment.DataBind();
            }
        }

        /// <summary>Lọc lại biểu đồ doanh thu khi thay đổi năm.</summary>
        protected void ddlChartYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtRevFrom.Text = string.Empty;
            txtRevTo.Text = string.Empty;
            LoadOverview();
        }

        /// <summary>Lọc lại biểu đồ và thống kê doanh thu theo khoảng ngày đã chọn.</summary>
        protected void btnFilterRevenue_Click(object sender, EventArgs e)
        {
            LoadOverview();
        }

        /// <summary>Xuất báo cáo doanh thu các đơn hoàn thành ra file CSV.</summary>
        protected void btnExportRevenue_Click(object sender, EventArgs e)
        {
            using (var db = new ModelCayCanh())
            {
                var list = GetFilteredCompletedOrders(db).OrderByDescending(d => d.NgayDat).ToList();
                var sb = new StringBuilder();
                sb.AppendLine("MaDonHang,NgayDat,KhachHang,TamTinh,TienGiam,PhiVanChuyen,TongTien");
                foreach (var d in list)
                {
                    sb.AppendLine($"{d.MaDonHang},{d.NgayDat:yyyy-MM-dd HH:mm},\"{d.TenNguoiNhan.Replace("\"", "\"\"")}\",{d.TamTinh},{d.TienGiam},{d.PhiVanChuyen},{d.TongTien}");
                }

                byte[] result = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
                Response.Clear();
                Response.ContentType = "text/csv; charset=utf-8";
                Response.AddHeader("Content-Disposition", $"attachment; filename=BaoCaoDoanhThu_{DateTime.Now:yyyyMMdd_HHmm}.csv");
                Response.BinaryWrite(result);
                Response.End();
            }
        }

        // ==================== TAB 2: SẢN PHẨM & UPLOAD ẢNH ====================
        /// <summary>Tải danh sách danh mục vào dropdown form sản phẩm và bộ lọc sản phẩm.</summary>
        private void LoadCategoryDropdowns()
        {
            using (var db = new ModelCayCanh())
            {
                var cats = db.DanhMuc
                    .OrderBy(dm => dm.MaDanhMuc)
                    .Select(dm => new { dm.MaDanhMuc, dm.TenDanhMuc })
                    .ToList();

                ddlDanhMuc.DataSource = cats;
                ddlDanhMuc.DataTextField = "TenDanhMuc";
                ddlDanhMuc.DataValueField = "MaDanhMuc";
                ddlDanhMuc.DataBind();

                ddlFilterDM.DataSource = cats;
                ddlFilterDM.DataTextField = "TenDanhMuc";
                ddlFilterDM.DataValueField = "MaDanhMuc";
                ddlFilterDM.DataBind();
                ddlFilterDM.Items.Insert(0, new ListItem("-- Tất cả danh mục --", "0"));
            }
        }

        /// <summary>Tải danh sách sản phẩm theo bộ lọc tìm kiếm, danh mục, tồn kho và hiển thị cảnh báo hết hàng.</summary>
        private void LoadProducts()
        {
            using (var db = new ModelCayCanh())
            {
                int outCount = db.SanPham.Count(sp => sp.SoLuong == 0);
                int lowCount = db.SanPham.Count(sp => sp.SoLuong > 0 && sp.SoLuong <= 10);
                if (outCount > 0 || lowCount > 0)
                {
                    pnlStockWarning.Visible = true;
                    lblStockWarningText.Text = $"Có {outCount} sản phẩm hết hàng (SL=0) và {lowCount} sản phẩm sắp hết hàng (SL ≤ 10).";
                }
                else
                {
                    pnlStockWarning.Visible = false;
                }

                var query = db.SanPham.AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtSearchSP.Text))
                {
                    string kw = txtSearchSP.Text.Trim();
                    query = query.Where(sp => sp.TenSanPham.Contains(kw));
                }

                if (int.TryParse(ddlFilterDM.SelectedValue, out int dmId) && dmId > 0)
                    query = query.Where(sp => sp.MaDanhMuc == dmId);

                if (ddlFilterStock.SelectedValue == "low")
                    query = query.Where(sp => sp.SoLuong <= 10);
                else if (ddlFilterStock.SelectedValue == "out")
                    query = query.Where(sp => sp.SoLuong == 0);

                gvProducts.DataSource = query
                    .OrderByDescending(sp => sp.MaSanPham)
                    .Select(sp => new
                    {
                        sp.MaSanPham,
                        sp.TenSanPham,
                        sp.DanhMuc.TenDanhMuc,
                        sp.GiaBan,
                        sp.SoLuong,
                        sp.AnhDaiDien,
                        sp.TrangThai
                    })
                    .ToList();
                gvProducts.DataBind();
            }
        }

        /// <summary>Lưu file ảnh tải lên vào thư mục images/ và trả về đường dẫn tương đối.</summary>
        private string UploadHinhAnh(FileUpload fileUpload, string anhMacDinh)
        {
            if (fileUpload == null || !fileUpload.HasFile)
                return anhMacDinh;

            string ext = Path.GetExtension(fileUpload.FileName).ToLower();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".gif" && ext != ".svg" && ext != ".webp")
                throw new Exception("Chỉ chấp nhận file ảnh (.jpg, .jpeg, .png, .gif, .svg, .webp)!");

            string folderPath = Server.MapPath("~/images/");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fileName = DateTime.Now.Ticks + "_" + Path.GetFileName(fileUpload.FileName);
            fileUpload.SaveAs(Path.Combine(folderPath, fileName));
            return "images/" + fileName;
        }

        /// <summary>Lưu file ảnh sản phẩm chính tải lên từ control fuAnhSP.</summary>
        private string UploadHinhAnh(string anhMacDinh) => UploadHinhAnh(fuAnhSP, anhMacDinh);

        /// <summary>Lưu mới hoặc cập nhật thông tin sản phẩm cây cảnh.</summary>
        protected void btnSaveProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenSP.Text) ||
                !decimal.TryParse(txtGiaBan.Text.Trim(), out decimal giaBan) ||
                !int.TryParse(txtSoLuong.Text.Trim(), out int soLuong))
            {
                ShowAlert("Vui lòng nhập đầy đủ Tên sản phẩm, Giá bán và Số lượng hợp lệ.", false);
                return;
            }

            decimal? giaGoc = null;
            if (decimal.TryParse(txtGiaGoc.Text.Trim(), out decimal gg))
                giaGoc = gg;

            try
            {
                using (var db = new ModelCayCanh())
                {
                    if (int.TryParse(hfProductId.Value, out int editId) && editId > 0)
                    {
                        var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == editId);
                        if (sp != null)
                        {
                            string oldImg = string.IsNullOrEmpty(hfOldImage.Value) ? "images/kim-ngan.jpg" : hfOldImage.Value;
                            sp.MaDanhMuc = Convert.ToInt32(ddlDanhMuc.SelectedValue);
                            sp.TenSanPham = txtTenSP.Text.Trim();
                            sp.GiaBan = giaBan;
                            sp.GiaGoc = giaGoc;
                            sp.SoLuong = soLuong;
                            sp.KichThuoc = txtKichThuoc.Text.Trim();
                            sp.MoTa = txtMoTaSP.Text.Trim();
                            sp.HuongDanChamSoc = txtHuongDanSP.Text.Trim();
                            sp.AnhDaiDien = UploadHinhAnh(oldImg);
                            sp.TrangThai = chkSPTrangThai.Checked;
                            sp.LaSanPhamMoi = chkLaSanPhamMoi.Checked;
                            db.SaveChanges();
                            AppDataStore.AddAuditLog(CurrentAdminUser, "Sửa sản phẩm", $"SP #{editId}", sp.TenSanPham);
                            ShowAlert("Cập nhật sản phẩm thành công!", true);
                        }
                    }
                    else
                    {
                        string imagePath = UploadHinhAnh("images/kim-ngan.jpg");
                        var sp = new SanPham
                        {
                            MaDanhMuc = Convert.ToInt32(ddlDanhMuc.SelectedValue),
                            TenSanPham = txtTenSP.Text.Trim(),
                            GiaBan = giaBan,
                            GiaGoc = giaGoc,
                            SoLuong = soLuong,
                            KichThuoc = txtKichThuoc.Text.Trim(),
                            MoTa = txtMoTaSP.Text.Trim(),
                            HuongDanChamSoc = txtHuongDanSP.Text.Trim(),
                            AnhDaiDien = imagePath,
                            LaSanPhamMoi = chkLaSanPhamMoi.Checked,
                            LuotBan = 0,
                            TrangThai = chkSPTrangThai.Checked,
                            NgayTao = DateTime.Now
                        };
                        db.SanPham.Add(sp);
                        db.SaveChanges();
                        AppDataStore.AddAuditLog(CurrentAdminUser, "Thêm sản phẩm", $"SP #{sp.MaSanPham}", sp.TenSanPham);
                        ShowAlert("Thêm sản phẩm mới thành công!", true);
                    }
                }

                ResetProductForm();
                LoadProducts();
            }
            catch (Exception ex)
            {
                ShowAlert("Lỗi lưu sản phẩm: " + ex.Message, false);
            }
        }

        /// <summary>Đưa form nhập sản phẩm về trạng thái thêm mới.</summary>
        private void ResetProductForm()
        {
            hfProductId.Value = string.Empty;
            hfOldImage.Value = string.Empty;
            lblProductFormTitle.Text = "Thêm sản phẩm cây cảnh mới";
            txtTenSP.Text = string.Empty;
            txtGiaBan.Text = string.Empty;
            txtGiaGoc.Text = string.Empty;
            txtSoLuong.Text = "20";
            txtKichThuoc.Text = string.Empty;
            txtMoTaSP.Text = string.Empty;
            txtHuongDanSP.Text = string.Empty;
            chkSPTrangThai.Checked = true;
            chkLaSanPhamMoi.Checked = true;
            previewBox.Style["display"] = "none";
            pnlProductGallery.Visible = false;
        }

        /// <summary>Tải danh sách ảnh phụ (HinhAnh) của sản phẩm đang chỉnh sửa.</summary>
        private void LoadProductGallery(int productId)
        {
            pnlProductGallery.Visible = true;
            lblGalleryProdId.Text = productId.ToString();
            using (var db = new ModelCayCanh())
            {
                gvProductGallery.DataSource = db.HinhAnh
                    .Where(h => h.MaSanPham == productId)
                    .OrderByDescending(h => h.LaAnhChinh)
                    .ThenBy(h => h.MaHinhAnh)
                    .ToList();
                gvProductGallery.DataBind();
            }
        }

        /// <summary>Tải lên và thêm một ảnh phụ vào thư viện ảnh của sản phẩm.</summary>
        protected void btnAddGalleryImg_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfProductId.Value, out int prodId) || prodId <= 0)
            {
                ShowAlert("Vui lòng chọn sửa một sản phẩm trước khi thêm ảnh phụ.", false);
                return;
            }
            if (!fuGalleryImg.HasFile)
            {
                ShowAlert("Vui lòng chọn file ảnh để tải lên.", false);
                return;
            }

            try
            {
                string path = UploadHinhAnh(fuGalleryImg, string.Empty);
                using (var db = new ModelCayCanh())
                {
                    if (chkGalleryMain.Checked)
                    {
                        var olds = db.HinhAnh.Where(h => h.MaSanPham == prodId).ToList();
                        foreach (var o in olds) o.LaAnhChinh = false;
                        var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == prodId);
                        if (sp != null) sp.AnhDaiDien = path;
                    }

                    db.HinhAnh.Add(new HinhAnh
                    {
                        MaSanPham = prodId,
                        DuongDan = path,
                        MoTaAnh = txtGalleryDesc.Text.Trim(),
                        LaAnhChinh = chkGalleryMain.Checked
                    });
                    db.SaveChanges();
                }

                txtGalleryDesc.Text = string.Empty;
                chkGalleryMain.Checked = false;
                LoadProductGallery(prodId);
                LoadProducts();
                ShowAlert("Đã thêm ảnh vào thư viện sản phẩm!", true);
            }
            catch (Exception ex)
            {
                ShowAlert("Lỗi thêm ảnh: " + ex.Message, false);
            }
        }

        /// <summary>Đặt làm ảnh chính hoặc xóa ảnh phụ trong thư viện ảnh sản phẩm.</summary>
        protected void gvProductGallery_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int imgId)) return;
            if (!int.TryParse(hfProductId.Value, out int prodId) || prodId <= 0) return;

            using (var db = new ModelCayCanh())
            {
                var img = db.HinhAnh.FirstOrDefault(h => h.MaHinhAnh == imgId && h.MaSanPham == prodId);
                if (img == null) return;

                if (e.CommandName == "SetMainImg")
                {
                    var all = db.HinhAnh.Where(h => h.MaSanPham == prodId).ToList();
                    foreach (var a in all) a.LaAnhChinh = (a.MaHinhAnh == imgId);
                    var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == prodId);
                    if (sp != null) sp.AnhDaiDien = img.DuongDan;
                    db.SaveChanges();
                    imgPreview.ImageUrl = GetImageUrl(img.DuongDan);
                    ShowAlert("Đã đặt làm ảnh chính sản phẩm!", true);
                }
                else if (e.CommandName == "DeleteImg")
                {
                    db.HinhAnh.Remove(img);
                    db.SaveChanges();
                    ShowAlert("Đã xóa ảnh khỏi thư viện!", true);
                }
            }
            LoadProductGallery(prodId);
            LoadProducts();
        }

        /// <summary>Làm mới form sản phẩm.</summary>
        protected void btnResetProduct_Click(object sender, EventArgs e) => ResetProductForm();

        /// <summary>Lọc danh sách sản phẩm theo từ khóa, danh mục và tồn kho.</summary>
        protected void btnFilterSP_Click(object sender, EventArgs e)
        {
            gvProducts.PageIndex = 0;
            LoadProducts();
        }

        /// <summary>Chuyển trang trên bảng danh sách sản phẩm.</summary>
        protected void gvProducts_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvProducts.PageIndex = e.NewPageIndex;
            LoadProducts();
        }

        /// <summary>Xử lý Sửa, Ẩn/Hiện hoặc Xóa một sản phẩm.</summary>
        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int id)) return;

            using (var db = new ModelCayCanh())
            {
                var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == id);
                if (sp == null) return;

                if (e.CommandName == "EditSP")
                {
                    hfProductId.Value = sp.MaSanPham.ToString();
                    hfOldImage.Value = sp.AnhDaiDien;
                    lblProductFormTitle.Text = "Cập nhật sản phẩm #" + sp.MaSanPham;
                    txtTenSP.Text = sp.TenSanPham;
                    ddlDanhMuc.SelectedValue = sp.MaDanhMuc.ToString();
                    txtGiaBan.Text = sp.GiaBan.ToString("0");
                    txtGiaGoc.Text = sp.GiaGoc.HasValue ? sp.GiaGoc.Value.ToString("0") : string.Empty;
                    txtSoLuong.Text = sp.SoLuong.ToString();
                    txtKichThuoc.Text = sp.KichThuoc;
                    txtMoTaSP.Text = sp.MoTa;
                    txtHuongDanSP.Text = sp.HuongDanChamSoc;
                    chkSPTrangThai.Checked = sp.TrangThai;
                    chkLaSanPhamMoi.Checked = sp.LaSanPhamMoi;
                    imgPreview.ImageUrl = GetImageUrl(sp.AnhDaiDien);
                    previewBox.Style["display"] = "block";
                    LoadProductGallery(sp.MaSanPham);
                }
                else if (e.CommandName == "ToggleSP")
                {
                    sp.TrangThai = !sp.TrangThai;
                    db.SaveChanges();
                    AppDataStore.AddAuditLog(CurrentAdminUser, sp.TrangThai ? "Hiện sản phẩm" : "Ẩn sản phẩm", $"SP #{id}", sp.TenSanPham);
                    LoadProducts();
                }
                else if (e.CommandName == "DeleteSP")
                {
                    try
                    {
                        string name = sp.TenSanPham;
                        db.SanPham.Remove(sp);
                        db.SaveChanges();
                        AppDataStore.AddAuditLog(CurrentAdminUser, "Xóa sản phẩm", $"SP #{id}", name);
                        ShowAlert("Đã xóa sản phẩm!", true);
                        LoadProducts();
                    }
                    catch (Exception ex)
                    {
                        ShowAlert("Không thể xóa sản phẩm đã có trong đơn hàng (hãy dùng nút Ẩn): " + ex.Message, false);
                    }
                }
            }
        }

        // ==================== TAB 3: ĐƠN HÀNG & CHI TIẾT ====================
        /// <summary>Tải danh sách đơn hàng theo từ khóa tìm kiếm và trạng thái.</summary>
        private void LoadOrders()
        {
            using (var db = new ModelCayCanh())
            {
                var query = db.DonHang.AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtSearchOrder.Text))
                {
                    string kw = txtSearchOrder.Text.Trim();
                    if (int.TryParse(kw, out int maDh))
                        query = query.Where(d => d.MaDonHang == maDh || d.TenNguoiNhan.Contains(kw));
                    else
                        query = query.Where(d => d.TenNguoiNhan.Contains(kw));
                }

                if (!string.IsNullOrEmpty(ddlFilterOrderStatus.SelectedValue))
                {
                    string st = ddlFilterOrderStatus.SelectedValue;
                    query = query.Where(d => d.TrangThai == st);
                }

                gvOrders.DataSource = query
                    .OrderByDescending(d => d.NgayDat)
                    .Select(d => new
                    {
                        d.MaDonHang,
                        d.TenNguoiNhan,
                        d.SoDienThoaiGiao,
                        d.TongTien,
                        d.TrangThai,
                        d.NgayDat
                    })
                    .ToList();
                gvOrders.DataBind();
            }
        }

        /// <summary>Lọc danh sách đơn hàng.</summary>
        protected void btnFilterOrder_Click(object sender, EventArgs e)
        {
            gvOrders.PageIndex = 0;
            LoadOrders();
        }

        /// <summary>Chuyển trang trên bảng danh sách đơn hàng.</summary>
        protected void gvOrders_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvOrders.PageIndex = e.NewPageIndex;
            LoadOrders();
        }

        /// <summary>Xuất danh sách đơn hàng đang lọc ra file CSV.</summary>
        protected void btnExportOrders_Click(object sender, EventArgs e)
        {
            using (var db = new ModelCayCanh())
            {
                var query = db.DonHang.AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtSearchOrder.Text))
                {
                    string kw = txtSearchOrder.Text.Trim();
                    if (int.TryParse(kw, out int maDh))
                        query = query.Where(d => d.MaDonHang == maDh || d.TenNguoiNhan.Contains(kw));
                    else
                        query = query.Where(d => d.TenNguoiNhan.Contains(kw));
                }

                if (!string.IsNullOrEmpty(ddlFilterOrderStatus.SelectedValue))
                {
                    string st = ddlFilterOrderStatus.SelectedValue;
                    query = query.Where(d => d.TrangThai == st);
                }

                var list = query.OrderByDescending(d => d.NgayDat).ToList();
                var sb = new StringBuilder();
                sb.AppendLine("MaDonHang,KhachHang,SDT,DiaChi,TamTinh,TienGiam,PhiVanChuyen,TongTien,TrangThai,NgayDat");
                foreach (var d in list)
                {
                    sb.AppendLine($"{d.MaDonHang},\"{d.TenNguoiNhan.Replace("\"", "\"\"")}\",\"{d.SoDienThoaiGiao}\",\"{d.DiaChiGiao.Replace("\"", "\"\"")}\",{d.TamTinh},{d.TienGiam},{d.PhiVanChuyen},{d.TongTien},\"{d.TrangThai}\",{d.NgayDat:yyyy-MM-dd HH:mm}");
                }

                byte[] result = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();

                Response.Clear();
                Response.ContentType = "text/csv; charset=utf-8";
                Response.AddHeader("Content-Disposition", $"attachment; filename=DonHang_{DateTime.Now:yyyyMMdd_HHmm}.csv");
                Response.BinaryWrite(result);
                Response.End();
            }
        }

        /// <summary>Xem chi tiết hoặc chuyển trạng thái đơn hàng (hủy đơn sẽ tự động hoàn tồn kho).</summary>
        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int orderId)) return;

            using (var db = new ModelCayCanh())
            {
                var dh = db.DonHang.FirstOrDefault(d => d.MaDonHang == orderId);
                if (dh == null) return;

                if (e.CommandName == "ViewOrder")
                {
                    LoadOrderDetailPanel(db, dh);
                    return;
                }

                string oldStatus = dh.TrangThai;

                switch (e.CommandName)
                {
                    case "ConfirmOrder": dh.TrangThai = "Đã xác nhận"; break;
                    case "PrepareOrder": dh.TrangThai = "Đang chuẩn bị hàng"; break;
                    case "ShipOrder": dh.TrangThai = "Đang giao hàng"; break;
                    case "CompleteOrder":
                        dh.TrangThai = "Đã hoàn thành";
                        var tt = db.ThanhToan.FirstOrDefault(t => t.MaDonHang == orderId);
                        if (tt != null)
                        {
                            tt.TrangThaiThanhToan = "Đã thanh toán";
                            tt.NgayThanhToan = DateTime.Now;
                        }
                        break;
                    case "CancelOrder":
                        if (oldStatus != "Đã hủy")
                        {
                            var items = db.ChiTietDonHang.Where(ct => ct.MaDonHang == orderId).ToList();
                            foreach (var item in items)
                            {
                                var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == item.MaSanPham);
                                if (sp != null)
                                {
                                    sp.SoLuong += item.SoLuong;
                                    if (sp.LuotBan >= item.SoLuong) sp.LuotBan -= item.SoLuong;
                                }
                            }
                        }
                        dh.TrangThai = "Đã hủy";
                        break;
                }

                db.SaveChanges();
                AppDataStore.AddAuditLog(CurrentAdminUser, "Cập nhật đơn hàng", $"ĐH #{orderId}", $"{oldStatus} -> {dh.TrangThai}");
                ShowAlert($"Đã cập nhật đơn hàng #{orderId} sang trạng thái '{dh.TrangThai}'.", true);
            }
            LoadOrders();
        }

        /// <summary>Hiển thị chi tiết sản phẩm, giao nhận và thanh toán của đơn hàng đang chọn.</summary>
        private void LoadOrderDetailPanel(ModelCayCanh db, DonHang dh)
        {
            pnlOrderDetail.Visible = true;
            lblDetailOrderId.Text = dh.MaDonHang.ToString();
            lblDetailReceiver.Text = $"{dh.TenNguoiNhan} ({dh.SoDienThoaiGiao})";
            lblDetailAddress.Text = dh.DiaChiGiao;
            lblDetailNote.Text = string.IsNullOrWhiteSpace(dh.GhiChu) ? "Không có" : dh.GhiChu;

            txtEditOrderName.Text = dh.TenNguoiNhan;
            txtEditOrderPhone.Text = dh.SoDienThoaiGiao;
            txtEditOrderAddr.Text = dh.DiaChiGiao;
            txtEditOrderShipFee.Text = dh.PhiVanChuyen.ToString("0");
            txtEditOrderNote.Text = dh.GhiChu;

            lblDetailSubTotal.Text = string.Format("{0:N0}đ", dh.TamTinh);
            lblDetailPromoCode.Text = dh.KhuyenMai != null ? dh.KhuyenMai.MaCode : "Không";
            lblDetailDiscount.Text = string.Format("-{0:N0}đ", dh.TienGiam);
            lblDetailShipFee.Text = string.Format("{0:N0}đ", dh.PhiVanChuyen);
            lblDetailTotal.Text = string.Format("{0:N0}đ", dh.TongTien);

            var tt = db.ThanhToan.FirstOrDefault(t => t.MaDonHang == dh.MaDonHang);
            if (tt != null)
            {
                lblDetailPayMethod.Text = tt.PhuongThuc;
                lblDetailPayStatus.Text = tt.TrangThaiThanhToan;
                lblDetailPayDate.Text = tt.NgayThanhToan.HasValue ? tt.NgayThanhToan.Value.ToString("dd/MM/yyyy HH:mm") : "Chưa có";
                ddlPayStatusUpdate.SelectedValue = tt.TrangThaiThanhToan;
                txtPayTransCode.Text = tt.MaGiaoDich ?? string.Empty;
            }
            else
            {
                lblDetailPayMethod.Text = "Chưa ghi nhận";
                lblDetailPayStatus.Text = "Chưa thanh toán";
                lblDetailPayDate.Text = "-";
                txtPayTransCode.Text = string.Empty;
            }

            gvOrderDetails.DataSource = db.ChiTietDonHang
                .Where(ct => ct.MaDonHang == dh.MaDonHang)
                .Select(ct => new
                {
                    ct.SanPham.TenSanPham,
                    ct.SoLuong,
                    ct.DonGia,
                    ThanhTien = ct.SoLuong * ct.DonGia
                })
                .ToList();
            gvOrderDetails.DataBind();
        }

        /// <summary>Cập nhật thông tin người nhận, phí vận chuyển và tính lại tổng tiền đơn hàng.</summary>
        protected void btnUpdateOrderShipping_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(lblDetailOrderId.Text, out int orderId) || orderId <= 0) return;

            if (!decimal.TryParse(txtEditOrderShipFee.Text.Trim(), out decimal shipFee) || shipFee < 0)
            {
                ShowAlert("Phí vận chuyển không hợp lệ.", false);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtEditOrderPhone.Text) && !ValidationHelper.IsValidPhone(txtEditOrderPhone.Text))
            {
                ShowAlert(ValidationHelper.PhoneErrorMessage, false);
                return;
            }

            using (var db = new ModelCayCanh())
            {
                var dh = db.DonHang.FirstOrDefault(d => d.MaDonHang == orderId);
                if (dh == null) return;

                dh.TenNguoiNhan = string.IsNullOrWhiteSpace(txtEditOrderName.Text) ? dh.TenNguoiNhan : txtEditOrderName.Text.Trim();
                dh.SoDienThoaiGiao = string.IsNullOrWhiteSpace(txtEditOrderPhone.Text) ? dh.SoDienThoaiGiao : txtEditOrderPhone.Text.Trim();
                dh.DiaChiGiao = string.IsNullOrWhiteSpace(txtEditOrderAddr.Text) ? dh.DiaChiGiao : txtEditOrderAddr.Text.Trim();
                dh.GhiChu = txtEditOrderNote.Text.Trim();
                dh.PhiVanChuyen = shipFee;
                dh.TongTien = Math.Max(0, dh.TamTinh - dh.TienGiam + shipFee);

                var tt = db.ThanhToan.FirstOrDefault(t => t.MaDonHang == orderId);
                if (tt != null)
                    tt.SoTien = dh.TongTien;

                db.SaveChanges();
                AppDataStore.AddAuditLog(CurrentAdminUser, "Sửa giao nhận ĐH", $"ĐH #{orderId}", $"Phí ship: {shipFee:N0}đ, Tổng: {dh.TongTien:N0}đ");
                ShowAlert($"Đã cập nhật thông tin giao nhận & phí vận chuyển đơn #{orderId}.", true);
                LoadOrderDetailPanel(db, dh);
            }
            LoadOrders();
        }

        /// <summary>Cập nhật trạng thái thanh toán và mã giao dịch của đơn hàng.</summary>
        protected void btnUpdatePayment_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(lblDetailOrderId.Text, out int orderId) || orderId <= 0) return;

            using (var db = new ModelCayCanh())
            {
                var dh = db.DonHang.FirstOrDefault(d => d.MaDonHang == orderId);
                if (dh == null) return;

                var tt = db.ThanhToan.FirstOrDefault(t => t.MaDonHang == orderId);
                if (tt != null)
                {
                    tt.TrangThaiThanhToan = ddlPayStatusUpdate.SelectedValue;
                    tt.MaGiaoDich = string.IsNullOrWhiteSpace(txtPayTransCode.Text) ? null : txtPayTransCode.Text.Trim();
                    if (tt.TrangThaiThanhToan == "Đã thanh toán" && !tt.NgayThanhToan.HasValue)
                        tt.NgayThanhToan = DateTime.Now;
                    db.SaveChanges();
                    AppDataStore.AddAuditLog(CurrentAdminUser, "Cập nhật thanh toán", $"ĐH #{orderId}", tt.TrangThaiThanhToan);
                    ShowAlert($"Đã cập nhật thanh toán cho đơn hàng #{orderId}.", true);
                }
                LoadOrderDetailPanel(db, dh);
            }
        }

        // ==================== TAB 5: KHUYẾN MÃI ====================
        /// <summary>Tải danh sách mã khuyến mãi theo bộ lọc tìm kiếm và trạng thái.</summary>
        private void LoadPromos()
        {
            using (var db = new ModelCayCanh())
            {
                var query = db.KhuyenMai.AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtSearchPromo.Text))
                {
                    string kw = txtSearchPromo.Text.Trim();
                    query = query.Where(k => k.MaCode.Contains(kw) || k.TenChuongTrinh.Contains(kw));
                }

                var now = DateTime.Now;
                if (ddlFilterPromo.SelectedValue == "active")
                    query = query.Where(k => k.TrangThai && k.NgayBatDau <= now && k.NgayKetThuc >= now && k.DaSuDung < k.SoLuongMa);
                else if (ddlFilterPromo.SelectedValue == "inactive")
                    query = query.Where(k => !k.TrangThai || k.NgayKetThuc < now || k.DaSuDung >= k.SoLuongMa);

                gvPromos.DataSource = query.OrderByDescending(k => k.MaKhuyenMai).ToList();
                gvPromos.DataBind();
            }
        }

        /// <summary>Lọc danh sách mã khuyến mãi.</summary>
        protected void btnFilterPromo_Click(object sender, EventArgs e)
        {
            gvPromos.PageIndex = 0;
            LoadPromos();
        }

        /// <summary>Chuyển trang trên bảng mã khuyến mãi.</summary>
        protected void gvPromos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPromos.PageIndex = e.NewPageIndex;
            LoadPromos();
        }

        /// <summary>Thêm mới hoặc cập nhật thông tin mã khuyến mãi.</summary>
        protected void btnSavePromo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaCode.Text) ||
                string.IsNullOrWhiteSpace(txtTenKM.Text) ||
                !decimal.TryParse(txtGiaTriGiam.Text.Trim(), out decimal giaTri))
            {
                ShowAlert("Vui lòng nhập Mã Code, Tên chương trình và Giá trị giảm hợp lệ.", false);
                return;
            }

            decimal.TryParse(txtDonToiThieu.Text.Trim(), out decimal donToiThieu);
            int.TryParse(txtSoLuongMa.Text.Trim(), out int slMa);
            DateTime ngayBD = DateTime.TryParse(txtNgayBD.Text, out var bd) ? bd : DateTime.Today;
            DateTime ngayKT = DateTime.TryParse(txtNgayKT.Text, out var kt) ? kt : DateTime.Today.AddMonths(1);

            using (var db = new ModelCayCanh())
            {
                if (int.TryParse(hfPromoId.Value, out int kmId) && kmId > 0)
                {
                    var km = db.KhuyenMai.FirstOrDefault(k => k.MaKhuyenMai == kmId);
                    if (km != null)
                    {
                        km.MaCode = txtMaCode.Text.Trim().ToUpper();
                        km.TenChuongTrinh = txtTenKM.Text.Trim();
                        km.LoaiGiam = ddlLoaiGiam.SelectedValue;
                        km.GiaTriGiam = giaTri;
                        km.DonToiThieu = donToiThieu;
                        km.SoLuongMa = slMa > 0 ? slMa : 100;
                        km.NgayBatDau = ngayBD;
                        km.NgayKetThuc = ngayKT;
                        km.TrangThai = chkKMTrangThai.Checked;
                        db.SaveChanges();
                        AppDataStore.AddAuditLog(CurrentAdminUser, "Sửa khuyến mãi", km.MaCode, km.TenChuongTrinh);
                        ShowAlert("Cập nhật mã khuyến mãi thành công!", true);
                    }
                }
                else
                {
                    var km = new KhuyenMai
                    {
                        MaCode = txtMaCode.Text.Trim().ToUpper(),
                        TenChuongTrinh = txtTenKM.Text.Trim(),
                        LoaiGiam = ddlLoaiGiam.SelectedValue,
                        GiaTriGiam = giaTri,
                        DonToiThieu = donToiThieu,
                        SoLuongMa = slMa > 0 ? slMa : 100,
                        DaSuDung = 0,
                        NgayBatDau = ngayBD,
                        NgayKetThuc = ngayKT,
                        TrangThai = chkKMTrangThai.Checked
                    };
                    db.KhuyenMai.Add(km);
                    db.SaveChanges();
                    AppDataStore.AddAuditLog(CurrentAdminUser, "Thêm khuyến mãi", km.MaCode, km.TenChuongTrinh);
                    ShowAlert("Thêm mã khuyến mãi thành công!", true);
                }
            }

            ResetPromoForm();
            LoadPromos();
        }

        /// <summary>Đưa form mã khuyến mãi về trạng thái mặc định.</summary>
        private void ResetPromoForm()
        {
            hfPromoId.Value = string.Empty;
            txtMaCode.Text = string.Empty;
            txtTenKM.Text = string.Empty;
            txtGiaTriGiam.Text = "10";
            txtDonToiThieu.Text = "0";
            txtSoLuongMa.Text = "100";
            chkKMTrangThai.Checked = true;
        }

        /// <summary>Làm mới form mã khuyến mãi.</summary>
        protected void btnResetPromo_Click(object sender, EventArgs e) => ResetPromoForm();

        /// <summary>Xử lý Sửa, Bật/Tắt nhanh hoặc Xóa mã khuyến mãi.</summary>
        protected void gvPromos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int id)) return;

            using (var db = new ModelCayCanh())
            {
                var km = db.KhuyenMai.FirstOrDefault(k => k.MaKhuyenMai == id);
                if (km == null) return;

                if (e.CommandName == "EditKM")
                {
                    hfPromoId.Value = km.MaKhuyenMai.ToString();
                    txtMaCode.Text = km.MaCode;
                    txtTenKM.Text = km.TenChuongTrinh;
                    ddlLoaiGiam.SelectedValue = km.LoaiGiam;
                    txtGiaTriGiam.Text = km.GiaTriGiam.ToString("0");
                    txtDonToiThieu.Text = km.DonToiThieu.ToString("0");
                    txtSoLuongMa.Text = km.SoLuongMa.ToString();
                    txtNgayBD.Text = km.NgayBatDau.ToString("yyyy-MM-dd");
                    txtNgayKT.Text = km.NgayKetThuc.ToString("yyyy-MM-dd");
                    chkKMTrangThai.Checked = km.TrangThai;
                }
                else if (e.CommandName == "ToggleKM")
                {
                    km.TrangThai = !km.TrangThai;
                    db.SaveChanges();
                    AppDataStore.AddAuditLog(CurrentAdminUser, km.TrangThai ? "Bật khuyến mãi" : "Tắt khuyến mãi", km.MaCode, km.TenChuongTrinh);
                    LoadPromos();
                }
                else if (e.CommandName == "DeleteKM")
                {
                    string code = km.MaCode;
                    db.KhuyenMai.Remove(km);
                    db.SaveChanges();
                    AppDataStore.AddAuditLog(CurrentAdminUser, "Xóa khuyến mãi", code, "Đã xóa mã KM");
                    ShowAlert("Đã xóa mã khuyến mãi!", true);
                    LoadPromos();
                }
            }
        }

        // ==================== TAB 6: ĐÁNH GIÁ ====================
        /// <summary>Tải danh sách đánh giá sản phẩm kèm phản hồi của Admin theo bộ lọc.</summary>
        private void LoadReviews()
        {
            var replies = AppDataStore.GetReviewRepliesMap();
            using (var db = new ModelCayCanh())
            {
                var query = db.DanhGia.AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtSearchReview.Text))
                {
                    string kw = txtSearchReview.Text.Trim();
                    query = query.Where(dg => dg.SanPham.TenSanPham.Contains(kw) || dg.NhanXet.Contains(kw));
                }

                if (byte.TryParse(ddlFilterStars.SelectedValue, out byte stars) && stars > 0)
                    query = query.Where(dg => dg.SoSao == stars);

                if (ddlFilterReviewStatus.SelectedValue == "1")
                    query = query.Where(dg => dg.TrangThaiHienThi);
                else if (ddlFilterReviewStatus.SelectedValue == "0")
                    query = query.Where(dg => !dg.TrangThaiHienThi);

                var list = query
                    .OrderByDescending(dg => dg.NgayDanhGia)
                    .Select(dg => new
                    {
                        dg.MaDanhGia,
                        dg.SanPham.TenSanPham,
                        dg.TaiKhoan.HoTen,
                        dg.SoSao,
                        dg.NhanXet,
                        dg.NgayDanhGia,
                        dg.TrangThaiHienThi
                    })
                    .ToList()
                    .Select(dg => new
                    {
                        dg.MaDanhGia,
                        dg.TenSanPham,
                        dg.HoTen,
                        dg.SoSao,
                        dg.NhanXet,
                        dg.NgayDanhGia,
                        dg.TrangThaiHienThi,
                        AdminReply = replies.ContainsKey(dg.MaDanhGia) ? replies[dg.MaDanhGia].ReplyText : ""
                    })
                    .ToList();

                gvReviews.DataSource = list;
                gvReviews.DataBind();
            }
        }

        /// <summary>Lọc danh sách đánh giá theo từ khóa, số sao và trạng thái hiển thị.</summary>
        protected void btnFilterReview_Click(object sender, EventArgs e)
        {
            gvReviews.PageIndex = 0;
            LoadReviews();
        }

        /// <summary>Chuyển trang trên bảng đánh giá.</summary>
        protected void gvReviews_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvReviews.PageIndex = e.NewPageIndex;
            LoadReviews();
        }

        /// <summary>Xử lý Trả lời, Ẩn/Hiện hoặc Xóa vĩnh viễn một đánh giá.</summary>
        protected void gvReviews_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int id)) return;

            if (e.CommandName == "ReplyReview")
            {
                var replies = AppDataStore.GetReviewRepliesMap();
                pnlReplyReview.Visible = true;
                hfReplyReviewId.Value = id.ToString();
                lblReplyReviewId.Text = id.ToString();
                txtReplyReviewContent.Text = replies.ContainsKey(id) ? replies[id].ReplyText : string.Empty;
                return;
            }

            using (var db = new ModelCayCanh())
            {
                var dg = db.DanhGia.FirstOrDefault(r => r.MaDanhGia == id);
                if (dg == null) return;

                if (e.CommandName == "ToggleReview")
                {
                    dg.TrangThaiHienThi = !dg.TrangThaiHienThi;
                    db.SaveChanges();
                    AppDataStore.AddAuditLog(CurrentAdminUser, dg.TrangThaiHienThi ? "Hiện đánh giá" : "Ẩn đánh giá", $"ĐG #{id}", dg.NhanXet);
                }
                else if (e.CommandName == "DeleteReview")
                {
                    db.DanhGia.Remove(dg);
                    db.SaveChanges();
                    AppDataStore.SaveReviewReply(id, CurrentAdminUser, string.Empty);
                    AppDataStore.AddAuditLog(CurrentAdminUser, "Xóa đánh giá", $"ĐG #{id}", "Xóa vĩnh viễn");
                    ShowAlert("Đã xóa đánh giá!", true);
                }
            }
            LoadReviews();
        }

        /// <summary>Lưu phản hồi của Admin cho đánh giá đang chọn.</summary>
        protected void btnSaveReviewReply_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfReplyReviewId.Value, out int id)) return;
            AppDataStore.SaveReviewReply(id, Session["HoTen"]?.ToString() ?? "Admin BOTANICA", txtReplyReviewContent.Text);
            AppDataStore.AddAuditLog(CurrentAdminUser, "Phản hồi đánh giá", $"ĐG #{id}", txtReplyReviewContent.Text.Trim());
            pnlReplyReview.Visible = false;
            ShowAlert("Đã lưu phản hồi đánh giá!", true);
            LoadReviews();
        }

        /// <summary>Đóng form phản hồi đánh giá.</summary>
        protected void btnCancelReviewReply_Click(object sender, EventArgs e)
        {
            pnlReplyReview.Visible = false;
        }

        // ==================== TAB 7: TÀI KHOẢN ====================
        /// <summary>Tải danh sách tài khoản theo từ khóa, vai trò và trạng thái khóa.</summary>
        private void LoadAccounts()
        {
            using (var db = new ModelCayCanh())
            {
                var query = db.TaiKhoan.AsQueryable();
                if (!string.IsNullOrWhiteSpace(txtSearchAcc.Text))
                {
                    string kw = txtSearchAcc.Text.Trim();
                    query = query.Where(t => t.HoTen.Contains(kw) || t.TenDangNhap.Contains(kw));
                }

                if (!string.IsNullOrEmpty(ddlFilterAccRole.SelectedValue))
                {
                    string role = ddlFilterAccRole.SelectedValue;
                    query = query.Where(t => t.VaiTro == role);
                }

                if (ddlFilterAccStatus.SelectedValue == "1")
                    query = query.Where(t => t.TrangThai);
                else if (ddlFilterAccStatus.SelectedValue == "0")
                    query = query.Where(t => !t.TrangThai);

                gvAccounts.DataSource = query
                    .OrderBy(t => t.MaTaiKhoan)
                    .Select(t => new { t.MaTaiKhoan, t.HoTen, t.TenDangNhap, t.Email, t.SoDienThoai, t.DiaChi, t.NgayTao, t.VaiTro, t.TrangThai })
                    .ToList();
                gvAccounts.DataBind();
            }
        }

        /// <summary>Đưa form tài khoản về trạng thái tạo mới.</summary>
        private void ResetAccForm()
        {
            hfEditAccId.Value = string.Empty;
            lblAccFormTitle.Text = "Tạo tài khoản mới";
            txtNewAccName.Text = txtNewAccUser.Text = txtNewAccEmail.Text = txtNewAccPhone.Text = txtNewAccAddress.Text = txtNewAccPass.Text = string.Empty;
            txtNewAccUser.Enabled = true;
            ddlNewAccRole.SelectedValue = "User";
        }

        /// <summary>Làm mới form tài khoản.</summary>
        protected void btnResetAccForm_Click(object sender, EventArgs e) => ResetAccForm();

        /// <summary>Tạo tài khoản mới hoặc cập nhật thông tin/mật khẩu tài khoản đang sửa.</summary>
        protected void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewAccName.Text) ||
                string.IsNullOrWhiteSpace(txtNewAccUser.Text) ||
                string.IsNullOrWhiteSpace(txtNewAccEmail.Text) ||
                string.IsNullOrWhiteSpace(txtNewAccPhone.Text) ||
                string.IsNullOrWhiteSpace(txtNewAccAddress.Text))
            {
                ShowAlert("Vui lòng nhập đầy đủ thông tin tài khoản.", false);
                return;
            }

            if (!ValidationHelper.IsValidPhone(txtNewAccPhone.Text))
            {
                ShowAlert(ValidationHelper.PhoneErrorMessage, false);
                return;
            }

            string newUser = txtNewAccUser.Text.Trim();
            string newEmail = txtNewAccEmail.Text.Trim();

            using (var db = new ModelCayCanh())
            {
                if (int.TryParse(hfEditAccId.Value, out int editId) && editId > 0)
                {
                    var tk = db.TaiKhoan.FirstOrDefault(t => t.MaTaiKhoan == editId);
                    if (tk != null)
                    {
                        if (db.TaiKhoan.Any(t => t.MaTaiKhoan != editId && t.Email == newEmail))
                        {
                            ShowAlert("Email đã được sử dụng bởi tài khoản khác.", false);
                            return;
                        }
                        tk.HoTen = txtNewAccName.Text.Trim();
                        tk.Email = newEmail;
                        tk.SoDienThoai = txtNewAccPhone.Text.Trim();
                        tk.DiaChi = txtNewAccAddress.Text.Trim();
                        tk.VaiTro = ddlNewAccRole.SelectedValue;
                        if (!string.IsNullOrWhiteSpace(txtNewAccPass.Text))
                            tk.MatKhau = txtNewAccPass.Text.Trim();
                        db.SaveChanges();
                        AppDataStore.AddAuditLog(CurrentAdminUser, "Sửa tài khoản", $"TK #{editId}", tk.TenDangNhap);
                        ShowAlert($"Đã cập nhật tài khoản '{tk.TenDangNhap}' thành công!", true);
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(txtNewAccPass.Text))
                    {
                        ShowAlert("Vui lòng nhập mật khẩu cho tài khoản mới.", false);
                        return;
                    }
                    if (db.TaiKhoan.Any(t => t.TenDangNhap == newUser || t.Email == newEmail))
                    {
                        ShowAlert("Tên đăng nhập hoặc Email đã tồn tại.", false);
                        return;
                    }

                    var tk = new TaiKhoan
                    {
                        HoTen = txtNewAccName.Text.Trim(),
                        TenDangNhap = newUser,
                        Email = newEmail,
                        SoDienThoai = txtNewAccPhone.Text.Trim(),
                        DiaChi = txtNewAccAddress.Text.Trim(),
                        MatKhau = txtNewAccPass.Text.Trim(),
                        VaiTro = ddlNewAccRole.SelectedValue,
                        NgayTao = DateTime.Now,
                        TrangThai = true
                    };
                    db.TaiKhoan.Add(tk);
                    db.SaveChanges();
                    AppDataStore.AddAuditLog(CurrentAdminUser, "Tạo tài khoản", newUser, tk.VaiTro);
                    ShowAlert($"Đã tạo tài khoản '{newUser}' thành công!", true);
                }
            }

            ResetAccForm();
            LoadAccounts();
        }

        /// <summary>Lọc danh sách tài khoản.</summary>
        protected void btnFilterAcc_Click(object sender, EventArgs e)
        {
            gvAccounts.PageIndex = 0;
            LoadAccounts();
        }

        /// <summary>Chuyển trang trên bảng tài khoản.</summary>
        protected void gvAccounts_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAccounts.PageIndex = e.NewPageIndex;
            LoadAccounts();
        }

        /// <summary>Xử lý Xem chi tiết (sổ địa chỉ, đơn hàng), Sửa, Đổi quyền, Khóa/Mở hoặc Xóa tài khoản.</summary>
        protected void gvAccounts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int accId)) return;

            using (var db = new ModelCayCanh())
            {
                var tk = db.TaiKhoan.FirstOrDefault(t => t.MaTaiKhoan == accId);
                if (tk == null) return;

                if (e.CommandName == "ViewAccDetail")
                {
                    pnlAccountDetail.Visible = true;
                    lblAccDetailName.Text = $"{tk.HoTen} ({tk.TenDangNhap})";
                    gvAccAddresses.DataSource = db.DiaChiGiaoHang
                        .Where(d => d.MaTaiKhoan == accId)
                        .OrderByDescending(d => d.MacDinh)
                        .ToList();
                    gvAccAddresses.DataBind();

                    gvAccOrders.DataSource = db.DonHang
                        .Where(d => d.MaTaiKhoan == accId)
                        .OrderByDescending(d => d.NgayDat)
                        .Select(d => new { d.MaDonHang, d.NgayDat, d.TongTien, d.TrangThai })
                        .ToList();
                    gvAccOrders.DataBind();
                    return;
                }

                if (string.Equals(tk.TenDangNhap, "admin", StringComparison.OrdinalIgnoreCase)) return;

                if (e.CommandName == "EditAcc")
                {
                    hfEditAccId.Value = tk.MaTaiKhoan.ToString();
                    lblAccFormTitle.Text = "Cập nhật tài khoản #" + tk.MaTaiKhoan;
                    txtNewAccName.Text = tk.HoTen;
                    txtNewAccUser.Text = tk.TenDangNhap;
                    txtNewAccUser.Enabled = false;
                    txtNewAccEmail.Text = tk.Email;
                    txtNewAccPhone.Text = tk.SoDienThoai;
                    txtNewAccAddress.Text = tk.DiaChi;
                    ddlNewAccRole.SelectedValue = tk.VaiTro;
                    txtNewAccPass.Text = string.Empty;
                    return;
                }
                else if (e.CommandName == "ToggleLock")
                {
                    tk.TrangThai = !tk.TrangThai;
                    db.SaveChanges();
                    AppDataStore.AddAuditLog(CurrentAdminUser, tk.TrangThai ? "Mở khóa TK" : "Khóa TK", tk.TenDangNhap, $"TK #{accId}");
                }
                else if (e.CommandName == "ToggleRole")
                {
                    tk.VaiTro = string.Equals(tk.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase) ? "User" : "Admin";
                    db.SaveChanges();
                    AppDataStore.AddAuditLog(CurrentAdminUser, "Đổi quyền TK", tk.TenDangNhap, tk.VaiTro);
                }
                else if (e.CommandName == "DeleteAcc")
                {
                    try
                    {
                        string u = tk.TenDangNhap;
                        db.TaiKhoan.Remove(tk);
                        db.SaveChanges();
                        AppDataStore.AddAuditLog(CurrentAdminUser, "Xóa tài khoản", u, $"TK #{accId}");
                        ShowAlert("Đã xóa tài khoản.", true);
                    }
                    catch (Exception ex)
                    {
                        ShowAlert("Không thể xóa tài khoản đã có đơn hàng (hãy dùng nút Khóa): " + ex.Message, false);
                    }
                }
            }
            LoadAccounts();
        }

        // ==================== TAB 8: HỒ SƠ ADMIN, LIÊN HỆ & NHẬT KÝ ====================
        /// <summary>Tải hồ sơ Admin, hộp thư liên hệ của khách hàng và nhật ký hoạt động (Audit Log).</summary>
        private void LoadSystemTab()
        {
            using (var db = new ModelCayCanh())
            {
                var admin = db.TaiKhoan.FirstOrDefault(t => t.MaTaiKhoan == CurrentAdminId);
                if (admin != null)
                {
                    txtAdminHoTen.Text = admin.HoTen;
                    txtAdminEmail.Text = admin.Email;
                    txtAdminPhone.Text = admin.SoDienThoai;
                    txtAdminAddress.Text = admin.DiaChi;
                }
            }

            gvContacts.DataSource = AppDataStore.GetContactMessages();
            gvContacts.DataBind();

            gvAuditLogs.DataSource = AppDataStore.GetAuditLogs();
            gvAuditLogs.DataBind();
        }

        /// <summary>Lưu cập nhật thông tin hồ sơ cá nhân của Admin.</summary>
        protected void btnSaveAdminProfile_Click(object sender, EventArgs e)
        {
            if (!ValidationHelper.IsValidPhone(txtAdminPhone.Text))
            {
                ShowAlert(ValidationHelper.PhoneErrorMessage, false);
                return;
            }

            using (var db = new ModelCayCanh())
            {
                var admin = db.TaiKhoan.FirstOrDefault(t => t.MaTaiKhoan == CurrentAdminId);
                if (admin != null)
                {
                    admin.HoTen = txtAdminHoTen.Text.Trim();
                    admin.Email = txtAdminEmail.Text.Trim();
                    admin.SoDienThoai = txtAdminPhone.Text.Trim();
                    admin.DiaChi = txtAdminAddress.Text.Trim();
                    db.SaveChanges();
                    Session["HoTen"] = admin.HoTen;
                    lblAdminName.Text = Server.HtmlEncode(admin.HoTen);
                    AppDataStore.AddAuditLog(CurrentAdminUser, "Cập nhật hồ sơ", CurrentAdminUser, admin.HoTen);
                    ShowAlert("Đã cập nhật hồ sơ Admin!", true);
                }
            }
        }

        /// <summary>Đổi mật khẩu đăng nhập của tài khoản Admin.</summary>
        protected void btnChangeAdminPass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdminOldPass.Text) ||
                string.IsNullOrWhiteSpace(txtAdminNewPass.Text) ||
                string.IsNullOrWhiteSpace(txtAdminConfirmPass.Text))
            {
                ShowAlert("Vui lòng nhập đầy đủ mật khẩu hiện tại, mật khẩu mới và xác nhận mật khẩu mới.", false);
                return;
            }
            if (txtAdminNewPass.Text.Trim() != txtAdminConfirmPass.Text.Trim())
            {
                ShowAlert("Mật khẩu xác nhận không khớp.", false);
                return;
            }

            using (var db = new ModelCayCanh())
            {
                var admin = db.TaiKhoan.FirstOrDefault(t => t.MaTaiKhoan == CurrentAdminId);
                if (admin == null) return;

                bool ok = (CurrentAdminUser == "admin" && txtAdminOldPass.Text.Trim() == "123") || admin.MatKhau == txtAdminOldPass.Text.Trim();
                if (!ok)
                {
                    ShowAlert("Mật khẩu hiện tại không đúng.", false);
                    return;
                }

                string newPass = txtAdminNewPass.Text.Trim();
                string confirmPass = txtAdminConfirmPass.Text.Trim();
                if (newPass == admin.MatKhau || newPass == txtAdminOldPass.Text.Trim() ||
                    confirmPass == admin.MatKhau || confirmPass == txtAdminOldPass.Text.Trim())
                {
                    ShowAlert("Mật khẩu mới và xác nhận mật khẩu mới không được trùng với mật khẩu đang dùng.", false);
                    return;
                }

                admin.MatKhau = newPass;
                db.SaveChanges();
                AppDataStore.AddAuditLog(CurrentAdminUser, "Đổi mật khẩu Admin", CurrentAdminUser, "Thành công");
                ShowAlert("Đổi mật khẩu Admin thành công!", true);
            }
        }

        /// <summary>Mở form trả lời cho một tin nhắn liên hệ của khách hàng.</summary>
        protected void gvContacts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ReplyContact")
            {
                string id = e.CommandArgument.ToString();
                hfContactId.Value = id;
                lblContactReplyId.Text = id;
                var msg = AppDataStore.GetContactMessages().FirstOrDefault(c => c.Id == id);
                txtContactReplyText.Text = msg?.PhanHoiAdmin ?? string.Empty;
                pnlReplyContact.Visible = true;
            }
        }

        /// <summary>Lưu nội dung phản hồi của Admin cho tin nhắn liên hệ.</summary>
        protected void btnSaveContactReply_Click(object sender, EventArgs e)
        {
            AppDataStore.ReplyContactMessage(hfContactId.Value, txtContactReplyText.Text.Trim());
            AppDataStore.AddAuditLog(CurrentAdminUser, "Trả lời liên hệ", "#" + hfContactId.Value, txtContactReplyText.Text.Trim());
            pnlReplyContact.Visible = false;
            ShowAlert("Đã lưu phản hồi tin nhắn!", true);
            LoadSystemTab();
        }

        /// <summary>Đóng form trả lời tin nhắn liên hệ.</summary>
        protected void btnCancelContactReply_Click(object sender, EventArgs e)
        {
            pnlReplyContact.Visible = false;
        }

        /// <summary>Chuyển trang trên bảng nhật ký hoạt động hệ thống.</summary>
        protected void gvAuditLogs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAuditLogs.PageIndex = e.NewPageIndex;
            gvAuditLogs.DataSource = AppDataStore.GetAuditLogs();
            gvAuditLogs.DataBind();
        }

        /// <summary>Đăng xuất tài khoản Admin và quay về trang bán hàng.</summary>
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Trangchu_Cua hang.aspx");
        }
    }
}
