using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;

namespace BOTANICA_Web.Helpers
{
    public class AuditLogEntry
    {
        public string Id { get; set; }
        public DateTime Time { get; set; }
        public string AdminUser { get; set; }
        public string Action { get; set; }
        public string Target { get; set; }
        public string Detail { get; set; }
    }

    public class ReviewReplyEntry
    {
        public int MaDanhGia { get; set; }
        public string AdminName { get; set; }
        public string ReplyText { get; set; }
        public DateTime ReplyDate { get; set; }
    }

    public class WishlistEntry
    {
        public int MaTaiKhoan { get; set; }
        public int MaSanPham { get; set; }
        public DateTime AddedDate { get; set; }
    }

    public class ContactMessageEntry
    {
        public string Id { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public int? MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public DateTime NgayGui { get; set; }
        public bool DaXuLy { get; set; }
        public string PhanHoiAdmin { get; set; }
    }

    public class BlogPostEntry
    {
        public int Id { get; set; }
        public string TieuDe { get; set; }
        public string TomTat { get; set; }
        public string NoiDung { get; set; }
        public string HinhAnh { get; set; }
        public string ChuDe { get; set; }
        public DateTime NgayDang { get; set; }
    }

    public static class AppDataStore
    {
        private static readonly object _lock = new object();
        private static readonly JavaScriptSerializer _json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

        /// <summary>Lấy đường dẫn vật lý của file JSON trong thư mục App_Data.</summary>
        private static string GetFilePath(string fileName)
        {
            string dir = HttpContext.Current.Server.MapPath("~/App_Data/");
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            return Path.Combine(dir, fileName);
        }

        /// <summary>Đọc danh sách dữ liệu từ file JSON trong App_Data.</summary>
        private static List<T> LoadList<T>(string fileName)
        {
            lock (_lock)
            {
                string path = GetFilePath(fileName);
                if (!File.Exists(path)) return new List<T>();
                try
                {
                    string raw = File.ReadAllText(path);
                    if (string.IsNullOrWhiteSpace(raw)) return new List<T>();
                    return _json.Deserialize<List<T>>(raw) ?? new List<T>();
                }
                catch
                {
                    return new List<T>();
                }
            }
        }

        /// <summary>Lưu danh sách dữ liệu xuống file JSON trong App_Data.</summary>
        private static void SaveList<T>(string fileName, List<T> data)
        {
            lock (_lock)
            {
                string path = GetFilePath(fileName);
                File.WriteAllText(path, _json.Serialize(data));
            }
        }

        // 1. Audit Log
        /// <summary>Ghi một dòng nhật ký hoạt động của Admin (Audit Log).</summary>
        public static void AddAuditLog(string adminUser, string action, string target, string detail)
        {
            var list = LoadList<AuditLogEntry>("audit_logs.json");
            list.Insert(0, new AuditLogEntry
            {
                Id = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
                Time = DateTime.Now,
                AdminUser = string.IsNullOrWhiteSpace(adminUser) ? "admin" : adminUser,
                Action = action,
                Target = target,
                Detail = detail
            });
            if (list.Count > 300) list = list.Take(300).ToList();
            SaveList("audit_logs.json", list);
        }

        /// <summary>Lấy danh sách nhật ký hoạt động hệ thống.</summary>
        public static List<AuditLogEntry> GetAuditLogs() => LoadList<AuditLogEntry>("audit_logs.json");

        // 2. Review Replies
        /// <summary>Lấy từ điển phản hồi của Admin theo mã đánh giá (MaDanhGia).</summary>
        public static Dictionary<int, ReviewReplyEntry> GetReviewRepliesMap()
        {
            var list = LoadList<ReviewReplyEntry>("review_replies.json");
            return list.GroupBy(x => x.MaDanhGia).ToDictionary(g => g.Key, g => g.First());
        }

        /// <summary>Lưu hoặc xóa phản hồi của Admin cho một đánh giá sản phẩm.</summary>
        public static void SaveReviewReply(int maDanhGia, string adminName, string replyText)
        {
            var list = LoadList<ReviewReplyEntry>("review_replies.json");
            list.RemoveAll(x => x.MaDanhGia == maDanhGia);
            if (!string.IsNullOrWhiteSpace(replyText))
            {
                list.Add(new ReviewReplyEntry
                {
                    MaDanhGia = maDanhGia,
                    AdminName = adminName,
                    ReplyText = replyText.Trim(),
                    ReplyDate = DateTime.Now
                });
            }
            SaveList("review_replies.json", list);
        }

        // 3. Wishlist
        /// <summary>Lấy danh sách mã sản phẩm yêu thích của một tài khoản.</summary>
        public static List<int> GetWishlistProductIds(int maTaiKhoan)
        {
            if (maTaiKhoan <= 0) return new List<int>();
            return LoadList<WishlistEntry>("wishlist.json")
                .Where(w => w.MaTaiKhoan == maTaiKhoan)
                .OrderByDescending(w => w.AddedDate)
                .Select(w => w.MaSanPham)
                .ToList();
        }

