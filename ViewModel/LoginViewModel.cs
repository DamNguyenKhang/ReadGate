using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Repository;
using Service;
using Utils;

namespace ViewModel
{
    public class LoginViewModel : ViewModelBase
    {
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _message = string.Empty;
        public ICommand LoginCommand { get; set; }

        private readonly AuthenticationService _authenticationService;

        public LoginViewModel(AuthenticationService authentication)
        {
            _authenticationService = authentication;
            LoginCommand = new RelayCommand(Login, CanLogin);
        }

        public string Email
        {
            get { return _email; }
            set { SetProperty(ref _email, value); }
        }

        public string Password
        {
            get => _password;
            set
            {
                SetProperty(ref _password, value);
            }
        }

        public string Message
        {
            get => _message;
            set
            {
                SetProperty(ref _message, value);
            }
        }

        private bool CanLogin(object parameter)
        {
            return string.IsNullOrEmpty(Email) &&
                   Email.Contains("@") && Email.Contains(".")
                   && string.IsNullOrEmpty(Password);
        }
        private void Login(object parameter)
        {
            try
            {
                var user = _authenticationService.Login(Email, Password);
                if (user == null)
                    Message = "Email or Password is incorrect!";
                else
                {
                    Message = "Login successfull.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Message: {ex.Message}";
            }
        }
       
    }
}
