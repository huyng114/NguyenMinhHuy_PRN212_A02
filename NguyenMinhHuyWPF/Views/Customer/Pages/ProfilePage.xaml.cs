using BusinessObjects.Entities;
using NguyenMinhHuyWPF.ViewModels.CustomerRole;
using CustomerModel = BusinessObjects.Entities.Customer;

namespace NguyenMinhHuyWPF.Views.Customer.Pages
{
    public partial class ProfilePage
    {
        public ProfilePage(CustomerModel customer)
        {
            InitializeComponent();
            DataContext = new ProfileViewModel(customer);
        }
    }
}
