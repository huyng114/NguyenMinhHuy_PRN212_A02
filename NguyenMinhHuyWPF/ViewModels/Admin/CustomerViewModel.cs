using BusinessObjects.Entities;
using NguyenMinhHuyWPF.Utils;
using NguyenMinhHuyWPF.ViewModels;
using NguyenMinhHuyWPF.Views.Admin.Dialogs;
using Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace NguyenMinhHuyWPF.ViewModels.Admin
{
    public class CustomerViewModel : BaseViewModel
    {
        private readonly ICustomerService service = ServiceFactory.CreateCustomerService();

        public ObservableCollection<Customer> Customers { get; } = new();
        public Customer? SelectedCustomer { get; set; }

        private string searchText = "";
        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
                _ = SearchAsync();
            }
        }

        // Commands
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public CustomerViewModel()
        {
            AddCommand = new RelayCommand(async _ => await AddAsync());
            EditCommand = new RelayCommand(async _ => await EditAsync());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync());
            ClearCommand = new RelayCommand(_ => ClearSearch());
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var list = await service.GetAllAsync();
            Customers.Clear();
            foreach (var c in list)
                Customers.Add(c);
        }

        private async Task SearchAsync()
        {
            var list = await service.GetAllAsync();
            var result = list.Where(c =>
                string.IsNullOrWhiteSpace(SearchText) ||
                c.CustomerFullName!.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase) ||
                c.EmailAddress!.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase) ||
                c.Telephone!.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase));

            Customers.Clear();
            foreach (var c in result)
                Customers.Add(c);
        }

        private void ClearSearch()
        {
            SearchText = "";
        }

        private async Task AddAsync()
        {
            var dlg = new CustomerDialog();
            if (dlg.ShowDialog() == true)
            {
                await service.AddAsync(dlg.ViewModel.Model);
                await LoadAsync();
            }
        }

        private async Task EditAsync()
        {
            if (SelectedCustomer == null)
            {
                MessageBox.Show("Please select a customer to edit.");
                return;
            }

            var dlg = new CustomerDialog(SelectedCustomer);
            if (dlg.ShowDialog() == true)
            {
                await service.UpdateAsync(dlg.ViewModel.Model);
                await LoadAsync();
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedCustomer == null)
            {
                MessageBox.Show("Please select a customer to delete.");
                return;
            }

            var confirm = MessageBox.Show($"Delete customer '{SelectedCustomer.CustomerFullName}'?", "Confirm", MessageBoxButton.YesNo);
            if (confirm == MessageBoxResult.Yes)
            {
                await service.DeleteAsync(SelectedCustomer.CustomerId);
                await LoadAsync();
            }
        }
    }
}
