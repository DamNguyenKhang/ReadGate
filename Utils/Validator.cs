using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows;



namespace Utils
{
    public class Validator
    {
        public static string ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email is required.");

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase))
                throw new Exception("Invalid email format.");

            return email.Trim(); // Trả về giá trị hợp lệ nếu cần
        }


        public static string ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Password is required");
            if (password.Length < 6)
                throw new Exception("Password must be at least 6 characters");
            if (!Regex.IsMatch(password, @"[A-Za-z]"))
                throw new Exception("Password must include at least one letter");
            if (!Regex.IsMatch(password, @"\d"))  // Sửa lỗi ở /d → \d
                throw new Exception("Password must include at least one digit");

            return password;
        }

        public static string ValidatePhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                throw new Exception("Phone is required");

            // Chỉ cho phép chuỗi gồm 9 đến 11 chữ số
            if (!Regex.IsMatch(phone, @"^\d{9,11}$"))
                throw new Exception("Phone number must be a string of 9 to 11 digits");
            return phone;
        }


        public static string NormalizeName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return string.Empty;

            // Loại bỏ khoảng trắng đầu – cuối và gộp khoảng trắng giữa
            var words = fullName
                .Trim()
                .ToLower()
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Viết hoa chữ cái đầu mỗi từ
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);
            }

            return string.Join(" ", words);
        }

        public static string ValidateRequired(string value, string field)
        {
            return string.IsNullOrWhiteSpace(value) ? throw new Exception($"{field} is required.") : null;
        }
    }
}
