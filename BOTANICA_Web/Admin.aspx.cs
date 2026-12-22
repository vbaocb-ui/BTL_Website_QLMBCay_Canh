using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;
using BOTANICA_Web.Model;

namespace BOTANICA_Web
{
    public partial class Admin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.Equals(Session["VaiTro"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("Login.aspx");
                return;
            }

            lblAdminName.Text = Server.HtmlEncode(Session["HoTen"]?.ToString() ?? Session["TenDangNhap"]?.ToString());

            if (!IsPostBack)
            {
                LoadCategoryDropdowns();
                SetActiveTab("Overview");
            }
        }

        private void ShowAlert(string message, bool isSuccess)
        {
            pnlAdminAlert.Visible = true;
            pnlAdminAlert.CssClass = isSuccess
                ? "alert alert-success py-2 small"
                : "alert alert-danger py-2 small";
            lblAdminAlert.Text = message;
        }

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

        protected void SwitchTab_Click(object sender, EventArgs e)
        {
            pnlAdminAlert.Visible = false;
            var btn = (LinkButton)sender;
            SetActiveTab(btn.CommandArgument);
        }

        private void SetActiveTab(string tabName)
        {
            pnlTabOverview.Visible = tabName == "Overview";
            pnlTabProducts.Visible = tabName == "Products";
            pnlTabCategories.Visible = tabName == "Categories";
            pnlTabOrders.Visible = tabName == "Orders";
            pnlTabPromos.Visible = tabName == "Promos";
            pnlTabReviews.Visible = tabName == "Reviews";
            pnlTabAccounts.Visible = tabName == "Accounts";

            tabOverview.CssClass = tabName == "Overview" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabProducts.CssClass = tabName == "Products" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabCategories.CssClass = tabName == "Categories" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabOrders.CssClass = tabName == "Orders" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabPromos.CssClass = tabName == "Promos" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabReviews.CssClass = tabName == "Reviews" ? "nav-link active bg-success text-white" : "nav-link text-success";
            tabAccounts.CssClass = tabName == "Accounts" ? "nav-link active bg-success text-white" : "nav-link text-success";

            switch (tabName)
            {
                case "Overview":
                    LoadOverview();
                    break;
                case "Products":
                    LoadCategoryDropdowns();
                    LoadProducts();
                    break;
                case "Categories":
                    LoadCategoriesGrid();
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
            }
        }

        // ==================== TAB 1: TỔNG QUAN & BIỂU ĐỒ ====================
        private void LoadOverview()
        {
            using (var db = new ModelCayCanh())
            {
                decimal rev = db.DonHang
                    .Where(d => d.TrangThai == "Đã hoàn thành")
                    .Sum(d => (decimal?)d.TongTien) ?? 0;
                lblRevenue.Text = string.Format("{0:N0}đ", rev);
                lblOrderCount.Text = db.DonHang.Count().ToString();
                lblProductCount.Text = db.SanPham.Count().ToString();
                lblAccountCount.Text = db.TaiKhoan.Count().ToString();

                if (ddlChartYear.Items.Count == 0)
                {
                    var years = db.DonHang
                        .Where(d => d.TrangThai == "Đã hoàn thành")
                        .Select(d => d.NgayDat.Year)
                        .Distinct()
                        .OrderByDescending(y => y)
                        .ToList();
                    ddlChartYear.Items.Add(new ListItem("Tất cả các năm", "0"));
                    foreach (var y in years)
                        ddlChartYear.Items.Add(new ListItem("Năm " + y, y.ToString()));
                }

                int.TryParse(ddlChartYear.SelectedValue, out int selectedYear);
                var ordersQuery = db.DonHang.Where(d => d.TrangThai == "Đã hoàn thành");
                if (selectedYear > 0)
                    ordersQuery = ordersQuery.Where(d => d.NgayDat.Year == selectedYear);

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
            }
        }

