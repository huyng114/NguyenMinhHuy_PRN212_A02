using BusinessObjects.Entities;
using DataAccess.Context;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;

namespace NguyenMinhHuyWPF
{
    public partial class LoginWindow : Window
    {
        private readonly IConfiguration config;

        public LoginWindow()
        {
            InitializeComponent();

            // ✅ Đọc file appsettings.json trong thư mục build (bin/Debug/net8.0)
            string exeDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
            string jsonPath = Path.Combine(exeDir, "appsettings.json");

            if (!File.Exists(jsonPath))
            {
                MessageBox.Show($"⚠️ appsettings.json not found at:\n{jsonPath}");
                return;
            }

            config = new ConfigurationBuilder()
                .AddJsonFile(jsonPath, optional: false, reloadOnChange: true)
                .Build();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var email = txtEmail.Text.Trim();
            var password = txtPassword.Password.Trim();

            // ✅ đọc role từ radio button thay vì ComboBox
            var role = rdoAdmin.IsChecked == true ? "Admin" : "Customer";

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter Email and Password.");
                return;
            }

            // 🔹 Đọc cấu hình admin từ JSON
            var adminEmail = config["DefaultAdmin:Email"];
            var adminPassword = config["DefaultAdmin:Password"];

            if (string.IsNullOrEmpty(adminEmail))
            {
                MessageBox.Show("⚠️ Failed to read AdminAccount from appsettings.json!");
                return;
            }

            if (role == "Admin")
            {
                if (email == adminEmail && password == adminPassword)
                {
                    MessageBox.Show("✅ Login successful as Admin!", "Welcome");
                    var main = new Views.MainWindow(); // chỉ cần mở MainWindow
                    main.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("❌ Invalid Admin credentials!");
                }
            }
            else if (role == "Customer")
            {
                using var context = new FUMiniHotelContext();
                var customer = context.Customers
                    .FirstOrDefault(c => c.EmailAddress == email && c.Password == password);

                if (customer != null)
                {
                    MessageBox.Show("✅ Login successful as Customer!", "Welcome");
                    var main = new Views.CustomerMainWindow(customer); // ✅ chỉ truyền customer
                    main.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("❌ Invalid Customer account!");
                }
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // --- PLACEHOLDER TEXT EVENTS ---
        private void txtEmail_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtEmail.Text == "Email")
            {
                txtEmail.Text = "";
                txtEmail.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void txtEmail_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                txtEmail.Text = "Email";
                txtEmail.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }
    }
}