        /// <summary>Thêm hoặc bỏ sản phẩm khỏi danh sách yêu thích.</summary>
        public static bool ToggleWishlist(int maTaiKhoan, int maSanPham)
        {
            if (maTaiKhoan <= 0) return false;
            var list = LoadList<WishlistEntry>("wishlist.json");
            var existing = list.FirstOrDefault(w => w.MaTaiKhoan == maTaiKhoan && w.MaSanPham == maSanPham);
            if (existing != null)
            {
                list.Remove(existing);
                SaveList("wishlist.json", list);
                return false;
            }
            list.Add(new WishlistEntry
            {
                MaTaiKhoan = maTaiKhoan,
                MaSanPham = maSanPham,
                AddedDate = DateTime.Now
            });
            SaveList("wishlist.json", list);
            return true;
        }

        // 4. Contact & Product Q&A Messages
        /// <summary>Lấy danh sách tin nhắn liên hệ của khách hàng (mới nhất lên đầu).</summary>
        public static List<ContactMessageEntry> GetContactMessages() =>
            LoadList<ContactMessageEntry>("contacts.json").OrderByDescending(c => c.NgayGui).ToList();

        /// <summary>Thêm tin nhắn liên hệ mới từ khách hàng.</summary>
        public static void AddContactMessage(ContactMessageEntry msg)
        {
            var list = LoadList<ContactMessageEntry>("contacts.json");
            msg.Id = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            msg.NgayGui = DateTime.Now;
            list.Insert(0, msg);
            SaveList("contacts.json", list);
        }

        /// <summary>Lưu phản hồi của Admin cho một tin nhắn liên hệ.</summary>
        public static void ReplyContactMessage(string id, string replyText)
        {
            var list = LoadList<ContactMessageEntry>("contacts.json");
            var item = list.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                item.PhanHoiAdmin = replyText;
                item.DaXuLy = true;
                SaveList("contacts.json", list);
            }
        }

        // 5. Blog / Care Guides
        /// <summary>Lấy danh sách bài viết cẩm nang chăm sóc cây (tự tạo dữ liệu mẫu nếu chưa có).</summary>
        public static List<BlogPostEntry> GetBlogPosts()
        {
            var list = LoadList<BlogPostEntry>("blog_posts.json");
            if (!list.Any())
            {
                list = new List<BlogPostEntry>
                {
                    new BlogPostEntry
                    {
                        Id = 1,
                        ChuDe = "Cẩm nang tưới nước",
                        TieuDe = "Quy tắc tưới nước chuẩn cho cây cảnh văn phòng tránh úng rễ",
                        TomTat = "Hơn 70% cây cảnh trong nhà chết do thừa nước. Hãy kiểm tra độ ẩm đất bằng ngón tay sâu 2–3cm trước khi tưới.",
                        NoiDung = "Cây cảnh nội thất như Kim Ngân, Kim Tiền, Trầu Bà không cần tưới mỗi ngày. Trước khi tưới, hãy kiểm tra lớp đất mặt sâu 2–3cm: nếu còn ẩm thì chưa tưới. Khi tưới nên tưới chậm cho nước thấm đều và đổ bỏ nước đọng ở đĩa lót sau 15 phút để tránh thối rễ.",
                        HinhAnh = "images/kim-ngan.jpg",
                        NgayDang = DateTime.Now.AddDays(-10)
                    },
                    new BlogPostEntry
                    {
                        Id = 2,
                        ChuDe = "Ánh sáng & Vị trí",
                        TieuDe = "Cách chọn cây lọc không khí phù hợp từng góc phòng",
                        TomTat = "Lưỡi Hổ hợp phòng ngủ vì nhả oxy ban đêm; Monstera và Bàng Singapore hợp phòng khách nhiều sáng tán xạ.",
                        NoiDung = "Mỗi loại cây có nhu cầu ánh sáng khác nhau. Lưỡi Hổ và Kim Tiền chịu bóng tốt, phù hợp bàn làm việc và phòng ngủ. Monstera và Bàng Singapore cần ánh sáng gián tiếp gần cửa sổ có rèm che để lá luôn xanh bóng và không bị cháy nắng.",
                        HinhAnh = "images/monstera.jpg",
                        NgayDang = DateTime.Now.AddDays(-6)
                    },
                    new BlogPostEntry
                    {
                        Id = 3,
                        ChuDe = "Đất trồng & Dinh dưỡng",
                        TieuDe = "Khi nào cần thay chậu và trộn giá thể thoáng khí cho cây?",
                        TomTat = "Sau 6–12 tháng, đất trồng thường bị nén chặt. Bổ sung đá Perlite, Pumice và phân hữu cơ tan chậm giúp rễ hô hấp tốt.",
                        NoiDung = "Dấu hiệu cây cần thay chậu gồm rễ mọc trồi lên mặt đất hoặc chui qua lỗ thoát nước, đất thoát nước chậm. Khi thay chậu, chọn chậu mới lớn hơn chậu cũ 3–5cm và sử dụng giá thể trộn Perlite, Pumice, vỏ thông để đảm bảo độ tơi xốp.",
                        HinhAnh = "images/dat-trong.jpg",
                        NgayDang = DateTime.Now.AddDays(-2)
                    }
                };
                SaveList("blog_posts.json", list);
            }
            return list.OrderByDescending(b => b.Id).ToList();
        }
    }
}
