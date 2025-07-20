using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Repository
{
    public interface IOtpVerificationRepository
    {
        public bool Add(OtpVerification otpVerification);
        public OtpVerification FindCurrentOtp(string email, string otp);
        public bool Update(OtpVerification otpVerification);
    }
}
