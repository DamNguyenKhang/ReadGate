using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository;
using DataAccess;
using Utils;

namespace Service
{
    public class AuthenticationService
    {
        private readonly IUserRepository _userRepository;
        public AuthenticationService (IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User Login(string email, string password)
        {
            User user = _userRepository.FindByEmail(email);

            if (user == null) return null;

            bool authenticate = PasswordEncoder.VerifyPassword(password, user.PasswordHash);
            if (authenticate)
            {
                return user;
            }
            return null;
        }
    }
}
