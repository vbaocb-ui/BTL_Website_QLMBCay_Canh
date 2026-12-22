using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BOTANICA_Web.Model;

namespace BOTANICA_Web.Helpers
{
    public static class CartHelper
    {
        /// <summary>Lấy danh sách giỏ hàng tạm lưu trong Session (dành cho khách chưa đăng nhập).</summary>
        public static List<CartItem> GetSessionCart()
        {
            var session = HttpContext.Current.Session;
            if (session["Cart"] == null)
                session["Cart"] = new List<CartItem>();
            return (List<CartItem>)session["Cart"];
        }

        /// <summary>Ghi đè danh sách giỏ hàng tạm vào Session.</summary>
        public static void SetSessionCart(List<CartItem> cart)
        {
            HttpContext.Current.Session["Cart"] = cart ?? new List<CartItem>();
        }

        /// <summary>Lấy giỏ hàng hiện tại (từ SQL nếu đã đăng nhập, hoặc từ Session nếu chưa đăng nhập).</summary>
        public static List<CartItem> GetCurrentCart()
        {
            var session = HttpContext.Current.Session;
            if (session["MaTaiKhoan"] == null)
                return GetSessionCart();

            int maTk = Convert.ToInt32(session["MaTaiKhoan"]);
            using (var db = new ModelCayCanh())
            {
                var gh = db.GioHang.FirstOrDefault(g => g.MaTaiKhoan == maTk);
                if (gh == null) return new List<CartItem>();

                return db.ChiTietGioHang
                    .Where(ct => ct.MaGioHang == gh.MaGioHang)
                    .Select(ct => new CartItem
                    {
                        MaSanPham = ct.MaSanPham,
                        TenSanPham = ct.SanPham.TenSanPham,
                        GiaBan = ct.SanPham.GiaBan,
                        SoLuong = ct.SoLuong
                    })
                    .ToList();
            }
        }

        /// <summary>Đếm tổng số lượng sản phẩm đang có trong giỏ hàng.</summary>
        public static int GetCartCount()
        {
            return GetCurrentCart().Sum(x => x.SoLuong);
        }

        /// <summary>Thêm mới hoặc tăng/giảm số lượng một sản phẩm trong giỏ hàng (kiểm tra tồn kho).</summary>
        public static void AddOrUpdateCartItem(int productId, int delta)
        {
            var session = HttpContext.Current.Session;
            using (var db = new ModelCayCanh())
            {
                var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == productId && p.TrangThai);
                if (sp == null) return;

                if (session["MaTaiKhoan"] == null)
                {
                    var cart = GetSessionCart();
                    var existing = cart.FirstOrDefault(x => x.MaSanPham == productId);
                    if (existing != null)
                    {
                        int nextQty = existing.SoLuong + delta;
                        if (nextQty <= 0) cart.Remove(existing);
                        else if (nextQty <= sp.SoLuong) existing.SoLuong = nextQty;
                    }
                    else if (delta > 0 && sp.SoLuong > 0)
                    {
                        cart.Add(new CartItem
                        {
                            MaSanPham = sp.MaSanPham,
                            TenSanPham = sp.TenSanPham,
                            GiaBan = sp.GiaBan,
                            SoLuong = Math.Min(delta, sp.SoLuong)
                        });
                    }
                    SetSessionCart(cart);
                }
                else
                {
                    int maTk = Convert.ToInt32(session["MaTaiKhoan"]);
                    var gh = db.GioHang.FirstOrDefault(g => g.MaTaiKhoan == maTk);
                    if (gh == null)
                    {
                        gh = new GioHang { MaTaiKhoan = maTk, NgayCapNhat = DateTime.Now };
                        db.GioHang.Add(gh);
                        db.SaveChanges();
                    }

                    var ct = db.ChiTietGioHang.FirstOrDefault(c => c.MaGioHang == gh.MaGioHang && c.MaSanPham == productId);
                    if (ct != null)
                    {
                        int nextQty = ct.SoLuong + delta;
                        if (nextQty <= 0) db.ChiTietGioHang.Remove(ct);
                        else if (nextQty <= sp.SoLuong) ct.SoLuong = nextQty;
                    }
                    else if (delta > 0 && sp.SoLuong > 0)
                    {
                        db.ChiTietGioHang.Add(new ChiTietGioHang
                        {
                            MaGioHang = gh.MaGioHang,
                            MaSanPham = productId,
                            SoLuong = Math.Min(delta, sp.SoLuong),
                            NgayThem = DateTime.Now
                        });
                    }
                    gh.NgayCapNhat = DateTime.Now;
                    db.SaveChanges();
                }
            }
        }

