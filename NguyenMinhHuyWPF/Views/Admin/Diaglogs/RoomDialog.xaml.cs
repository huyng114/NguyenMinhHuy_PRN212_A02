using NguyenMinhHuyWPF.ViewModels.Admin;
using System.Windows;

namespace NguyenMinhHuyWPF.Views.Admin.Dialogs
{
    public partial class RoomDialog : Window
    {
        public RoomDialogViewModel ViewModel { get; }

        public RoomDialog(BusinessObjects.Entities.RoomInformation? model = null)
        {
            InitializeComponent();
            ViewModel = new RoomDialogViewModel(model);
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
