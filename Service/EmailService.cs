using DataAccess;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Repository;
using System.Text;

public class EmailService
{
    private readonly string _smtpServer = "smtp.gmail.com";
    private readonly int _smtpPort = 587;
    private readonly string _fromEmail = "namthang16082004@gmail.com";
    private readonly string _fromName = "ReadGate Library";
    private readonly string _fromPassword = "ffut puqc fmpm kbmz";
    private readonly IOtpVerificationRepository _otpVerificationRepository;
    private readonly IUserRepository _userRepository;
    public EmailService (IOtpVerificationRepository otpVerificationRepository, IUserRepository userRepository)
    {
        _otpVerificationRepository = otpVerificationRepository;
        _userRepository = userRepository;
    }

    public void SendOtp(string recipientEmail, string otp, bool? isChangePassword = false)
    {
        if (isChangePassword == false)
        {
            // Đang đăng ký, phải kiểm tra email chưa tồn tại
            bool isEmailExisted = _userRepository.FindByEmail(recipientEmail) != null;
            if (isEmailExisted)
            {
                throw new Exception("Email already exists");
            }
        }
        else
        {
            // Đổi mật khẩu thì email phải tồn tại
            bool isEmailExisted = _userRepository.FindByEmail(recipientEmail) != null;
            if (!isEmailExisted)
            {
                throw new Exception("Email does not exist");
            }
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_fromName, _fromEmail));
            message.To.Add(MailboxAddress.Parse(recipientEmail));
            message.Subject = "Mã OTP xác thực từ ReadGate";

            string htmlBody = GetOtpHtmlTemplate(otp);

            message.Body = new TextPart("html")
            {
                Text = htmlBody
            };

            using var smtp = new SmtpClient();
            smtp.Connect(_smtpServer, _smtpPort, SecureSocketOptions.StartTls);
            smtp.Authenticate(_fromEmail, _fromPassword);
            smtp.Send(message);
            smtp.Disconnect(true);

            // Nếu gửi thành công thì lưu vào DB
            var otpEntry = new OtpVerification
            {
                Email = recipientEmail,
                OtpCode = otp,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false
            };
            _otpVerificationRepository.Add(otpEntry);

        }
        catch (Exception ex)
        {
            throw new Exception("Send otp failed: " + ex.Message);
        }
    }

    public string GenerateOtp(int length = 6)
    {
        var random = new Random();
        var otp = new StringBuilder();
        for (int i = 0; i < length; i++)
        {
            otp.Append(random.Next(0, 10));
        }
        return otp.ToString();
    }

    private string GetOtpHtmlTemplate(string otp)
    {
        return $@"
        <html>
        <head>
            <style>
                .container {{
                    font-family: Arial;
                    max-width: 500px;
                    margin: auto;
                    padding: 20px;
                    border: 1px solid #ddd;
                    border-radius: 10px;
                    background-color: #f9f9f9;
                }}
                .header {{
                    background-color: #4A90E2;
                    color: white;
                    padding: 10px;
                    border-radius: 10px 10px 0 0;
                    text-align: center;
                }}
                .code {{
                    font-size: 24px;
                    font-weight: bold;
                    text-align: center;
                    color: #4A90E2;
                    margin: 20px 0;
                }}
                .footer {{
                    text-align: center;
                    font-size: 12px;
                    color: #777;
                    margin-top: 30px;
                }}
            </style>
        </head>
        <body>
            <div class='container'>
                <div class='header'>📚 ReadGate Library</div>
                <p>Bạn đã yêu cầu mã OTP để xác thực. Dưới đây là mã của bạn:</p>
                <div class='code'>{otp}</div>
                <p>Mã này có hiệu lực trong 5 phút.</p>
                <div class='footer'>
                    © 2025 ReadGate. Vui lòng không chia sẻ mã này với bất kỳ ai.
                </div>
            </div>
        </body>
        </html>";
    }

    public void VerifyOtp(string email, string otp)
    {
        
        var otpVerification = _otpVerificationRepository.FindCurrentOtp(email, otp);
        if (otpVerification == null || otpVerification.ExpiresAt < DateTime.UtcNow)
        {
            throw new Exception("Verify OTP failed");
        }

        otpVerification.IsUsed = true;
        _otpVerificationRepository.Update(otpVerification);
    }
}
