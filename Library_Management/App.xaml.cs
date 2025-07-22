using System.Configuration;
using System.Data;
using System.Windows;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repository;
using Service;
using View;
using View.UserControls;

namespace Library_Management
{
    public partial class App : Application
    {
        public IServiceProvider _serviceProvider;

        public App()
        {
            var service = new ServiceCollection();
            service.AddDbContext<LibraryDbContext>(option =>
                option.UseSqlServer("Data Source=DELLG15;Initial Catalog=LibraryManagement;Integrated Security=True;TrustServerCertificate=True")
                      .UseLazyLoadingProxies());

            // Repositories
            service.AddScoped<IUserRepository, UserRepository>();
            service.AddScoped<IPublisherRepository, PublisherRepository>();
            service.AddScoped<IBookCategoryRepository, BookCategoryRepository>();
            service.AddScoped<IBookRepository, BookRepository>();
            service.AddScoped<IOtpVerificationRepository, OtpVerificationRepository>();
            service.AddScoped<AuthenticationService>();
            service.AddScoped<UserService>();
            service.AddScoped<BookService>();
            service.AddScoped<EmailService>();
            service.AddScoped<IBorrowReceiptRepository, BorrowReceiptRepository>();
            service.AddScoped<IBorrowDetailRepository, BorrowDetailRepository>();

            // Services
            service.AddScoped<AuthenticationService>();
            service.AddScoped<UserService>();
            service.AddScoped<BookService>();
            service.AddScoped<IBorrowService, BorrowService>();

            // Windows and UserControls
            service.AddTransient<Login>();
            service.AddTransient<Register>();
            service.AddTransient<AdminWindow>();
            service.AddTransient<BookManagementControl>();
            service.AddTransient<UserInfoControl>();
            service.AddTransient<CustomerWindow>();
            service.AddTransient<ForgotPassword>();
            service.AddTransient<ReportsAndStatistics>();
            service.AddTransient<BorrowBookWindow>();
            service.AddTransient<EditProfile>();
            service.AddTransient<BorrowingManagementControl>();

            _serviceProvider = service.BuildServiceProvider();

            var login = _serviceProvider.GetRequiredService<Login>();
            login.Show();
        }
    }
}