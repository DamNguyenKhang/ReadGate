using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using DataAccess;
using Service;

namespace ViewModel
{
    public class RegisterViewModel : ViewModelBase
    {
        private string _email;
        private string _password;
        private string _fullName;
        private string _message;
        private readonly UserService _userService;
        public ICommand RegisterCommand;
        public RegisterViewModel(UserService userService) {
            _userService = userService;
            RegisterCommand = new RelayCommand(Register);
        }

        public string Email
        {
            get { return _email; }
            set { SetProperty(ref _email, value); }
        }

        public string Password
        {
            get { return _password; }
            set { SetProperty(ref _password, value); }
        }

        public string FullName
        {
            get { return _fullName; }
            set { SetProperty(ref _fullName, value); }
        }

        public string Message
        {
            get { return _message; }
            set { SetProperty(ref _message, value); }
        }

        public bool CanRegister(object parameter) 
        {
            return string.IsNullOrEmpty(_email) && Email.Contains("@") && Email.Contains(".") && string.IsNullOrEmpty(_password);
        }

        public void Register(object parameter)
        {
            User user = new User
            {
                Email = _email,
                PasswordHash = _password,
                FullName = _fullName,
            };
            try
            {
                bool isRegisterSuccessful = _userService.AddUser(user);
                Message = isRegisterSuccessful ? "Register successfully" : "Register failed";
            }
            catch (Exception ex)
            {
                Message = "Register failed: " + ex.Message;
            }
        }
    }
}
