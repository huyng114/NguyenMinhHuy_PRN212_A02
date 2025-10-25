using System.Windows.Controls;
using BusinessObjects;
using CustomerModel = BusinessObjects.Entities.Customer;
using NguyenMinhHuyWPF.ViewModels.CustomerRole;

namespace NguyenMinhHuyWPF.Views.Customer.Pages
{
    public partial class HistoryPage : Page
    {
        public HistoryPage(CustomerModel customer)
        {
            InitializeComponent();
            DataContext = new HistoryViewModel(customer);
        }
    }
}