        protected void ddlChartYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOverview();
        }

        // ==================== TAB 2: SẢN PHẨM & UPLOAD ẢNH ====================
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

        private void LoadProducts()
        {
            using (var db = new ModelCayCanh())
            {
                var query = db.SanPham.AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtSearchSP.Text))
                {
                    string kw = txtSearchSP.Text.Trim();
                    query = query.Where(sp => sp.TenSanPham.Contains(kw));
                }

                if (int.TryParse(ddlFilterDM.SelectedValue, out int dmId) && dmId > 0)
                {
                    query = query.Where(sp => sp.MaDanhMuc == dmId);
                }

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

        private string UploadHinhAnh(string anhMacDinh) => UploadHinhAnh(fuAnhSP, anhMacDinh);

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

        protected void btnResetProduct_Click(object sender, EventArgs e) => ResetProductForm();

        protected void btnFilterSP_Click(object sender, EventArgs e)
        {
            gvProducts.PageIndex = 0;
            LoadProducts();
        }

        protected void gvProducts_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvProducts.PageIndex = e.NewPageIndex;
            LoadProducts();
        }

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
                    LoadProducts();
                }
                else if (e.CommandName == "DeleteSP")
                {
                    try
                    {
                        db.SanPham.Remove(sp);
                        db.SaveChanges();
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

        // ==================== TAB 3: DANH MỤC ====================
        private void LoadCategoriesGrid()
        {
            using (var db = new ModelCayCanh())
            {
                gvCategories.DataSource = db.DanhMuc.OrderBy(d => d.MaDanhMuc).ToList();
                gvCategories.DataBind();
            }
        }

        protected void btnSaveCategory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDM.Text))
            {
                ShowAlert("Vui lòng nhập tên danh mục.", false);
                return;
            }

            try
            {
                using (var db = new ModelCayCanh())
                {
                    if (int.TryParse(hfCatId.Value, out int catId) && catId > 0)
                    {
                        var dm = db.DanhMuc.FirstOrDefault(d => d.MaDanhMuc == catId);
                        if (dm != null)
                        {
                            string oldCatImg = string.IsNullOrEmpty(hfOldCatImage.Value) ? dm.HinhAnhDanhMuc : hfOldCatImage.Value;
                            dm.TenDanhMuc = txtTenDM.Text.Trim();
                            dm.MoTa = txtMoTaDM.Text.Trim();
                            dm.HinhAnhDanhMuc = UploadHinhAnh(fuAnhDM, oldCatImg);
                            dm.TrangThai = chkDMTrangThai.Checked;
                            db.SaveChanges();
                            ShowAlert("Cập nhật danh mục thành công!", true);
                        }
                    }
                    else
                    {
                        string catImg = UploadHinhAnh(fuAnhDM, "images/kim-ngan.jpg");
                        db.DanhMuc.Add(new DanhMuc
                        {
                            TenDanhMuc = txtTenDM.Text.Trim(),
                            MoTa = txtMoTaDM.Text.Trim(),
                            HinhAnhDanhMuc = catImg,
                            TrangThai = chkDMTrangThai.Checked
                        });
                        db.SaveChanges();
                        ShowAlert("Thêm danh mục thành công!", true);
                    }
                }

                hfCatId.Value = string.Empty;
                hfOldCatImage.Value = string.Empty;
                txtTenDM.Text = string.Empty;
                txtMoTaDM.Text = string.Empty;
                chkDMTrangThai.Checked = true;
                LoadCategoriesGrid();
            }
            catch (Exception ex)
            {
                ShowAlert("Lỗi lưu danh mục: " + ex.Message, false);
            }
        }

        protected void btnResetCategory_Click(object sender, EventArgs e)
        {
            hfCatId.Value = string.Empty;
            hfOldCatImage.Value = string.Empty;
            txtTenDM.Text = string.Empty;
            txtMoTaDM.Text = string.Empty;
            chkDMTrangThai.Checked = true;
        }

        protected void gvCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int id)) return;

            using (var db = new ModelCayCanh())
            {
                var dm = db.DanhMuc.FirstOrDefault(d => d.MaDanhMuc == id);
                if (dm == null) return;

                if (e.CommandName == "EditDM")
                {
                    hfCatId.Value = dm.MaDanhMuc.ToString();
                    hfOldCatImage.Value = dm.HinhAnhDanhMuc;
                    txtTenDM.Text = dm.TenDanhMuc;
                    txtMoTaDM.Text = dm.MoTa;
                    chkDMTrangThai.Checked = dm.TrangThai;
                }
                else if (e.CommandName == "DeleteDM")
                {
                    if (db.SanPham.Any(sp => sp.MaDanhMuc == id))
                    {
                        ShowAlert("Không thể xóa danh mục đang có sản phẩm.", false);
                        return;
                    }
                    db.DanhMuc.Remove(dm);
                    db.SaveChanges();
                    ShowAlert("Đã xóa danh mục!", true);
                    LoadCategoriesGrid();
                }
            }
        }

        // ==================== TAB 4: ĐƠN HÀNG & CHI TIẾT ====================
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

        protected void btnFilterOrder_Click(object sender, EventArgs e)
        {
            gvOrders.PageIndex = 0;
            LoadOrders();
        }

        protected void gvOrders_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvOrders.PageIndex = e.NewPageIndex;
            LoadOrders();
        }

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

                byte[] bom = Encoding.UTF8.GetPreamble();
                byte[] body = Encoding.UTF8.GetBytes(sb.ToString());
                byte[] result = bom.Concat(body).ToArray();

                Response.Clear();
                Response.ContentType = "text/csv; charset=utf-8";
                Response.AddHeader("Content-Disposition", $"attachment; filename=DonHang_{DateTime.Now:yyyyMMdd_HHmm}.csv");
                Response.BinaryWrite(result);
                Response.End();
            }
        }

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
                    case "CancelOrder": dh.TrangThai = "Đã hủy"; break;
                }

                db.SaveChanges();
                ShowAlert($"Đã cập nhật đơn hàng #{orderId} sang trạng thái '{dh.TrangThai}'.", true);
            }
            LoadOrders();
        }

        private void LoadOrderDetailPanel(ModelCayCanh db, DonHang dh)
        {
            pnlOrderDetail.Visible = true;
            lblDetailOrderId.Text = dh.MaDonHang.ToString();
            lblDetailReceiver.Text = $"{dh.TenNguoiNhan} ({dh.SoDienThoaiGiao})";
            lblDetailAddress.Text = dh.DiaChiGiao;
            lblDetailNote.Text = string.IsNullOrWhiteSpace(dh.GhiChu) ? "Không có" : dh.GhiChu;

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
                    ShowAlert($"Đã cập nhật thanh toán cho đơn hàng #{orderId}.", true);
                }
                LoadOrderDetailPanel(db, dh);
            }
        }

        // ==================== TAB 5: KHUYẾN MÃI ====================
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

        protected void btnFilterPromo_Click(object sender, EventArgs e)
        {
            LoadPromos();
        }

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
                        ShowAlert("Cập nhật mã khuyến mãi thành công!", true);
                    }
                }
                else
                {
                    db.KhuyenMai.Add(new KhuyenMai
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
                    });
                    db.SaveChanges();
                    ShowAlert("Thêm mã khuyến mãi thành công!", true);
                }
            }

            ResetPromoForm();
            LoadPromos();
        }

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

        protected void btnResetPromo_Click(object sender, EventArgs e) => ResetPromoForm();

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
                else if (e.CommandName == "DeleteKM")
                {
                    db.KhuyenMai.Remove(km);
                    db.SaveChanges();
                    ShowAlert("Đã xóa mã khuyến mãi!", true);
                    LoadPromos();
                }
            }
        }

        // ==================== TAB 6: ĐÁNH GIÁ ====================
        private void LoadReviews()
        {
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

                gvReviews.DataSource = query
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
                    .ToList();
                gvReviews.DataBind();
            }
        }

        protected void btnFilterReview_Click(object sender, EventArgs e)
        {
            gvReviews.PageIndex = 0;
            LoadReviews();
        }

        protected void gvReviews_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvReviews.PageIndex = e.NewPageIndex;
            LoadReviews();
        }

        protected void gvReviews_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleReview" && int.TryParse(e.CommandArgument.ToString(), out int id))
            {
                using (var db = new ModelCayCanh())
                {
                    var dg = db.DanhGia.FirstOrDefault(r => r.MaDanhGia == id);
                    if (dg != null)
                    {
                        dg.TrangThaiHienThi = !dg.TrangThaiHienThi;
                        db.SaveChanges();
                    }
                }
                LoadReviews();
            }
        }

        // ==================== TAB 7: TÀI KHOẢN ====================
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

                gvAccounts.DataSource = query
                    .OrderBy(t => t.MaTaiKhoan)
                    .Select(t => new { t.MaTaiKhoan, t.HoTen, t.TenDangNhap, t.Email, t.SoDienThoai, t.DiaChi, t.NgayTao, t.VaiTro, t.TrangThai })
                    .ToList();
                gvAccounts.DataBind();
            }
        }

        protected void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewAccName.Text) ||
                string.IsNullOrWhiteSpace(txtNewAccUser.Text) ||
                string.IsNullOrWhiteSpace(txtNewAccEmail.Text) ||
                string.IsNullOrWhiteSpace(txtNewAccPhone.Text) ||
                string.IsNullOrWhiteSpace(txtNewAccAddress.Text) ||
                string.IsNullOrWhiteSpace(txtNewAccPass.Text))
            {
                ShowAlert("Vui lòng nhập đầy đủ thông tin tài khoản mới.", false);
                return;
            }

            string newUser = txtNewAccUser.Text.Trim();
            string newEmail = txtNewAccEmail.Text.Trim();

            using (var db = new ModelCayCanh())
            {
                if (db.TaiKhoan.Any(t => t.TenDangNhap == newUser || t.Email == newEmail))
                {
                    ShowAlert("Tên đăng nhập hoặc Email đã tồn tại.", false);
                    return;
                }

                db.TaiKhoan.Add(new TaiKhoan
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
                });
                db.SaveChanges();
            }

            txtNewAccName.Text = txtNewAccUser.Text = txtNewAccEmail.Text = txtNewAccPhone.Text = txtNewAccAddress.Text = txtNewAccPass.Text = string.Empty;
            ShowAlert($"Đã tạo tài khoản '{newUser}' thành công!", true);
            LoadAccounts();
        }

        protected void btnFilterAcc_Click(object sender, EventArgs e)
        {
            gvAccounts.PageIndex = 0;
            LoadAccounts();
        }

        protected void gvAccounts_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAccounts.PageIndex = e.NewPageIndex;
            LoadAccounts();
        }

        protected void gvAccounts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int accId)) return;

            using (var db = new ModelCayCanh())
            {
                var tk = db.TaiKhoan.FirstOrDefault(t => t.MaTaiKhoan == accId && t.TenDangNhap != "admin");
                if (tk == null) return;

                if (e.CommandName == "ToggleLock")
                {
                    tk.TrangThai = !tk.TrangThai;
                    db.SaveChanges();
                }
                else if (e.CommandName == "ToggleRole")
                {
                    tk.VaiTro = string.Equals(tk.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase) ? "User" : "Admin";
                    db.SaveChanges();
                }
                else if (e.CommandName == "DeleteAcc")
                {
                    try
                    {
                        db.TaiKhoan.Remove(tk);
                        db.SaveChanges();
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

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Default.aspx");
        }
    }
}
