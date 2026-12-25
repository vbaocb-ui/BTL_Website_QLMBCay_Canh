using System.Text.RegularExpressions;

namespace BOTANICA_Web.Helpers
{
    /// <summary>Cung cấp các hàm kiểm tra hợp lệ dữ liệu đầu vào dùng chung.</summary>
    public static class ValidationHelper
    {
        public const string PhoneErrorMessage = "Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0.";

        /// <summary>Kiểm tra số điện thoại có đúng 10 chữ số và bắt đầu bằng số 0 hay không.</summary>
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            return Regex.IsMatch(phone.Trim(), @"^0[0-9]{9}$");
        }
    }
}
