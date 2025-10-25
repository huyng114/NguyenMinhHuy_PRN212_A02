using System.Windows.Controls;
using NguyenMinhHuyWPF.ViewModels.Admin;

namespace NguyenMinhHuyWPF.Views.Admin.Pages
{
    public partial class ReportPage : Page
    {
        private readonly ReportViewModel viewModel;

        public ReportPage()
        {
            InitializeComponent();

            viewModel = new ReportViewModel();
            DataContext = viewModel;

        }
    }
}
