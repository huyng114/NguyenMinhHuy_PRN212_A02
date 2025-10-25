using System.Windows;
using NguyenMinhHuyWPF.Views.Admin.Pages;

namespace NguyenMinhHuyWPF.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new CustomerPage()); // mở mặc định trang Customer
        }

        // 🧭 ADMIN Navigation
        private void Admin_Customer_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new CustomerPage());

        private void Admin_Room_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new RoomPage());

        private void Admin_Report_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new ReportPage());

        private void Admin_Booking_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new BookingPage());

        // 🚪 Logout
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
