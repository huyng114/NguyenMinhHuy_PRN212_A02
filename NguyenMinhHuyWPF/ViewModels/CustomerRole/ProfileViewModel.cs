using BusinessObjects.Entities;
using NguyenMinhHuyWPF.Utils;
using NguyenMinhHuyWPF.ViewModels;
using Services;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using CustomerModel = BusinessObjects.Entities.Customer;

namespace NguyenMinhHuyWPF.ViewModels.CustomerRole
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly ICustomerService service = new CustomerService();

        public CustomerModel Model { get; set; }

        public ICommand SaveCommand { get; }

        public ProfileViewModel(CustomerModel customer)
        {
            Model = customer;
            SaveCommand = new RelayCommand(async _ => await SaveAsync());
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Model.CustomerFullName) ||
                string.IsNullOrWhiteSpace(Model.Telephone))
            {
                MessageBox.Show("Please fill in all required fields.", "Warning");
                return;
            }

            await service.UpdateProfileAsync(Model);
            MessageBox.Show("Profile updated successfully!", "Success");
        }
    }
}