        /// <summary>Xóa hẳn một sản phẩm khỏi giỏ hàng hiện tại.</summary>
        public static void RemoveCartItem(int productId)
        {
            var session = HttpContext.Current.Session;
            if (session["MaTaiKhoan"] == null)
            {
                var cart = GetSessionCart();
                cart.RemoveAll(x => x.MaSanPham == productId);
                SetSessionCart(cart);
            }
            else
            {
                int maTk = Convert.ToInt32(session["MaTaiKhoan"]);
                using (var db = new ModelCayCanh())
                {
                    var gh = db.GioHang.FirstOrDefault(g => g.MaTaiKhoan == maTk);
                    if (gh != null)
                    {
                        var ct = db.ChiTietGioHang.FirstOrDefault(c => c.MaGioHang == gh.MaGioHang && c.MaSanPham == productId);
                        if (ct != null)
                        {
                            db.ChiTietGioHang.Remove(ct);
                            db.SaveChanges();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gộp giỏ hàng tạm (Session) vào giỏ hàng SQL Server sau khi khách đăng nhập.
        /// </summary>
        public static void MergeSessionCartToDatabase(int maTaiKhoan)
        {
            var sessionCart = GetSessionCart();
            if (sessionCart == null || !sessionCart.Any()) return;

            using (var db = new ModelCayCanh())
            {
                var gh = db.GioHang.FirstOrDefault(g => g.MaTaiKhoan == maTaiKhoan);
                if (gh == null)
                {
                    gh = new GioHang { MaTaiKhoan = maTaiKhoan, NgayCapNhat = DateTime.Now };
                    db.GioHang.Add(gh);
                    db.SaveChanges();
                }

                foreach (var item in sessionCart)
                {
                    var sp = db.SanPham.FirstOrDefault(p => p.MaSanPham == item.MaSanPham && p.TrangThai);
                    if (sp == null || sp.SoLuong <= 0) continue;

                    var ct = db.ChiTietGioHang.FirstOrDefault(c => c.MaGioHang == gh.MaGioHang && c.MaSanPham == item.MaSanPham);
                    if (ct != null)
                    {
                        ct.SoLuong = Math.Min(sp.SoLuong, ct.SoLuong + item.SoLuong);
                    }
                    else
                    {
                        db.ChiTietGioHang.Add(new ChiTietGioHang
                        {
                            MaGioHang = gh.MaGioHang,
                            MaSanPham = item.MaSanPham,
                            SoLuong = Math.Min(sp.SoLuong, item.SoLuong),
                            NgayThem = DateTime.Now
                        });
                    }
                }

                gh.NgayCapNhat = DateTime.Now;
                db.SaveChanges();
            }

            SetSessionCart(new List<CartItem>());
        }

        /// <summary>
        /// Tính phí vận chuyển: Miễn phí cho đơn từ 500.000đ, nội thành/mặc định 30.000đ.
        /// </summary>
        public static decimal CalculateShippingFee(decimal subTotal, string address = "")
        {
            if (subTotal <= 0) return 0;
            if (subTotal >= 500000m) return 0;
            if (!string.IsNullOrWhiteSpace(address) &&
                (address.IndexOf("HCM", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 address.IndexOf("Hồ Chí Minh", StringComparison.OrdinalIgnoreCase) >= 0))
                return 25000m;
            return 30000m;
        }
    }
}
