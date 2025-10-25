using System.Windows.Controls;
using NguyenMinhHuyWPF.ViewModels.Admin;

namespace NguyenMinhHuyWPF.Views.Admin.Pages
{
    public partial class CustomerPage : Page
    {
        public CustomerPage()
        {
            InitializeComponent();
            DataContext = new CustomerViewModel();
        }
    }
}
