using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Service;

namespace ViewModel
{
    public class RegisterViewModel : ViewModelBase
    {
        private string _email;
        private string _password;
        private string _fullName;
        private readonly UserService _userService;
        public ICommand RegisterCommand;
        public RegisterViewModel(UserService userService) {
            _userService = userService;
            RegisterCommand = RelayCommand(Register);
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

        public bool CanRegister(object parameter) 
        {
            return string.IsNullOrEmpty(_email) && Email.
        }
    }
}
