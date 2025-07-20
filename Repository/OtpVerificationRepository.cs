using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Repository
{
    public class OtpVerificationRepository : GenericRepository<OtpVerification>, IOtpVerificationRepository
    {
        private readonly LibraryDbContext _context;
        public OtpVerificationRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public bool Add(OtpVerification otpVerification) => base.Add(otpVerification);
        public bool Update(OtpVerification otpVerification) => base.Update(otpVerification);

        public OtpVerification FindCurrentOtp(string email, string otp)
        {
            return _context.OtpVerifications
                .Where(o => o.Email == email && o.OtpCode == otp && !o.IsUsed)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();     
        }
    }
}
