using System;
using BOTANICA_Web.Helpers;

namespace BOTANICA_Web
{
    public partial class Blog : System.Web.UI.Page
    {
        /// <summary>Tải danh sách bài viết cẩm nang và cập nhật số lượng giỏ hàng khi mở trang.</summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["HoTen"] != null)
                    txtName.Text = Session["HoTen"].ToString();
                rptBlogPosts.DataSource = AppDataStore.GetBlogPosts();
                rptBlogPosts.DataBind();
            }
            lblCartCount.Text = CartHelper.GetCartCount().ToString();
        }

        /// <summary>Lưu tin nhắn liên hệ/hỗ trợ từ khách hàng vào hệ thống.</summary>
        protected void btnSendContact_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtSubject.Text) ||
                string.IsNullOrWhiteSpace(txtContent.Text))
            {
                pnlContactMsg.Visible = true;
                pnlContactMsg.CssClass = "alert alert-danger py-2 small";
                lblContactMsg.Text = "Vui lòng nhập đầy đủ Họ tên, SĐT, Chủ đề và Nội dung.";
                return;
            }

            if (!ValidationHelper.IsValidPhone(txtPhone.Text))
            {
                pnlContactMsg.Visible = true;
                pnlContactMsg.CssClass = "alert alert-danger py-2 small";
                lblContactMsg.Text = ValidationHelper.PhoneErrorMessage;
                return;
            }

            AppDataStore.AddContactMessage(new ContactMessageEntry
            {
                HoTen = txtName.Text.Trim(),
                SoDienThoai = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                TieuDe = txtSubject.Text.Trim(),
                NoiDung = txtContent.Text.Trim()
            });

            txtSubject.Text = txtContent.Text = string.Empty;
            pnlContactMsg.Visible = true;
            pnlContactMsg.CssClass = "alert alert-success py-2 small";
            lblContactMsg.Text = "Cảm ơn bạn đã liên hệ! Admin sẽ xem và phản hồi trong thời gian sớm nhất.";
        }
    }
}
