using NguyenMinhHuyWPF.ViewModels.Admin;
using System.Windows;

namespace NguyenMinhHuyWPF.Views.Admin.Dialogs
{
    public partial class BookingDialog : Window
    {
        public BookingDialogViewModel ViewModel { get; }

        public BookingDialog()
        {
            InitializeComponent();
            ViewModel = new BookingDialogViewModel();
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
