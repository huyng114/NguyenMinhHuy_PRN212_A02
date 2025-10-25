using BusinessObjects;
using BusinessObjects.Entities;
using NguyenMinhHuyWPF.Utils;
using NguyenMinhHuyWPF.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace NguyenMinhHuyWPF.ViewModels.Admin
{
    public class CustomerDialogViewModel : BaseViewModel
    {
        public Customer Model { get; set; } = new();
        public string DialogTitle { get; set; } = "Customer";
        public bool IsNew { get; set; } = true;

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public bool DialogResult { get; private set; }

        public CustomerDialogViewModel(Customer? existing = null)
        {
            if (existing != null)
            {
                Model = new Customer
                {
                    CustomerId= existing.CustomerId,
                    CustomerFullName = existing.CustomerFullName,
                    EmailAddress = existing.EmailAddress,
                    Telephone = existing.Telephone,
                    CustomerBirthday = existing.CustomerBirthday,
                    CustomerStatus = existing.CustomerStatus,
                    Password = existing.Password
                };
                DialogTitle = "Edit Customer";
                IsNew = false;
            }
            else
            {
                DialogTitle = "New Customer";
                IsNew = true;
            }

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => Cancel());
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Model.EmailAddress))
            {
                MessageBox.Show("Email is required");
                return;
            }
            DialogResult = true;
        }

        private void Cancel()
        {
            DialogResult = false;
        }
    }
}
