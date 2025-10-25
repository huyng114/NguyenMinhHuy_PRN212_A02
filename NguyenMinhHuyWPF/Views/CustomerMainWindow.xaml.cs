using System.Windows;
using BusinessObjects.Entities;
using NguyenMinhHuyWPF.Views.Customer.Pages;
using CustomerModel = BusinessObjects.Entities.Customer;

namespace NguyenMinhHuyWPF.Views
{
    public partial class CustomerMainWindow : Window
    {
        private readonly CustomerModel currentCustomer;

        public CustomerMainWindow(CustomerModel customer)
        {
            InitializeComponent();
            currentCustomer = customer;
            SetupUI();
        }

        private void SetupUI()
        {
            try
            {
                MainFrame.Navigate(new ProfilePage(currentCustomer));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile page:\n" + ex.Message);
            }
        }


        // 👤 CUSTOMER Navigation
        private void Cus_Profile_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new ProfilePage(currentCustomer));

        private void Cus_History_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new HistoryPage(currentCustomer));

        // 🚪 Logout
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
