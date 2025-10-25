using NguyenMinhHuyWPF.ViewModels.Admin;
using System.Windows;

namespace NguyenMinhHuyWPF.Views.Admin.Dialogs
{
    public partial class CustomerDialog : Window
    {
        public CustomerDialogViewModel ViewModel { get; }

        public CustomerDialog(BusinessObjects.Entities.Customer? model = null)
        {
            InitializeComponent();
            ViewModel = new CustomerDialogViewModel(model);
            DataContext = ViewModel;
        }

        protected override void OnContentRendered(System.EventArgs e)
        {
            base.OnContentRendered(e);
            if (ViewModel.DialogResult)
                DialogResult = true;
        }
    }
}
